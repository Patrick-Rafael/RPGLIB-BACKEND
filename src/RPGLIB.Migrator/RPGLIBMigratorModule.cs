using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using RPGLIB.Configuration;
using RPGLIB.EntityFrameworkCore;
using RPGLIB.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace RPGLIB.Migrator;

[DependsOn(typeof(RPGLIBEntityFrameworkModule))]
public class RPGLIBMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public RPGLIBMigratorModule(RPGLIBEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(RPGLIBMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            RPGLIBConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(RPGLIBMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
