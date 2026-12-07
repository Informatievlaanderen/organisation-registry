namespace OrganisationRegistry.Api.Backoffice.Parameters.BodyClassification.Responses;

using System;
using OrganisationRegistry.SqlServer.BodyClassification;

public sealed record BodyClassificationResponse(Guid Id, string Name, int Order, bool Active, Guid BodyClassificationTypeId, string BodyClassificationTypeName)
{
    public BodyClassificationResponse(BodyClassificationListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.Order, projectionItem.Active, projectionItem.BodyClassificationTypeId, projectionItem.BodyClassificationTypeName)
    {
    }
}
