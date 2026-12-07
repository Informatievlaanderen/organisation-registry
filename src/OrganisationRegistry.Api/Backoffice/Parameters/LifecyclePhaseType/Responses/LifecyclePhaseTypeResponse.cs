namespace OrganisationRegistry.Api.Backoffice.Parameters.LifecyclePhaseType.Responses;

using System;
using OrganisationRegistry.SqlServer.LifecyclePhaseType;

public sealed record LifecyclePhaseTypeResponse(Guid Id, string Name, bool RepresentsActivePhase, bool IsDefaultPhase)
{
    public LifecyclePhaseTypeResponse(LifecyclePhaseTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.RepresentsActivePhase, projectionItem.IsDefaultPhase)
    {
    }
}
