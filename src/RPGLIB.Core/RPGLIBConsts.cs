using RPGLIB.Debugging;

namespace RPGLIB;

public class RPGLIBConsts
{
    public const string LocalizationSourceName = "RPGLIB";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "84066b31289f4f49a11ad006ff8315bc";
}
