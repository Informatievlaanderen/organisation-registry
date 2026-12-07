namespace OrganisationRegistry.Api.Backoffice.Organisation.Key.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationKeyResponse(Guid OrganisationKeyId, Guid OrganisationId, Guid KeyTypeId, string KeyTypeName, string KeyValue, DateTime? ValidFrom, DateTime? ValidTo, bool ScheduledForRemoval)
{
    public OrganisationKeyResponse(OrganisationKeyListItem projectionItem)
        : this(projectionItem.OrganisationKeyId, projectionItem.OrganisationId, projectionItem.KeyTypeId, projectionItem.KeyTypeName, projectionItem.KeyValue, projectionItem.ValidFrom, projectionItem.ValidTo, projectionItem.ScheduledForRemoval)
    {
    }
}
