namespace OrganisationRegistry.Api.Backoffice.Parameters.KeyType.Responses;

using System;
using OrganisationRegistry.SqlServer.KeyType;

public sealed record KeyTypeResponse(Guid Id, string Name, bool IsRemoved)
{
    public KeyTypeResponse(KeyTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.IsRemoved)
    {
    }
}
