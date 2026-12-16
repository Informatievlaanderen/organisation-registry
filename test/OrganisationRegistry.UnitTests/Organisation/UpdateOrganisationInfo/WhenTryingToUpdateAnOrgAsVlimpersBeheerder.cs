namespace OrganisationRegistry.UnitTests.Organisation.UpdateOrganisationInfo;

using System;
using System.Collections.Generic;
using FluentAssertions;
using System.Linq;
using System.Threading.Tasks;
using Handling.Authorization;
using Infrastructure.Tests.Extensions.TestHelpers;
using Microsoft.Extensions.Logging;
using Moq;
using OrganisationRegistry.Infrastructure.Domain;
using Purpose;
using Tests.Shared;
using Tests.Shared.TestDataBuilders;
using OrganisationRegistry.Infrastructure.Events;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Organisation;
using OrganisationRegistry.Organisation.Events;
using OrganisationRegistry.Organisation.Exceptions;
using Tests.Shared.Stubs;
using Xunit;
using Xunit.Abstractions;

/// <summary>
/// VlimpersBeheerder may only update the Vlimpers fields, and only of an organisation under
/// Vlimpers management (<see cref="OrganisationInfoPolicy"/>). Changes to the other fields are
/// ignored (silent) or rejected (strict).
/// </summary>
public class WhenTryingToUpdateAnOrgAsVlimpersBeheerder :
    Specification<UpdateOrganisationCommandHandler, UpdateOrganisationInfo>
{
    private readonly DateTime _yesterday;
    private readonly Guid _organisationId;

    public WhenTryingToUpdateAnOrgAsVlimpersBeheerder(ITestOutputHelper helper) : base(helper)
    {
        _yesterday = DateTime.Today.AddDays(-1);
        _organisationId = Guid.NewGuid();
    }

    protected override UpdateOrganisationCommandHandler BuildHandler(ISession session)
        => new(
            new Mock<ILogger<UpdateOrganisationCommandHandler>>().Object,
            session,
            new DateTimeProviderStub(DateTime.Today));

    private static IUser VlimpersBeheerderUser()
    {
        var configuration = new OrganisationRegistryConfigurationStub();
        return new UserBuilder()
            .AddRoles(Role.VlimpersBeheerder)
            .WithPermissions(RolePermissionMap.For(new[] { Role.VlimpersBeheerder }, configuration))
            .Build();
    }

    private IEvent[] Events(bool underVlimpersManagement = true)
    {
        var events = new List<IEvent>
        {
            new OrganisationCreatedBuilder(new SequentialOvoNumberGenerator())
                .WithId(new OrganisationId(_organisationId))
                .WithValidity(null, null)
                .Build(),
            new OrganisationBecameActive(_organisationId),
        };
        if (underVlimpersManagement)
            events.Add(new OrganisationPlacedUnderVlimpersManagement(_organisationId));
        return events.ToArray();
    }

    private UpdateOrganisationInfo UpdateOrganisationInfoCommand(bool isSilent = false)
        => new(
            new OrganisationId(_organisationId),
            "Test",
            Article.None,
            "testing",
            "",
            new List<PurposeId>(),
            false,
            new ValidFrom(_yesterday),
            new ValidTo(_yesterday),
            new ValidFrom(),
            new ValidTo(),
            isSilent);

    [Fact]
    public async Task UnderVlimpersManagement_Silent_UpdatesOnlyTheVlimpersFields()
    {
        await Given(Events()).When(UpdateOrganisationInfoCommand(isSilent: true), VlimpersBeheerderUser()).Then();

        PublishedEvents.Select(e => e.Name).Should()
            .Contain(typeof(OrganisationNameUpdated).AssemblyQualifiedName)
            .And.NotContain(typeof(OrganisationDescriptionUpdated).AssemblyQualifiedName);
    }

    [Fact]
    public async Task UnderVlimpersManagement_Strict_RejectsAChangedDescription()
    {
        await Given(Events()).When(UpdateOrganisationInfoCommand(), VlimpersBeheerderUser())
            .ThenThrows<UserCannotChangeOrganisationFields>();
    }

    [Fact]
    public async Task NotUnderVlimpersManagement_ThrowsAnException()
    {
        await Given(Events(underVlimpersManagement: false)).When(UpdateOrganisationInfoCommand(), VlimpersBeheerderUser())
            .ThenThrows<InsufficientRights<OrganisationInfoPolicy>>();
    }

    [Fact]
    public async Task AsNonVlimpersUserItThrowsAnException()
    {
        await Given(Events()).When(UpdateOrganisationInfoCommand(), TestUser.User).ThenThrows<InsufficientRights<OrganisationInfoPolicy>>();
    }
}
