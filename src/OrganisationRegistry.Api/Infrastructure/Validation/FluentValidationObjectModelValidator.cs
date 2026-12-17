namespace OrganisationRegistry.Api.Infrastructure.Validation;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

/// <summary>
/// Runs a model's FluentValidation validator after MVC's own validation, so <c>TryValidateModel</c> and
/// <c>ModelState.IsValid</c> include the rules of the <c>*Request</c> validators.
/// Be.Vlaanderen.Basisregisters.Api registered FluentValidation.AspNetCore up to v18. Since v27 (.NET 10 upgrade) it
/// no longer does, so the validators silently stopped running. FluentValidation.AspNetCore itself is deprecated.
/// Only synchronous rules are supported (MVC validation is synchronous).
/// </summary>
public class FluentValidationObjectModelValidator : IObjectModelValidator
{
    private readonly IObjectModelValidator _mvcValidator;
    private readonly IReadOnlyDictionary<Type, Type> _validatorTypesByModelType;

    public FluentValidationObjectModelValidator(
        IObjectModelValidator mvcValidator,
        IReadOnlyDictionary<Type, Type> validatorTypesByModelType)
    {
        _mvcValidator = mvcValidator;
        _validatorTypesByModelType = validatorTypesByModelType;
    }

    public void Validate(ActionContext actionContext, ValidationStateDictionary? validationState, string prefix, object? model)
    {
        _mvcValidator.Validate(actionContext, validationState, prefix, model);

        if (model is null || !_validatorTypesByModelType.TryGetValue(model.GetType(), out var validatorType))
            return;

        // Created per request: some validators depend on scoped services (e.g. ISecurityService).
        var validator = (IValidator)ActivatorUtilities.CreateInstance(actionContext.HttpContext.RequestServices, validatorType);
        var result = validator.Validate(new ValidationContext<object>(model));

        foreach (var error in result.Errors)
            actionContext.ModelState.AddModelError(ModelNames.CreatePropertyModelName(prefix, error.PropertyName), error.ErrorMessage);
    }

    /// <summary>One validator per model type; throws on duplicates so a conflict fails at startup, not silently.</summary>
    public static IReadOnlyDictionary<Type, Type> FindValidators(Assembly assembly)
        => assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
                .Select(i => (ModelType: i.GetGenericArguments()[0], ValidatorType: type)))
            .ToDictionary(x => x.ModelType, x => x.ValidatorType);
}

public static class FluentValidationObjectModelValidatorExtensions
{
    /// <summary>Wraps MVC's <see cref="IObjectModelValidator"/>. Call after MVC is registered.</summary>
    public static IServiceCollection AddFluentValidationToModelValidation(this IServiceCollection services, Assembly validatorsAssembly)
    {
        var mvcRegistration = services.LastOrDefault(d => d.ServiceType == typeof(IObjectModelValidator))
            ?? throw new InvalidOperationException("Register MVC before adding FluentValidation to model validation.");
        var validators = FluentValidationObjectModelValidator.FindValidators(validatorsAssembly);

        services.Replace(ServiceDescriptor.Singleton<IObjectModelValidator>(sp =>
            new FluentValidationObjectModelValidator(
                (IObjectModelValidator)(mvcRegistration.ImplementationFactory?.Invoke(sp)
                    ?? mvcRegistration.ImplementationInstance
                    ?? ActivatorUtilities.CreateInstance(sp, mvcRegistration.ImplementationType!)),
                validators)));

        return services;
    }
}
