namespace OrganisationRegistry.Api.Backoffice.Parameters.Capacity.Responses;

using System;
using OrganisationRegistry.SqlServer.Capacity;

public sealed record CapacityResponse(Guid Id, string Name, bool IsRemoved)
{
    public CapacityResponse(CapacityListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.IsRemoved)
    {
    }
}
