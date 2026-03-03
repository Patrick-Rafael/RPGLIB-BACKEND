using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace RPGLIB.Controllers
{
    public abstract class RPGLIBControllerBase : AbpController
    {
        protected RPGLIBControllerBase()
        {
            LocalizationSourceName = RPGLIBConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
