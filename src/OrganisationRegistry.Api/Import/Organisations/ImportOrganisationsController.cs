namespace OrganisationRegistry.Api.Import.Organisations;

using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement.Mvc;
using OrganisationRegistry.Infrastructure.Authorization;
using SqlServer.Import.Organisations;
using SqlServer.Infrastructure;
using Validation;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("imports")]
[OrganisationRegistryAuthorize(RequiredPermissions = [Permission.CanImport])]
[FeatureGate(FeatureFlags.ImportApi)]
public class ImportOrganisationsController : OrganisationRegistryController
{
    /// <summary>Importeer organisaties via een bulkbestand.</summary>
    /// <response code="202">Als het bestand aanvaard is. De response bevat de id van de importtaak; de status ervan is op te vragen via <c>GET /v1/imports</c>.</response>
    /// <response code="400">Als het bestand geen geldige headers of data bevat.</response>
    [HttpPost("organisation-creations")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportOrganisationCreations(
        [FromServices] OrganisationRegistryContext context,
        [FromServices] ISecurityService securityService,
        [FromServices] ILogger<ImportOrganisationsController> logger,
        IFormFile bulkimportfile)
    {
        var content = await ImportHelper.GetFileData(bulkimportfile);
        var user = await securityService.GetRequiredUser(User);

        var labelTypes = await LabelTypes.GetNames(context);

        var validationResult = OrganisationCreationsCsvHeaderValidator.Validate(logger, labelTypes, bulkimportfile.FileName, content);
        if (!validationResult.IsValid)
            return BadRequest(validationResult);

        var statusItem = ImportOrganisationsStatusListItem.Create(
            DateTimeOffset.Now,
            user,
            bulkimportfile.FileName,
            content,
            ImportFileTypes.Create
        );

        context.ImportOrganisationsStatusList.Add(statusItem);

        await context.SaveChangesAsync();

        return Accepted(
            new
            {
                Task = new
                {
                    Href = $"import/organisations/{statusItem.Id}",
                    Id = statusItem.Id,
                },
            });
    }

    /// <summary>Beëindig organisaties via een bulkbestand.</summary>
    /// <response code="202">Als het bestand aanvaard is. De response bevat de id van de importtaak; de status ervan is op te vragen via <c>GET /v1/imports</c>.</response>
    /// <response code="400">Als het bestand geen geldige headers of data bevat.</response>
    [HttpPost("organisation-terminations")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportOrganisationTerminations(
        [FromServices] OrganisationRegistryContext context,
        [FromServices] ISecurityService securityService,
        [FromServices] ILogger<ImportOrganisationsController> logger,
        IFormFile bulkimportfile)
    {
        var content = await ImportHelper.GetFileData(bulkimportfile);
        var user = await securityService.GetRequiredUser(User);

        var validationResult = ImportOrganisationTerminationsCsvHeaderValidator.Validate(logger, bulkimportfile.FileName, content);
        if (!validationResult.IsValid)
            return BadRequest(validationResult);

        var statusItem = ImportOrganisationsStatusListItem.Create(
            DateTimeOffset.Now,
            user,
            bulkimportfile.FileName,
            content,
            ImportFileTypes.Stop
        );

        context.ImportOrganisationsStatusList.Add(statusItem);

        await context.SaveChangesAsync();

        return Accepted(
            new
            {
                Task = new
                {
                    Href = $"import/stoppedorganisations/{statusItem.Id}",
                    Id = statusItem.Id,
                },
            });
    }

    [HttpGet]
    public async Task<IActionResult> GetImports(
        [FromServices] ISecurityService securityService,
        [FromServices] OrganisationRegistryContext context
    )
    {
        var user = await securityService.GetRequiredUser(User);
        var imports = await context.ImportOrganisationsStatusList
            .AsNoTracking()
            .Where(import => import.UserId == user.UserId)
            .OrderByDescending(import => import.UploadedAt)
            .Take(100)
            .ToListAsync();

        var response = new ImportOrganisationStatusResponse(
            imports.Select(
                import => new ImportOrganisationStatusResponseItem(
                    import.Id,
                    import.Status,
                    import.FileName,
                    import.UploadedAt,
                    import.ImportFileType
                )));

        return Ok(response);
    }

    /// <summary>Vraag het resultaatbestand van een import op.</summary>
    /// <response code="200">Het resultaatbestand van de import, als CSV.</response>
    /// <response code="404">Als de import niet bestaat of nog niet verwerkt is.</response>
    [HttpGet("{id:guid}/content")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImportFile(
        [FromServices] OrganisationRegistryContext context,
        [FromRoute] Guid id
    )
    {
        var maybeImport = await context.ImportOrganisationsStatusList
            .FindAsync(id);

        if (maybeImport is not { } import)
            return NotFound();

        if (import.Status == ImportProcessStatus.Processing)
            return NotFound("File not yet processed");

        if (import.OutputFileContent is not { } outputFileContent)
            throw new OutputFileNotGenerated();

        return File(Encoding.UTF8.GetBytes(outputFileContent), "text/csv");
    }
}
