namespace OrganisationRegistry.SqlServer.IntegrationTests.OnProjections.OrganisationLocations;

using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OrganisationRegistry.Organisation.Events;
using SqlServer.Organisation;
using TestBases;
using Xunit;

[Collection(SqlServerTestsCollection.Name)]
public class OrganisationLocationListViewTests : ListViewTestBase
{
    private static readonly Guid OrganisationId = Guid.NewGuid();
    private static readonly Guid LocationId = Guid.NewGuid();
    private static readonly Guid ValidId = Guid.NewGuid();

    // EF generates a key when it is asked to insert an empty Guid, so the row that event #1501073 created has a random id.
    private static readonly Guid DirtyRowId = Guid.NewGuid();

    private static OrganisationLocationAdded Added(Guid id)
        => new(OrganisationId, id, LocationId, "Lange Steenstraat 14, 9000 Gent", false, null, null, null, null);

    private static OrganisationLocationUpdated Updated(Guid id)
        => new(OrganisationId, id, LocationId, "Changed", true, null, null, null, null, LocationId, "Lange Steenstraat 14, 9000 Gent", false, null, null, null, null);

    private async Task SeedDirtyRow()
    {
        await using var context = Context;
        context.OrganisationLocationList.Add(new OrganisationLocationListItem(DirtyRowId, OrganisationId, LocationId, "Lange Steenstraat 14, 9000 Gent", false, null, null, null, null));
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task PatchedDatabase_EventsWithEmptyIdAddNothing()
    {
        await HandleEvents(Added(Guid.Empty), Updated(Guid.Empty), new OrganisationLocationRemoved(OrganisationId, Guid.Empty));

        Context.OrganisationLocationList.Should().BeEmpty();
    }

    [Fact]
    public async Task UnpatchedDatabase_EventsWithEmptyIdLeaveTheExistingRowAlone()
    {
        await SeedDirtyRow();

        await HandleEvents(Added(Guid.Empty), Updated(Guid.Empty), new OrganisationLocationRemoved(OrganisationId, Guid.Empty));

        Context.OrganisationLocationList.Single().OrganisationLocationId.Should().Be(DirtyRowId);
    }

    [Fact]
    public async Task ReplayWithEmptyIdEvent_EqualsTableWithoutTheDirtyRow()
    {
        await HandleEvents(Added(ValidId), Added(Guid.Empty), Updated(ValidId));

        var row = Context.OrganisationLocationList.Single();
        row.OrganisationLocationId.Should().Be(ValidId);
        row.LocationName.Should().Be("Changed");
    }

    [Fact]
    public async Task ValidEvents_StillAddUpdateAndRemove()
    {
        await HandleEvents(Added(ValidId));
        Context.OrganisationLocationList.Single().LocationName.Should().Be("Lange Steenstraat 14, 9000 Gent");

        await HandleEvents(Updated(ValidId));
        Context.OrganisationLocationList.Single().LocationName.Should().Be("Changed");

        await HandleEvents(new OrganisationLocationRemoved(OrganisationId, ValidId));
        Context.OrganisationLocationList.Should().BeEmpty();
    }
}
