namespace OrganisationRegistry.Api.Backoffice.Parameters.Purpose.Responses;

using System;
using OrganisationRegistry.SqlServer.Purpose;

public sealed record PurposeResponse(Guid Id, string Name)
{
    public PurposeResponse(PurposeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
