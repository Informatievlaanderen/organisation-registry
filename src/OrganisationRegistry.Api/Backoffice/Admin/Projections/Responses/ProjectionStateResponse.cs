namespace OrganisationRegistry.Api.Backoffice.Admin.Projections.Responses;

using System;
using OrganisationRegistry.SqlServer.ProjectionState;

public sealed record ProjectionStateResponse(Guid Id, string Name, int EventNumber, DateTimeOffset? LastUpdatedUtc)
{
    public ProjectionStateResponse(ProjectionStateItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.EventNumber, projectionItem.LastUpdatedUtc)
    {
    }
}
