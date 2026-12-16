namespace OrganisationRegistry.UnitTests.Organisation.UpdateOrganisationInfo;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Handling.Authorization;
using Infrastructure.Tests.Extensions.TestHelpers;
using Microsoft.Extensions.Logging;
using Moq;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Domain;
using OrganisationRegistry.Infrastructure.Events;
using OrganisationRegistry.Organisation;
using OrganisationRegistry.Organisation.Events;
using OrganisationRegistry.Organisation.Exceptions;
using Purpose;
using Tests.Shared;
using Tests.Shared.Stubs;
using Tests.Shared.TestDataBuilders;
using Xunit;
using Xunit.Abstractions;

/// <summary>
/// DecentraalBeheerder may update all organisation-info fields of their own organisation
/// (<see cref="OrganisationInfoPolicy"/>); when it is under Vlimpers management only the
/// non-Vlimpers fields. Changes to the Vlimpers fields are then ignored (silent) or rejected (strict).
/// </summary>
public class WhenTryingToUpdateOwnOrgAsDecentraalBeheerder :
    Specification<UpdateOrganisationCommandHandler, UpdateOrganisationInfo>
{
    private readonly OrganisationCreatedBuilder _organisationCreated = new(new SequentialOvoNumberGenerator());

    public WhenTryingToUpdateOwnOrgAsDecentraalBeheerder(ITestOutputHelper helper) : base(helper)
    {
    }

    protected override UpdateOrganisationCommandHandler BuildHandler(ISession session)
        => new(
            new Mock<ILogger<UpdateOrganisationCommandHandler>>().Object,
            session,
            new DateTimeProviderStub(DateTime.Today));

    private IUser DecentraalBeheerderUser()
        => new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations(_organisationCreated.OvoNumber)
            .WithPermissions(RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, new OrganisationRegistryConfigurationStub()))
            .Build();

    private IEvent[] Events(bool underVlimpersManagement)
    {
        var events = new List<IEvent>
        {
            _organisationCreated.WithValidity(null, null).Build(),
            new OrganisationBecameActive(_organisationCreated.Id),
        };
        if (underVlimpersManagement)
            events.Add(new OrganisationPlacedUnderVlimpersManagement(_organisationCreated.Id));
        return events.ToArray();
    }

    private UpdateOrganisationInfo UpdateOrganisationInfoCommand(bool isSilent = false)
        => new(
            new OrganisationId(_organisationCreated.Id),
            "Nieuwe naam",
            Article.None,
            "nieuwe beschrijving",
            null,
            new List<PurposeId>(),
            false,
            new ValidFrom(),
            new ValidTo(),
            new ValidFrom(),
            new ValidTo(),
            isSilent);

    [Fact]
    public async Task NotUnderVlimpersManagement_UpdatesNameAndDescription()
    {
        await Given(Events(underVlimpersManagement: false))
            .When(UpdateOrganisationInfoCommand(), DecentraalBeheerderUser())
            .Then();

        PublishedEvents.Select(e => e.Name).Should()
            .Contain(new[] { typeof(OrganisationNameUpdated).AssemblyQualifiedName, typeof(OrganisationDescriptionUpdated).AssemblyQualifiedName });
    }

    [Fact]
    public async Task UnderVlimpersManagement_Silent_UpdatesOnlyTheNonVlimpersFields()
    {
        await Given(Events(underVlimpersManagement: true))
            .When(UpdateOrganisationInfoCommand(isSilent: true), DecentraalBeheerderUser())
            .Then();

        PublishedEvents.Select(e => e.Name).Should()
            .Contain(typeof(OrganisationDescriptionUpdated).AssemblyQualifiedName)
            .And.NotContain(typeof(OrganisationNameUpdated).AssemblyQualifiedName);
    }

    [Fact]
    public async Task UnderVlimpersManagement_Strict_RejectsAChangedName()
    {
        await Given(Events(underVlimpersManagement: true))
            .When(UpdateOrganisationInfoCommand(), DecentraalBeheerderUser())
            .ThenThrows<UserCannotChangeOrganisationFields>();
    }

    [Fact]
    public async Task OtherOrganisation_ThrowsAnException()
    {
        var otherUser = new UserBuilder()
            .AddRoles(Role.DecentraalBeheerder)
            .AddOrganisations("OVO999999")
            .WithPermissions(RolePermissionMap.For(new[] { Role.DecentraalBeheerder }, new OrganisationRegistryConfigurationStub()))
            .Build();

        await Given(Events(underVlimpersManagement: false))
            .When(UpdateOrganisationInfoCommand(), otherUser)
            .ThenThrows<InsufficientRights<OrganisationInfoPolicy>>();
    }
}
