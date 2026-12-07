namespace OrganisationRegistry.Api.Backoffice.Body.Contact.Responses;

using System;
using OrganisationRegistry.SqlServer.Body;

public sealed record BodyContactResponse(Guid BodyContactId, Guid BodyId, Guid ContactTypeId, string ContactTypeName, string ContactValue, DateTime? ValidFrom, DateTime? ValidTo)
{
    public BodyContactResponse(BodyContactListItem projectionItem)
        : this(projectionItem.BodyContactId, projectionItem.BodyId, projectionItem.ContactTypeId, projectionItem.ContactTypeName, projectionItem.ContactValue, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
