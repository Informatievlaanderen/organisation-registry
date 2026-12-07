namespace OrganisationRegistry.Api.Backoffice.Organisation.Location.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationLocationResponse(Guid OrganisationLocationId, Guid OrganisationId, Guid LocationId, string LocationName, Guid? LocationTypeId, string? LocationTypeName, bool IsMainLocation, DateTime? ValidFrom, DateTime? ValidTo, string? Source, bool IsKbo)
{
    public OrganisationLocationResponse(OrganisationLocationListItem projectionItem)
        : this(projectionItem.OrganisationLocationId, projectionItem.OrganisationId, projectionItem.LocationId, projectionItem.LocationName, projectionItem.LocationTypeId, projectionItem.LocationTypeName, projectionItem.IsMainLocation, projectionItem.ValidFrom, projectionItem.ValidTo, projectionItem.Source, projectionItem.IsKbo)
    {
    }
}
