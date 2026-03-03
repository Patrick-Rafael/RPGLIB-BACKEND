using Abp.Application.Services;
using RPGLIB.Sessions.Dto;
using System.Threading.Tasks;

namespace RPGLIB.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
