namespace OrganisationRegistry.Organisation.Exceptions;

public class OrganisationLocationIdRequired : DomainException
{
    public OrganisationLocationIdRequired()
        : base("Een organisatielocatie moet een id hebben.") { }
}
