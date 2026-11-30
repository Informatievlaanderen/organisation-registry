namespace OrganisationRegistry.UnitTests.Backoffice.Organisation;

using System;
using System.Linq;
using FluentAssertions;
using OrganisationRegistry.Api.Backoffice.Organisation.Location;
using Xunit;

public class AddOrganisationLocationRequestValidatorTests
{
    private static readonly AddOrganisationLocationInternalRequestValidator Validator = new();

    private static AddOrganisationLocationInternalRequest Request(Guid organisationLocationId, Guid? locationId = null)
        => new(
            Guid.NewGuid(),
            new AddOrganisationLocationRequest
            {
                OrganisationLocationId = organisationLocationId,
                LocationId = locationId ?? Guid.NewGuid(),
            });

    [Fact]
    public void EmptyOrganisationLocationId_IsRejected()
    {
        var result = Validator.Validate(Request(Guid.Empty));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.Should().Match<FluentValidation.Results.ValidationFailure>(
                e => e.PropertyName == "Body.OrganisationLocationId"
                     && e.ErrorMessage == "OrganisationLocation Id is required.");
    }

    [Fact]
    public void ValidOrganisationLocationId_IsAccepted()
        => Validator.Validate(Request(Guid.NewGuid())).IsValid.Should().BeTrue();

    [Fact]
    public void EmptyLocationId_IsStillRejected_AndIndependentOfOrganisationLocationId()
    {
        var result = Validator.Validate(Request(Guid.NewGuid(), Guid.Empty));

        result.Errors.Select(e => e.PropertyName).Should().Equal("Body.LocationId");
    }
}
