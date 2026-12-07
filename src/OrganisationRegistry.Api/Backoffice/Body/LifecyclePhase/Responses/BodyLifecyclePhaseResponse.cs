namespace OrganisationRegistry.Api.Backoffice.Body.LifecyclePhase.Responses;

using System;
using OrganisationRegistry.SqlServer.Body;

public sealed record BodyLifecyclePhaseResponse(Guid BodyLifecyclePhaseId, Guid BodyId, Guid LifecyclePhaseTypeId, string LifecyclePhaseTypeName, DateTime? ValidFrom, DateTime? ValidTo, bool HasAdjacentGaps)
{
    public BodyLifecyclePhaseResponse(BodyLifecyclePhaseListItem projectionItem)
        : this(projectionItem.BodyLifecyclePhaseId, projectionItem.BodyId, projectionItem.LifecyclePhaseTypeId, projectionItem.LifecyclePhaseTypeName, projectionItem.ValidFrom, projectionItem.ValidTo, projectionItem.HasAdjacentGaps)
    {
    }
}
