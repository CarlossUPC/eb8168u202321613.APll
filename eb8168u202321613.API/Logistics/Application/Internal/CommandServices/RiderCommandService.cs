using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using UrbanFood.API.Logistics.Application.Errors;
using UrbanFood.API.Logistics.Application.Services;
using UrbanFood.API.Logistics.Domain.Model.Aggregates;
using UrbanFood.API.Logistics.Domain.Model.Commands;
using UrbanFood.API.Logistics.Domain.Model.ValueObjects;
using UrbanFood.API.Logistics.Domain.Repositories;
using UrbanFood.API.Shared.Application.Patterns;
using UrbanFood.API.Shared.Domain.Model.ValueObjects;
using UrbanFood.API.Shared.Domain.Repositories;

namespace UrbanFood.API.Logistics.Application.Internal.CommandServices;

/// <summary>
/// Handles rider registration commands.
/// </summary>
/// <param name="riderRepository">The rider repository.</param>
/// <param name="unitOfWork">The persistence coordinator.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class RiderCommandService(
    IRiderRepository riderRepository,
    IUnitOfWork unitOfWork)
    : IRiderCommandService
{
    /// <inheritdoc />
    public async Task<Result<Rider, CreateRiderError>> Handle(
        CreateRiderCommand command,
        CancellationToken cancellationToken = default)
    {
        VehiclePlate vehiclePlate;

        try
        {
            vehiclePlate = new VehiclePlate(command.VehiclePlate);
        }
        catch (ArgumentException)
        {
            return new Result<Rider, CreateRiderError>.Failure(
                CreateRiderError.InvalidVehiclePlate);
        }

        if (!Enum.TryParse<EDeliveryZone>(
                command.DeliveryZone,
                false,
                out var deliveryZone) ||
            !Enum.IsDefined(deliveryZone) ||
            deliveryZone.ToString() != command.DeliveryZone)
        {
            return new Result<Rider, CreateRiderError>.Failure(
                CreateRiderError.InvalidDeliveryZone);
        }

        var plateExists =
            await riderRepository.ExistsByVehiclePlateAsync(
                vehiclePlate,
                cancellationToken);

        if (plateExists)
        {
            return new Result<Rider, CreateRiderError>.Failure(
                CreateRiderError.DuplicateVehiclePlate);
        }

        var rider = new Rider(
            vehiclePlate,
            command.IsAvailable,
            deliveryZone);

        try
        {
            await riderRepository.AddAsync(
                rider,
                cancellationToken);

            await unitOfWork.CompleteAsync(
                cancellationToken);
        }
        catch (DbUpdateException exception)
            when (IsDuplicateKeyViolation(exception))
        {
            return new Result<Rider, CreateRiderError>.Failure(
                CreateRiderError.DuplicateVehiclePlate);
        }

        return new Result<Rider, CreateRiderError>.Success(
            rider);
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