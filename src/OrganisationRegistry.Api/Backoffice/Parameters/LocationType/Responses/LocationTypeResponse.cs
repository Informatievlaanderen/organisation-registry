namespace OrganisationRegistry.Api.Backoffice.Parameters.LocationType.Responses;

using System;
using OrganisationRegistry.SqlServer.LocationType;

public sealed record LocationTypeResponse(Guid Id, string Name)
{
    public LocationTypeResponse(LocationTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
