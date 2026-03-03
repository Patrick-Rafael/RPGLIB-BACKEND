using Abp.Authorization;
using Abp.Runtime.Session;
using RPGLIB.Configuration.Dto;
using System.Threading.Tasks;

namespace RPGLIB.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : RPGLIBAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}
