using Abp.Authorization;
using RPGLIB.Authorization.Roles;
using RPGLIB.Authorization.Users;

namespace RPGLIB.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
