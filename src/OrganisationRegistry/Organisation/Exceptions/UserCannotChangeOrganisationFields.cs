namespace OrganisationRegistry.Organisation.Exceptions;

using System.Collections.Generic;

public class UserCannotChangeOrganisationFields : DomainException
{
    public UserCannotChangeOrganisationFields(IEnumerable<string> fields)
        : base($"U hebt geen rechten om deze velden van de organisatie te wijzigen: {string.Join(", ", fields)}.") { }
}
