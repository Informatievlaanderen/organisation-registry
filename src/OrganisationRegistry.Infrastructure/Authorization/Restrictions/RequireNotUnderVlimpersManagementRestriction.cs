namespace OrganisationRegistry.Infrastructure.Authorization.Restrictions;

using System.Linq;

/// <summary>
/// Passes only when the target organisation is NOT under Vlimpers management. Fails closed
/// for a context without the <see cref="IVlimpersManagedContext"/> capability.
/// Counterpart of <see cref="RequireUnderVlimpersManagementRestriction"/>.
/// </summary>
public sealed class RequireNotUnderVlimpersManagementRestriction : IRestriction
{
    public static readonly RequireNotUnderVlimpersManagementRestriction Instance = new();

    private RequireNotUnderVlimpersManagementRestriction() { }

    public bool IsOkWith(params IRestrictionContext[] contexts)
        => contexts.OfType<IVlimpersManagedContext>().FirstOrDefault() is { } vlimpers &&
           !vlimpers.IsUnderVlimpersManagement;

    public override string ToString() => "RequireNotUnderVlimpersManagement";
}
