namespace OrganisationRegistry.Handling.Authorization;

using Infrastructure.Authorization;
using Organisation.Exceptions;

/// <summary>
/// Which organisation-info fields a user may edit on an organisation (<c>UpdateOrganisationInfo</c>).
/// <list type="bullet">
/// <item>Vlimpers fields (naam, korte naam, lidwoord, geldigheid, operationele geldigheid):
/// <see cref="Permission.CanManageOrganisationInfoLimitedToVlimpers"/>, or — when the organisation is
/// not under Vlimpers management — the same right as the other fields.</item>
/// <item>Other fields (beschrijving, beleidsvelden, tonen op Vlaamse overheid sites):
/// <see cref="Permission.CanManageOrganisationInfoNotLimitedToVlimpers"/>.</item>
/// </list>
/// Result: AlgemeenBeheerder all fields; (VO) DecentraalBeheerder on their own organisation all fields,
/// or only the other fields when it is under Vlimpers management; VlimpersBeheerder only the Vlimpers
/// fields of an organisation under Vlimpers management. <see cref="Check"/> passes when the user may
/// edit at least one group.
/// </summary>
public class OrganisationInfoPolicy : ISecurityPolicy
{
    private readonly string _ovoNumber;
    private readonly bool _isUnderVlimpersManagement;

    public OrganisationInfoPolicy(string ovoNumber, bool isUnderVlimpersManagement)
    {
        _ovoNumber = ovoNumber;
        _isUnderVlimpersManagement = isUnderVlimpersManagement;
    }

    public bool CanEditOtherFields(IUser user)
        => Passes(user, Permission.CanManageOrganisationInfoNotLimitedToVlimpers);

    public bool CanEditVlimpersFields(IUser user)
        => Passes(user, Permission.CanManageOrganisationInfoLimitedToVlimpers) ||
           (!_isUnderVlimpersManagement && CanEditOtherFields(user));

    public AuthorizationResult Check(IUser user)
        => CanEditVlimpersFields(user) || CanEditOtherFields(user)
            ? AuthorizationResult.Success()
            : AuthorizationResult.Fail(InsufficientRights.CreateFor(this));

    private bool Passes(IUser user, Permission permission)
        => new OrganisationPolicy(permission, _ovoNumber, _isUnderVlimpersManagement).Check(user).IsSuccessful;

    public override string ToString()
        => "Geen machtiging op organisatie";
}
