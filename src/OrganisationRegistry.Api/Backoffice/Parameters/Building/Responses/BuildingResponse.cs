namespace OrganisationRegistry.Api.Backoffice.Parameters.Building.Responses;

using System;
using OrganisationRegistry.SqlServer.Building;

public sealed record BuildingResponse(Guid Id, string Name, int? VimId)
{
    public BuildingResponse(BuildingListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.VimId)
    {
    }
}
