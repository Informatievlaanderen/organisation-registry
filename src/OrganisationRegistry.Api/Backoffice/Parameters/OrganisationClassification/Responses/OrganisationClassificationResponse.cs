namespace OrganisationRegistry.Api.Backoffice.Parameters.OrganisationClassification.Responses;

using System;
using OrganisationRegistry.SqlServer.OrganisationClassification;

public sealed record OrganisationClassificationResponse(Guid Id, string Name, int Order, string? ExternalKey, bool Active, Guid OrganisationClassificationTypeId, string OrganisationClassificationTypeName)
{
    public OrganisationClassificationResponse(OrganisationClassificationListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.Order, projectionItem.ExternalKey, projectionItem.Active, projectionItem.OrganisationClassificationTypeId, projectionItem.OrganisationClassificationTypeName)
    {
    }
}
