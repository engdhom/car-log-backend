using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Domain.Entities;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;

/// <summary>
/// The names of the makes and models a list of vehicles uses.
/// </summary>
internal sealed class ReferenceNames(IEnumerable<VehicleMake> makes, IEnumerable<VehicleModel> models)
{
    /// <summary>Makes by id.</summary>
    private readonly Dictionary<Guid, ReferenceItemDto> makesById =
        makes.ToDictionary(make => make.Id, make => new ReferenceItemDto(make.Id, make.NameAr, make.NameEn));

    /// <summary>Models by id.</summary>
    private readonly Dictionary<Guid, ReferenceItemDto> modelsById =
        models.ToDictionary(model => model.Id, model => new ReferenceItemDto(model.Id, model.NameAr, model.NameEn));

    /// <summary>The make, or null for a written make.</summary>
    public ReferenceItemDto? Make(Guid? makeId) => makeId is { } id ? makesById.GetValueOrDefault(id) : null;

    /// <summary>The model, or null for a written model.</summary>
    public ReferenceItemDto? Model(Guid? modelId) => modelId is { } id ? modelsById.GetValueOrDefault(id) : null;
}
