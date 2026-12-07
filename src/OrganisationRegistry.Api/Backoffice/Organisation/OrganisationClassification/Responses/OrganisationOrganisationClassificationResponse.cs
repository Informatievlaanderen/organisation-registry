namespace OrganisationRegistry.Api.Backoffice.Organisation.OrganisationClassification.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationOrganisationClassificationResponse(Guid OrganisationOrganisationClassificationId, Guid OrganisationId, Guid OrganisationClassificationTypeId, string OrganisationClassificationTypeName, Guid OrganisationClassificationId, string OrganisationClassificationName, DateTime? ValidFrom, DateTime? ValidTo, string? Source, bool IsEditable)
{
    public OrganisationOrganisationClassificationResponse(OrganisationOrganisationClassificationListItem projectionItem)
        : this(projectionItem.OrganisationOrganisationClassificationId, projectionItem.OrganisationId, projectionItem.OrganisationClassificationTypeId, projectionItem.OrganisationClassificationTypeName, projectionItem.OrganisationClassificationId, projectionItem.OrganisationClassificationName, projectionItem.ValidFrom, projectionItem.ValidTo, projectionItem.Source, projectionItem.IsEditable)
    {
    }
}
