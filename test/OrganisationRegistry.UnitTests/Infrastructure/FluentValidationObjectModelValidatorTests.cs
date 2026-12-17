namespace OrganisationRegistry.UnitTests.Infrastructure;

using System;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OrganisationRegistry.Api.Backoffice.Organisation.Location;
using OrganisationRegistry.Api.Infrastructure;
using OrganisationRegistry.Api.Infrastructure.Validation;
using Xunit;

/// <summary>
/// Guards that MVC model validation (TryValidateModel / ModelState.IsValid) runs the FluentValidation validators.
/// Since the .NET 10 upgrade nothing registered them, and every *Request validator was silently skipped.
/// </summary>
public class FluentValidationObjectModelValidatorTests
{
    private static ActionContext ValidateWithMvc(object model)
    {
        var services = new ServiceCollection()
            .AddLogging();
        services.AddMvcCore();
        services.AddFluentValidationToModelValidation(typeof(Startup).Assembly);
        var provider = services.BuildServiceProvider();

        var actionContext = new ActionContext(
            new DefaultHttpContext { RequestServices = provider },
            new RouteData(),
            new ActionDescriptor());

        provider.GetRequiredService<IObjectModelValidator>().Validate(actionContext, null, string.Empty, model);
        return actionContext;
    }

    [Fact]
    public void Then_An_Invalid_Request_Fails_With_The_Validator_Messages()
    {
        var context = ValidateWithMvc(new AddOrganisationLocationInternalRequest(Guid.NewGuid(), new AddOrganisationLocationRequest()));

        context.ModelState.IsValid.Should().BeFalse();
        context.ModelState["Body.OrganisationLocationId"]!.Errors.Should().ContainSingle(e => e.ErrorMessage == "OrganisationLocation Id is required.");
        context.ModelState["Body.LocationId"]!.Errors.Should().ContainSingle(e => e.ErrorMessage == "Location Id is required.");
    }

    [Fact]
    public void Then_A_Valid_Request_Passes()
    {
        var context = ValidateWithMvc(new AddOrganisationLocationInternalRequest(
            Guid.NewGuid(),
            new AddOrganisationLocationRequest { OrganisationLocationId = Guid.NewGuid(), LocationId = Guid.NewGuid() }));

        context.ModelState.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Then_Every_Api_Validator_Maps_To_One_Model_Type()
    {
        var validators = FluentValidationObjectModelValidator.FindValidators(typeof(Startup).Assembly);

        validators.Should().ContainKey(typeof(AddOrganisationLocationInternalRequest))
            .WhoseValue.Should().Be(typeof(AddOrganisationLocationInternalRequestValidator));
    }
}
