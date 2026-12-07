namespace OrganisationRegistry.Api.Backoffice.Parameters.ContactType.Responses;

using System;
using OrganisationRegistry.SqlServer.ContactType;

public sealed record ContactTypeResponse(Guid Id, string Name, string Regex, string Example)
{
    public ContactTypeResponse(ContactTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.Regex, projectionItem.Example)
    {
    }
}
