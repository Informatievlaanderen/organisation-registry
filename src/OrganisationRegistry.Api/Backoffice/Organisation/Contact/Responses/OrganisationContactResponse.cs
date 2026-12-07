namespace OrganisationRegistry.Api.Backoffice.Organisation.Contact.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationContactResponse(Guid OrganisationContactId, Guid OrganisationId, Guid ContactTypeId, string ContactTypeName, string ContactValue, DateTime? ValidFrom, DateTime? ValidTo)
{
    public OrganisationContactResponse(OrganisationContactListItem projectionItem)
        : this(projectionItem.OrganisationContactId, projectionItem.OrganisationId, projectionItem.ContactTypeId, projectionItem.ContactTypeName, projectionItem.ContactValue, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
