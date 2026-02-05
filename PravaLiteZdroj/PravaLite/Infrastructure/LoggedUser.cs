using PravaLite.Infrastructure.Repository;

namespace PravaLite.Infrastructure;

public class LoggedUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserRepository _userRepository;
    public string Login { get; private set; }
    public int Id { get; private set; }
    public Dictionary<string, bool> AccessRights { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public LoggedUser(
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        IHttpContextAccessor httpContextAccessor,
        UserRepository userRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;

        GetUser();
    }

    public void GetUser()
    {
        Login = _httpContextAccessor.HttpContext!.User.Identity!.Name!;
        Login = "HCG\\leos.paral";
        var usr = _userRepository.GetUser(Login);
        Id = usr.ID;
        AccessRights = usr.AccessRights;
    }

    public bool IsAuthorized()
    {
        return AccessRights.Count > 0;
    }

    public bool CanSeeRights()
    {
        return GetAccessRightValueByKey("moje_prava");

    }

    public bool CanRequestRights()
    {
        return GetAccessRightValueByKey("zadat_o_prava");

    }

    public bool CanApproveRights()
    {
        return GetAccessRightValueByKey("zadat_o_prava");
    }

    public bool CanCancelRights()
    {
        return GetAccessRightValueByKey("zrusit_prava");
    }

    public bool CanDelegateRights()
    {
        return GetAccessRightValueByKey("delegace_prav");
    }

    public bool CanSearchRights()
    {
        return GetAccessRightValueByKey("vyhledani");
    }

    public bool CanRequestDatabaseRights()
    {
        return GetAccessRightValueByKey("Databaze");
    }

    public bool CanSetVpn()
    {
        return GetAccessRightValueByKey("VPN");

    }

    private bool GetAccessRightValueByKey(string key)
    {
        if (!AccessRights.ContainsKey(key))
        {
            return false;
        }

        return AccessRights[key];
    }
}

public enum RightType
{
    Unauthorized = 0,
    Type1 = 1,
    Type2 = 2,
    Type3 = 3,
}
