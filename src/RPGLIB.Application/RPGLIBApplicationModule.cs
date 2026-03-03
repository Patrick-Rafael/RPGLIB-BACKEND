using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using RPGLIB.Authorization;

namespace RPGLIB;

[DependsOn(
    typeof(RPGLIBCoreModule),
    typeof(AbpAutoMapperModule))]
public class RPGLIBApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<RPGLIBAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(RPGLIBApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
