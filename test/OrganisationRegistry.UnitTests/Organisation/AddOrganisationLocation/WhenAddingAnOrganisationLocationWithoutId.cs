namespace OrganisationRegistry.UnitTests.Organisation.AddOrganisationLocation;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Infrastructure.Tests.Extensions.TestHelpers;
using Location;
using Location.Events;
using Microsoft.Extensions.Logging;
using Moq;
using OrganisationRegistry.Infrastructure.Domain;
using OrganisationRegistry.Infrastructure.Events;
using OrganisationRegistry.Organisation;
using OrganisationRegistry.Organisation.Events;
using OrganisationRegistry.Organisation.Exceptions;
using Tests.Shared;
using Tests.Shared.Stubs;
using Xunit;
using Xunit.Abstractions;

/// <summary>
/// A location without id was stored, then skipped by the projections (invisible) while still blocking the
/// period and the main location of the organisation. The aggregate now refuses it, whatever the API validates.
/// </summary>
public class WhenAddingAnOrganisationLocationWithoutId
    : Specification<AddOrganisationLocationCommandHandler, AddOrganisationLocation>
{
    private readonly Guid _organisationId = Guid.NewGuid();
    private readonly Guid _locationId = Guid.NewGuid();
    private readonly DateTimeProviderStub _dateTimeProviderStub = new(DateTime.Now);

    public WhenAddingAnOrganisationLocationWithoutId(ITestOutputHelper helper) : base(helper)
    {
    }

    protected override AddOrganisationLocationCommandHandler BuildHandler(ISession session)
        => new(
            new Mock<ILogger<AddOrganisationLocationCommandHandler>>().Object,
            session,
            _dateTimeProviderStub,
            new OrganisationRegistryConfigurationStub());

    private IEvent[] Events
        => new IEvent[]
        {
            new OrganisationCreated(
                _organisationId,
                "Kind en Gezin",
                "OVO000012345",
                "K&G",
                Article.None,
                "Kindjes en gezinnetjes",
                new List<Purpose>(),
                false,
                null,
                null,
                null,
                null),
            new LocationCreated(
                _locationId,
                "12345",
                "Albert 1 laan 32, 1000 Brussel",
                "Albert 1 laan 32",
                "1000",
                "Brussel",
                "Belgie"),
        };

    private AddOrganisationLocation AddOrganisationLocationWithoutIdCommand
        => new(
            Guid.Empty,
            new OrganisationId(_organisationId),
            new LocationId(_locationId),
            true,
            null,
            new ValidFrom(_dateTimeProviderStub.Today),
            new ValidTo(_dateTimeProviderStub.Today.AddDays(2)));

    [Fact]
    public async Task ThrowsAnException()
    {
        await Given(Events)
            .When(AddOrganisationLocationWithoutIdCommand, TestUser.AlgemeenBeheerder)
            .ThenThrows<OrganisationLocationIdRequired>()
            .WithMessage("Een organisatielocatie moet een id hebben.");
    }
}
