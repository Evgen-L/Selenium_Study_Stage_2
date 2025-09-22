using Userinterface.Core.Models;
using Userinterface.Core.Utils;

namespace Userinterface.Core;

public class ConfigManager : Singleton<ConfigManager>
{
    private Config config;
    public Config GetConfig()
    {
        if (config == null)
        {
            config = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json"));
        }
        
        return config; 
    }
}