using Userinterface.Core.Models;
using Userinterface.Core.Utils;

namespace Userinterface.Core;

public class ConfigManager : Singleton<ConfigManager>
{
    private Config _config;
    public Config GetConfig()
    {
        if (_config == null)
        {
            _config = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json"));
        }
        
        return _config; 
    }
}