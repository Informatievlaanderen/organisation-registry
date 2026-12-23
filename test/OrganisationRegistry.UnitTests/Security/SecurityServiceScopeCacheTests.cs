namespace OrganisationRegistry.UnitTests.Security;

using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Api.Security;
using FluentAssertions;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Cache;
using Moq;
using SqlServer;
using Tests.Shared.Stubs;
using Xunit;

/// <summary>
/// OR-3910: the OVO scope is cached per person (vo_id), not per login. A cached scope
/// may only be reused for a login with the same organisation claims.
/// </summary>
public class SecurityServiceScopeCacheTests
{
    private const string VoId = "vo-id-1";
    private const string OwnOvo = "OVO002949";
    private static readonly Guid CachedOrganisationId = Guid.NewGuid();

    private readonly Mock<ICache<OrganisationSecurityInformation>> _cache = new();

    public SecurityServiceScopeCacheTests()
    {
        // The scope of an earlier login as decentraal beheerder for OVO002949.
        _cache
            .Setup(c => c.GetOrAdd(VoId, It.IsAny<Func<Task<OrganisationSecurityInformation>>>()))
            .ReturnsAsync(new OrganisationSecurityInformation(
                new List<string> { OwnOvo },
                new List<Guid> { CachedOrganisationId },
                new List<Guid>())
            {
                ClaimedOvoNumbers = new[] { OwnOvo },
            });
    }

    [Fact]
    public async Task AnAlgemeenBeheerderLoginDoesNotReuseTheScopeOfADecentraalBeheerderLogin()
    {
        var info = await SecurityService().GetSecurityInformation(Principal(Role.AlgemeenBeheerder));

        info.OrganisationIds.Should().BeEmpty();
        info.OvoNumbers.Should().BeEmpty();
        _cache.Verify(c => c.Set(VoId, It.Is<OrganisationSecurityInformation>(i => i.OrganisationIds.Count == 0)));
    }

    [Fact]
    public async Task ALoginWithTheSameOrganisationClaimsReusesTheCachedScope()
    {
        var info = await SecurityService().GetSecurityInformation(Principal(Role.DecentraalBeheerder, OwnOvo.ToLowerInvariant()));

        info.OrganisationIds.Should().Equal(CachedOrganisationId);
        _cache.Verify(c => c.Set(It.IsAny<string>(), It.IsAny<OrganisationSecurityInformation>()), Times.Never);
    }

    // The context factory is never used: with no organisation claims, or a cache hit, the database isn't queried.
    private SecurityService SecurityService()
        => new(Mock.Of<IContextFactory>(), new OrganisationRegistryConfigurationStub(), _cache.Object);

    private static ClaimsPrincipal Principal(Role role, params string[] ovoNumbers)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.GivenName, "Test"),
            new(ClaimTypes.Surname, "Gebruiker"),
            new(AcmIdmConstants.Claims.AcmId, VoId),
            new(ClaimTypes.Role, RoleMapping.Map(role)),
        };
        foreach (var ovoNumber in ovoNumbers)
            claims.Add(new Claim(AcmIdmConstants.Claims.Organisation, ovoNumber));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"));
    }
}
