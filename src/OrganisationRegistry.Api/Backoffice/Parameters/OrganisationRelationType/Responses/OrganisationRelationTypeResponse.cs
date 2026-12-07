namespace OrganisationRegistry.Api.Backoffice.Parameters.OrganisationRelationType.Responses;

using System;
using OrganisationRegistry.SqlServer.OrganisationRelationType;

public sealed record OrganisationRelationTypeResponse(Guid Id, string Name, string InverseName)
{
    public OrganisationRelationTypeResponse(OrganisationRelationTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.InverseName)
    {
    }
}
