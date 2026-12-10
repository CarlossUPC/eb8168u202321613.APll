using Microsoft.AspNetCore.Mvc.ApplicationModels;
using UrbanFood.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

namespace UrbanFood.API.Shared.Infrastructure.Interfaces.ASP.Configuration;

/// <summary>
/// Applies kebab case to controller names.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class KebabCaseRouteNamingConvention
    : IControllerModelConvention
{
    /// <summary>
    /// Applies the naming convention to a controller.
    /// </summary>
    /// <param name="controller">The controller model.</param>
    public void Apply(ControllerModel controller)
    {
        controller.ControllerName =
            controller.ControllerName.ToKebabCase();
    }
}