namespace OrganisationRegistry.Api.Backoffice.Organisation.Detail;

using System;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrganisationRegistry.Infrastructure;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Commands;
using OrganisationRegistry.Organisation;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("organisations")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Organisaties")]
public class OrganisationDetailCommandController : OrganisationRegistryCommandController
{
    public OrganisationDetailCommandController(ICommandSender commandSender) : base(commandSender)
    {
    }

    /// <summary>Registreer een organisatie.</summary>
    /// <response code="201">Als de organisatie succesvol aangemaakt is.</response>
    /// <response code="400">Als de validatie voor de organisatie mislukt is.</response>
    [HttpPost]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.CanCreateOrganisations, Permission.CanManageChildren])]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post(
        [FromServices] ISecurityService securityService,
        [FromBody] CreateOrganisationRequest message)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await securityService.GetRequiredUser(User);
        if (!user.HasPermission(Permission.CanAssignManualIdentifiers))
            message.OvoNumber = string.Empty;

        if (message.KboNumber is { } kboNumber && kboNumber.IsNotEmptyOrWhiteSpace())
            await CommandSender.Send(CreateOrganisationRequestMapping.MapToCreateKboOrganisation(message, kboNumber));
        else
            await CommandSender.Send(CreateOrganisationRequestMapping.Map(message));

        return CreatedWithLocation(nameof(OrganisationDetailController), "GetById", new { id = message.Id });
    }

    /// <summary>Pas een organisatie aan.</summary>
    /// <remarks>
    /// Welke velden de gebruiker mag wijzigen hangt af van zijn rechten op deze organisatie:
    /// alle velden (AlgemeenBeheerder; DecentraalBeheerder op de eigen organisatie die niet onder
    /// Vlimpersbeheer valt), enkel de Vlimpers-velden (VlimpersBeheerder op een organisatie onder
    /// Vlimpersbeheer) of enkel de overige velden (DecentraalBeheerder op de eigen organisatie onder
    /// Vlimpersbeheer).
    /// </remarks>
    /// <response code="200">Als de organisatie succesvol aangepast is.</response>
    /// <response code="400">Als de validatie voor de organisatie mislukt is.</response>
    [HttpPut("{id}")]
    [OrganisationRegistryAuthorize(RequiredPermissions = [
        Permission.CanManageOrganisationInfoLimitedToVlimpers,
        Permission.CanManageOrganisationInfoNotLimitedToVlimpers])]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Put(
        [FromRoute] Guid id,
        [FromBody] UpdateOrganisationInfoRequest message)
    {
        // true: changes to fields the user may not edit are silently ignored.
        // false: they are rejected with 400. Flip once the front-end disables those fields.
        var isSilent = true;

        var internalMessage = new UpdateOrganisationInfoInternalRequest(id, message);

        if (!TryValidateModel(internalMessage))
            return BadRequest(ModelState);

        await CommandSender.Send(UpdateOrganisationInfoRequestMapping.Map(internalMessage, isSilent));

        return OkWithLocationHeader(nameof(OrganisationDetailController), "GetById", new { id = internalMessage.OrganisationId });
    }

    /// <summary>Beëindig een organisatie.</summary>
    /// <response code="200">Als de organisatie beëindigd is.</response>
    [HttpPut("{id}/terminate")]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.CanTerminateOrganisation])]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Terminate([FromRoute] Guid id, [FromBody] OrganisationTerminationRequest message)
    {
        await CommandSender.Send(
            new TerminateOrganisation(
                new OrganisationId(id),
                message.DateOfTermination,
                message.ForceKboTermination));

        return Ok();
    }
}
