namespace OrganisationRegistry.Api.Backoffice.Parameters.MandateRoleType.Responses;

using System;
using OrganisationRegistry.SqlServer.MandateRoleType;

public sealed record MandateRoleTypeResponse(Guid Id, string Name)
{
    public MandateRoleTypeResponse(MandateRoleTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
