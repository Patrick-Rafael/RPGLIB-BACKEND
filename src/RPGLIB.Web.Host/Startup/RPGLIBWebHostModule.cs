using Abp.Modules;
using Abp.Reflection.Extensions;
using RPGLIB.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace RPGLIB.Web.Host.Startup
{
    [DependsOn(
       typeof(RPGLIBWebCoreModule))]
    public class RPGLIBWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public RPGLIBWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(RPGLIBWebHostModule).GetAssembly());
        }
    }
}
