namespace OrganisationRegistry.Api.Backoffice.Parameters.OrganisationClassificationType.Responses;

using System;
using OrganisationRegistry.SqlServer.OrganisationClassificationType;

public sealed record OrganisationClassificationTypeResponse(Guid Id, string Name, bool AllowDifferentClassificationsToOverlap)
{
    public OrganisationClassificationTypeResponse(OrganisationClassificationTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.AllowDifferentClassificationsToOverlap)
    {
    }
}
