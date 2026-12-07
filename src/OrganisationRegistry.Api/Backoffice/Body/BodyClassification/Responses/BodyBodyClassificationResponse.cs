namespace OrganisationRegistry.Api.Backoffice.Body.BodyClassification.Responses;

using System;
using OrganisationRegistry.SqlServer.Body;

public sealed record BodyBodyClassificationResponse(Guid BodyBodyClassificationId, Guid BodyId, Guid BodyClassificationTypeId, string BodyClassificationTypeName, Guid BodyClassificationId, string BodyClassificationName, DateTime? ValidFrom, DateTime? ValidTo)
{
    public BodyBodyClassificationResponse(BodyBodyClassificationListItem projectionItem)
        : this(projectionItem.BodyBodyClassificationId, projectionItem.BodyId, projectionItem.BodyClassificationTypeId, projectionItem.BodyClassificationTypeName, projectionItem.BodyClassificationId, projectionItem.BodyClassificationName, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
