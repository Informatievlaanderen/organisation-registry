namespace OrganisationRegistry.ElasticSearch.Tests;

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Infrastructure.Events;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Organisation.Events;
using Organisations;
using OrganisationRegistry.Location.Events;
using Projections.Infrastructure.Change;
using Xunit;
using OrganisationLocationProjection = Projections.Organisations.OrganisationLocation;

public class OrganisationLocationEmptyIdTests
{
    private static readonly Guid OrganisationId = Guid.NewGuid();
    private static readonly Guid LocationId = Guid.NewGuid();
    private static readonly Guid ValidId = Guid.NewGuid();
    private static readonly DateTime End = new(2026, 1, 1);

    private readonly OrganisationLocationProjection _projection;

    public OrganisationLocationEmptyIdTests()
    {
        var store = new Mock<IEventStore>();
        store.Setup(x => x.GetEventEnvelopes<OrganisationRegistry.Location.Location>(It.IsAny<Guid>()))
            .Returns(() => new[]
            {
                (IEnvelope)new LocationCreated(LocationId, null, "Lange Steenstraat 14, 9000 Gent", "Lange Steenstraat 14", "9000", "Gent", "BE").ToEnvelope(),
            });
        _projection = new OrganisationLocationProjection(store.Object, new NullLogger<OrganisationLocationProjection>());
    }

    private static OrganisationLocationAdded Added(Guid id)
        => new(OrganisationId, id, LocationId, "Lange Steenstraat 14, 9000 Gent", false, null, null, null, null);

    private static OrganisationLocationUpdated Updated(Guid id)
        => new(OrganisationId, id, LocationId, "Lange Steenstraat 14, 9000 Gent", true, null, null, null, null, LocationId, "Lange Steenstraat 14, 9000 Gent", false, null, null, null, null);

    private static OrganisationDocument.OrganisationLocation Location(Guid id)
        => new(id, LocationId, "Lange Steenstraat 14, 9000 Gent", new OrganisationDocument.LocationComponents("Lange Steenstraat 14", "9000", "Gent", "BE"), false, null, null, OrganisationRegistry.ElasticSearch.Common.Period.Infinite());

    private static OrganisationDocument PatchedDocument()
    {
        var document = new OrganisationDocument { Id = OrganisationId };
        document.Locations.Add(Location(ValidId));
        return document;
    }

    private static OrganisationDocument UnpatchedDocument()
    {
        var document = PatchedDocument();
        document.Locations.Add(Location(Guid.Empty));
        return document;
    }

    private static async Task Apply(IElasticChange change, OrganisationDocument document)
        => await ((ElasticPerDocumentChange<OrganisationDocument>)change).Changes[OrganisationId](document);

    private static Dictionary<Guid, DateTime> None() => new();

    private static Dictionary<Guid, DateTime> BothLocations() => new() { { Guid.Empty, End }, { ValidId, End } };

    [Fact]
    public async Task EventsWithEmptyId_AreNoChange()
    {
        var added = await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), Added(Guid.Empty).ToTypedEnvelope());
        var updated = await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), Updated(Guid.Empty).ToTypedEnvelope());
        var removed = await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), new OrganisationLocationRemoved(OrganisationId, Guid.Empty).ToTypedEnvelope());

        new[] { added, updated, removed }.Should().AllBeOfType<ElasticNoChange>();
    }

    [Fact]
    public async Task ValidAdded_StillAddsToPatchedDocument()
    {
        var document = new OrganisationDocument { Id = OrganisationId };

        await Apply(await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), Added(ValidId).ToTypedEnvelope()), document);

        document.Locations.Select(l => l.OrganisationLocationId).Should().Equal(ValidId);
    }

    [Fact]
    public async Task ValidUpdatedAndRemoved_WorkOnUnpatchedDocumentWithoutTouchingTheEmptyEntry()
    {
        var document = UnpatchedDocument();

        await Apply(await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), Updated(ValidId).ToTypedEnvelope()), document);
        document.Locations.Single(l => l.OrganisationLocationId == ValidId).IsMainLocation.Should().BeTrue();

        await Apply(await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), new OrganisationLocationRemoved(OrganisationId, ValidId).ToTypedEnvelope()), document);
        document.Locations.Select(l => l.OrganisationLocationId).Should().Equal(Guid.Empty);
    }

    [Fact]
    public async Task TerminatedV2_WithEmptyIdKey_TerminatesValidLocation_OnPatchedDocument()
    {
        var document = PatchedDocument();
        var terminated = new OrganisationTerminatedV2(
            OrganisationId, "n", "OVO000001", End,
            new FieldsToTerminateV2(null, None(), None(), None(), None(), None(), None(), None(), BothLocations(), None(), None(), None(), None(), None()),
            new KboFieldsToTerminateV2(None(), null, null, null),
            false);

        await Apply(await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), terminated.ToTypedEnvelope()), document);

        document.Locations.Single().Validity.End.Should().Be(End);
    }

    [Fact]
    public async Task TerminatedV2_WithEmptyIdKey_LeavesEmptyEntryAlone_OnUnpatchedDocument()
    {
        var document = UnpatchedDocument();
        var terminated = new OrganisationTerminatedV2(
            OrganisationId, "n", "OVO000001", End,
            new FieldsToTerminateV2(null, None(), None(), None(), None(), None(), None(), None(), BothLocations(), None(), None(), None(), None(), None()),
            new KboFieldsToTerminateV2(None(), null, null, null),
            false);

        await Apply(await _projection.Handle(Mock.Of<DbConnection>(), Mock.Of<DbTransaction>(), terminated.ToTypedEnvelope()), document);

        document.Locations.Single(l => l.OrganisationLocationId == ValidId).Validity.End.Should().Be(End);
        document.Locations.Single(l => l.OrganisationLocationId == Guid.Empty).Validity.End.Should().BeNull();
    }
}
