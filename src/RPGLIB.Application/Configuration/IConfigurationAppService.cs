using RPGLIB.Configuration.Dto;
using System.Threading.Tasks;

namespace RPGLIB.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
