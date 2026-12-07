namespace OrganisationRegistry.Api.Backoffice.Body.BalancedParticipation;

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure;
using OrganisationRegistry.Api.Infrastructure.Security;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.SqlServer.Infrastructure;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("bodies")]
[OrganisationRegistryAuthorize(RequiredPermissions = new[] { Permission.CanManageBodies })] //TODO
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Organen")]
public class BodyBalancedParticipationController : OrganisationRegistryController
{
    /// <summary>Vraag de evenwichtige deelnamegegevens van een orgaan op.</summary>
    /// <response code="200">Als het orgaan gevonden is.</response>
    /// <response code="404">Als het orgaan niet gevonden kan worden.</response>
    [HttpGet("{id}/balancedparticipation")]
    [ProducesResponseType(typeof(BodyBalancedParticipationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var body = await context.BodyDetail.FirstOrDefaultAsync(x => x.Id == id);

        if (body == null)
            return NotFound();

        return Ok(new BodyBalancedParticipationResponse(body));
    }
}
