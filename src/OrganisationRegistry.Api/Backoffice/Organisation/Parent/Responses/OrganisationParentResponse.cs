namespace OrganisationRegistry.Api.Backoffice.Organisation.Parent.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationParentResponse(Guid OrganisationOrganisationParentId, Guid OrganisationId, Guid ParentOrganisationId, string ParentOrganisationName, DateTime? ValidFrom, DateTime? ValidTo)
{
    public OrganisationParentResponse(OrganisationParentListItem projectionItem)
        : this(projectionItem.OrganisationOrganisationParentId, projectionItem.OrganisationId, projectionItem.ParentOrganisationId, projectionItem.ParentOrganisationName, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
