using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using UrbanFood.API.Operations.Application.Errors;
using UrbanFood.API.Operations.Application.OutboundServices;
using UrbanFood.API.Operations.Application.Services;
using UrbanFood.API.Operations.Domain.Model.Aggregates;
using UrbanFood.API.Operations.Domain.Model.Commands;
using UrbanFood.API.Operations.Domain.Model.ValueObjects;
using UrbanFood.API.Operations.Domain.Repositories;
using UrbanFood.API.Shared.Application.Patterns;
using UrbanFood.API.Shared.Domain.Repositories;

namespace UrbanFood.API.Operations.Application.Internal.CommandServices;

/// <summary>
/// Handles delivery registration and assignment rules.
/// </summary>
/// <param name="deliveryRepository">
/// The delivery repository.
/// </param>
/// <param name="customerRepository">
/// The customer repository.
/// </param>
/// <param name="externalLogisticsService">
/// The external Logistics service.
/// </param>
/// <param name="unitOfWork">
/// The persistence coordinator.
/// </param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class DeliveryCommandService(
    IDeliveryRepository deliveryRepository,
    ICustomerRepository customerRepository,
    IExternalLogisticsService externalLogisticsService,
    IUnitOfWork unitOfWork)
    : IDeliveryCommandService
{
    /// <inheritdoc />
    public async Task<Result<Delivery, CreateDeliveryError>> Handle(
        CreateDeliveryCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.CustomerId <= 0 || command.RiderId <= 0)
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.InvalidIdentifier);
        }

        if (!Enum.TryParse<EDeliveryState>(
                command.State,
                false,
                out var state) ||
            !Enum.IsDefined(state) ||
            state.ToString() != command.State)
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.InvalidState);
        }

        var riderStatus =
            await externalLogisticsService
                .FetchRiderStatusByIdAsync(
                    command.RiderId,
                    cancellationToken);

        if (riderStatus == EExternalRiderStatus.NotFound)
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.RiderNotFound);
        }

        if (riderStatus != EExternalRiderStatus.Available)
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.RiderUnavailable);
        }

        var customer =
            await customerRepository.FindByIdAsync(
                command.CustomerId,
                cancellationToken);

        if (customer is null)
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.CustomerNotFound);
        }

        var activeDeliveryExists =
            await deliveryRepository.ExistsActiveByCustomerIdAsync(
                command.CustomerId,
                cancellationToken);

        if (activeDeliveryExists)
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.ActiveDeliveryAlreadyExists);
        }

        var delivery = new Delivery(
            command.CustomerId,
            command.RiderId,
            state);

        try
        {
            await deliveryRepository.AddAsync(
                delivery,
                cancellationToken);

            await unitOfWork.CompleteAsync(
                cancellationToken);
        }
        catch (DbUpdateException exception)
            when (IsDuplicateKeyViolation(exception))
        {
            return new Result<Delivery, CreateDeliveryError>.Failure(
                CreateDeliveryError.ActiveDeliveryAlreadyExists);
        }

        return new Result<Delivery, CreateDeliveryError>.Success(
            delivery);
    }

    private static bool IsDuplicateKeyViolation(
        DbUpdateException exception)
    {
        for (Exception? current = exception;
             current is not null;
             current = current.InnerException)
        {
            if (current is MySqlException { Number: 1062 })
            {
                return true;
            }
        }

        return false;
    }
}