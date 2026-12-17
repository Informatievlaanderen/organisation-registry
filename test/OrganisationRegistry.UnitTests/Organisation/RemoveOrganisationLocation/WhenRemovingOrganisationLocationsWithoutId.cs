namespace OrganisationRegistry.UnitTests.Organisation.RemoveOrganisationLocation;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Infrastructure.Tests.Extensions.TestHelpers;
using Microsoft.Extensions.Logging.Abstractions;
using OrganisationRegistry.Infrastructure.Domain;
using OrganisationRegistry.Infrastructure.Events;
using OrganisationRegistry.Organisation;
using OrganisationRegistry.Organisation.Events;
using Tests.Shared;
using Xunit;
using Xunit.Abstractions;

/// <summary>
/// While request validation was off, locations could be added without id. Several of them share Guid.Empty;
/// removing them one by one (DELETE …/locations/00000000-…) must work, also when the removals are replayed.
/// </summary>
public class WhenRemovingOrganisationLocationsWithoutId
    : Specification<DeleteOrganisationLocationCommandHandler, DeleteOrganisationLocation>
{
    private readonly Guid _organisationId = Guid.NewGuid();

    public WhenRemovingOrganisationLocationsWithoutId(ITestOutputHelper helper) : base(helper)
    {
    }

    protected override DeleteOrganisationLocationCommandHandler BuildHandler(ISession session)
        => new(NullLogger<DeleteOrganisationLocationCommandHandler>.Instance, session);

    private DeleteOrganisationLocation DeleteLocationWithoutId
        => new(new OrganisationId(_organisationId), Guid.Empty);

    [Fact]
    public async Task TheFirstOfSeveralIsRemoved()
    {
        await Given(OrganisationCreated, LocationWithoutIdAdded(), LocationWithoutIdAdded())
            .When(DeleteLocationWithoutId, TestUser.AlgemeenBeheerder)
            .Then();

        PublishedEvents.Single().UnwrapBody<OrganisationLocationRemoved>().OrganisationLocationId.Should().Be(Guid.Empty);
    }

    [Fact]
    public async Task TheLastOneIsRemovedAfterAnEarlierRemoval()
    {
        await Given(
                OrganisationCreated,
                LocationWithoutIdAdded(),
                LocationWithoutIdAdded(),
                new OrganisationLocationRemoved(_organisationId, Guid.Empty))
            .When(DeleteLocationWithoutId, TestUser.AlgemeenBeheerder)
            .Then();

        PublishedEvents.Single().UnwrapBody<OrganisationLocationRemoved>().OrganisationLocationId.Should().Be(Guid.Empty);
    }

    private OrganisationCreated OrganisationCreated
        => new(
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
            null);

    private OrganisationLocationAdded LocationWithoutIdAdded()
        => new(_organisationId, Guid.Empty, Guid.NewGuid(), "", false, null, null, null, null);
}
