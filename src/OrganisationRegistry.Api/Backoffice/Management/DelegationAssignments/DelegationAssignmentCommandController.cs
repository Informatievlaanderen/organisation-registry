namespace OrganisationRegistry.Api.Backoffice.Management.DelegationAssignments;

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganisationRegistry.Api.Infrastructure;
using OrganisationRegistry.Api.Infrastructure.Security;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Commands;
using OrganisationRegistry.SqlServer.Infrastructure;
using Requests;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("manage/delegations")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class DelegationAssignmentCommandController : OrganisationRegistryCommandController
{
    public DelegationAssignmentCommandController(ICommandSender commandSender)
        : base(commandSender)
    {
    }

    /// <summary>Voeg een toewijzing toe aan een delegatie.</summary>
    /// <response code="201">Als de toewijzing succesvol aangemaakt is.</response>
    /// <response code="400">Als de validatie voor de toewijzing mislukt is.</response>
    /// <response code="404">Als de delegatie niet gevonden kan worden.</response>
    [HttpPost("{delegationId}/assignments")]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.DelegationsCreate])]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Post(
        [FromServices] OrganisationRegistryContext context,
        [FromRoute] Guid delegationId,
        [FromBody] AddDelegationAssignmentRequest message)
    {
        var internalMessage = new AddDelegationAssignmentInternalRequest(delegationId, message);

        // TODO: Discuss, should we depend on a projection to check which OrganisationId a delegation belongs to?
        var delegation = await context.DelegationList.FirstOrDefaultAsync(x => x.Id == delegationId);

        if (delegation == null)
            return NotFound();

        if (!TryValidateModel(internalMessage))
            return BadRequest(ModelState);

        await CommandSender.Send(AddDelegationAssignmentRequestMapping.Map(internalMessage, delegation.OrganisationId));

        return CreatedWithLocation(nameof(DelegationAssignmentController), "Get", new { delegationId, id = message.DelegationAssignmentId });
    }

    /// <summary>Pas een toewijzing aan.</summary>
    /// <response code="200">Als de toewijzing succesvol aangepast is.</response>
    /// <response code="400">Als de validatie voor de toewijzing mislukt is.</response>
    /// <response code="404">Als de delegatie niet gevonden kan worden.</response>
    [HttpPut("{delegationId}/assignments/{id}")]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.DelegationsWrite])]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(
        [FromServices] OrganisationRegistryContext context,
        [FromRoute] Guid delegationId,
        [FromRoute] Guid id,
        [FromBody] UpdateDelegationAssignmentRequest message)
    {
        var internalMessage = new UpdateDelegationAssignmentInternalRequest(delegationId, message);

        // TODO: Discuss, should we depend on a projection to check which OrganisationId a delegation belongs to?
        var delegation = await context.DelegationList.FirstOrDefaultAsync(x => x.Id == delegationId);

        if (delegation == null)
            return NotFound();

        if (!TryValidateModel(internalMessage))
            return BadRequest(ModelState);

        await CommandSender.Send(UpdateDelegationAssignmentRequestMapping.Map(internalMessage,delegation.OrganisationId));

        return OkWithLocationHeader(nameof(DelegationAssignmentController), "Get", new { delegationId, id });
    }

    /// <summary>Verwijder een toewijzing.</summary>
    /// <response code="200">Als de toewijzing succesvol verwijderd is.</response>
    /// <response code="400">Als de validatie voor de toewijzing mislukt is.</response>
    /// <response code="404">Als de delegatie niet gevonden kan worden.</response>
    [HttpDelete("{delegationId}/assignments/{delegationAssignmentId}/{bodyId}/{bodySeatId}")]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.DelegationsDelete])]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromServices] OrganisationRegistryContext context,
        [FromRoute] Guid delegationId,
        [FromRoute] Guid delegationAssignmentId,
        [FromRoute] Guid bodyId,
        [FromRoute] Guid bodySeatId)
    {
        var message = new RemoveDelegationAssignmentRequest
        {
            BodyId = bodyId,
            BodySeatId = bodySeatId,
            DelegationAssignmentId = delegationAssignmentId,
        };

        var internalMessage = new RemoveDelegationAssignmentInternalRequest(delegationId, message);

        // TODO: Discuss, should we depend on a projection to check which OrganisationId a delegation belongs to?
        var delegation = await context.DelegationList.FirstOrDefaultAsync(x => x.Id == delegationId);

        if (delegation == null)
            return NotFound();

        if (!TryValidateModel(internalMessage))
            return BadRequest(ModelState);

        await CommandSender.Send(RemoveDelegationAssignmentRequestMapping.Map(internalMessage));

        return OkWithLocationHeader(nameof(DelegationAssignmentController), "Get", new { delegationId, id = delegationAssignmentId });
    }
}
