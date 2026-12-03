namespace OrganisationRegistry.Api.Edit.Organisation.Contacts;

using System;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement.Mvc;
using OrganisationRegistry.Api.Infrastructure.Security;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Commands;

[FeatureGate(FeatureFlags.EditApi)]
[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("edit/organisations/{organisationId:guid}/contacts")]
[ApiController]
[ApiExplorerSettings(GroupName = "OrganisationContacts")]
[Consumes("application/json")]
[Produces("application/json")]
[OrganisationRegistryAuthorize(
    RequiredPermissions = [Permission.CanManageContacts],
    AuthenticationSchemes = AuthenticationSchemes.EditApi,
    Policy = PolicyNames.OrganisationContacts)]
public class OrganisationContactsController : EditApiController
{
    public OrganisationContactsController(ICommandSender commandSender) : base(commandSender)
    {
    }

    /// <summary>Voeg een contactgegeven toe aan een organisatie.</summary>
    /// <response code="201">Als het contactgegeven aangemaakt is.</response>
    /// <response code="400">Als het verzoek ongeldige data bevat.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromRoute] Guid organisationId, [FromBody] AddOrganisationContactRequest message)
    {
        if (!TryValidateModel(message))
            return BadRequest(ModelState);

        var command = AddOrganisationContactRequestMapping.Map(organisationId, message);
        await CommandSender.Send(command);

        return CreatedWithLocation(
            nameof(Backoffice.Organisation.Contact.OrganisationContactController),
            nameof(Backoffice.Organisation.Contact.OrganisationContactController.Get),
            new { id = command.OrganisationContactId });
    }

    /// <summary>Pas een contactgegeven van een organisatie aan.</summary>
    /// <response code="200">Als het contactgegeven aangepast is.</response>
    /// <response code="400">Als het verzoek ongeldige data bevat.</response>
    [HttpPut("{organisationContactId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Put([FromRoute] Guid organisationId, [FromRoute] Guid organisationContactId, [FromBody] UpdateOrganisationContactRequest message)
    {
        if (!TryValidateModel(message))
            return BadRequest(ModelState);

        var command = UpdateOrganisationContactRequestMapping.Map(organisationId, organisationContactId, message);
        await CommandSender.Send(command);

        return Ok();
    }
}
