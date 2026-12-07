namespace OrganisationRegistry.Api.Backoffice.Organisation.Building.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationBuildingResponse(Guid OrganisationBuildingId, Guid OrganisationId, Guid BuildingId, string BuildingName, bool IsMainBuilding, DateTime? ValidFrom, DateTime? ValidTo)
{
    public OrganisationBuildingResponse(OrganisationBuildingListItem projectionItem)
        : this(projectionItem.OrganisationBuildingId, projectionItem.OrganisationId, projectionItem.BuildingId, projectionItem.BuildingName, projectionItem.IsMainBuilding, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
