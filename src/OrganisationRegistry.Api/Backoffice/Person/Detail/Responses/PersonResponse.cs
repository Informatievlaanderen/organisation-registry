namespace OrganisationRegistry.Api.Backoffice.Person.Detail.Responses;

using System;
using OrganisationRegistry.Person;
using OrganisationRegistry.SqlServer.Person;

public sealed record PersonResponse(Guid Id, string FirstName, string Name, string FullName, Sex? Sex, DateTime? DateOfBirth)
{
    public PersonResponse(PersonListItem projectionItem)
        : this(projectionItem.Id, projectionItem.FirstName, projectionItem.Name, projectionItem.FullName, projectionItem.Sex, projectionItem.DateOfBirth)
    {
    }
}
