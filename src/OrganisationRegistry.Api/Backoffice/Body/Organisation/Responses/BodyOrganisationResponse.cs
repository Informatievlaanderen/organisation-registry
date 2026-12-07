namespace OrganisationRegistry.Api.Backoffice.Body.Organisation.Responses;

using System;
using OrganisationRegistry.SqlServer.Body;

public sealed record BodyOrganisationResponse(Guid BodyOrganisationId, Guid BodyId, Guid OrganisationId, string OrganisationName, DateTime? ValidFrom, DateTime? ValidTo)
{
    public BodyOrganisationResponse(BodyOrganisationListItem projectionItem)
        : this(projectionItem.BodyOrganisationId, projectionItem.BodyId, projectionItem.OrganisationId, projectionItem.OrganisationName, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
