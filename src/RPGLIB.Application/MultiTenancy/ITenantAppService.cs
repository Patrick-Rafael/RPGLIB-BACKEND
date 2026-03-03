using Abp.Application.Services;
using RPGLIB.MultiTenancy.Dto;

namespace RPGLIB.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

