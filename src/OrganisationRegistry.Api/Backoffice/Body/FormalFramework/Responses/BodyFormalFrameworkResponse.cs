namespace OrganisationRegistry.Api.Backoffice.Body.FormalFramework.Responses;

using System;
using OrganisationRegistry.SqlServer.Body;

public sealed record BodyFormalFrameworkResponse(Guid BodyFormalFrameworkId, Guid BodyId, Guid FormalFrameworkId, string FormalFrameworkName, DateTime? ValidFrom, DateTime? ValidTo)
{
    public BodyFormalFrameworkResponse(BodyFormalFrameworkListItem projectionItem)
        : this(projectionItem.BodyFormalFrameworkId, projectionItem.BodyId, projectionItem.FormalFrameworkId, projectionItem.FormalFrameworkName, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
