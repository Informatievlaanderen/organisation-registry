namespace OrganisationRegistry.Api.Backoffice.Organisation.FormalFramework.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationFormalFrameworkResponse(Guid OrganisationFormalFrameworkId, Guid OrganisationId, Guid FormalFrameworkId, string? FormalFrameworkName, Guid ParentOrganisationId, string? ParentOrganisationName, DateTime? ValidFrom, DateTime? ValidTo)
{
    public OrganisationFormalFrameworkResponse(OrganisationFormalFrameworkListItem projectionItem)
        : this(projectionItem.OrganisationFormalFrameworkId, projectionItem.OrganisationId, projectionItem.FormalFrameworkId, projectionItem.FormalFrameworkName, projectionItem.ParentOrganisationId, projectionItem.ParentOrganisationName, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
