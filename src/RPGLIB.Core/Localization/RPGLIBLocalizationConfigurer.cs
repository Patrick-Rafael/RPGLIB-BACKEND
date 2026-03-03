using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace RPGLIB.Localization;

public static class RPGLIBLocalizationConfigurer
{
    public static void Configure(ILocalizationConfiguration localizationConfiguration)
    {
        localizationConfiguration.Sources.Add(
            new DictionaryBasedLocalizationSource(RPGLIBConsts.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(RPGLIBLocalizationConfigurer).GetAssembly(),
                    "RPGLIB.Localization.SourceFiles"
                )
            )
        );
    }
}
