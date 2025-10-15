using UnionReportingWebTestProject.Core.Models;
using UnionReportingWebTestProject.Core.Utils;

namespace UnionReportingWebTestProject.Core;

public class ConfigManager : Singleton<ConfigManager>
{
    private Config config;
    private const string ConfigFileName = "config.json";
    
    public Config GetConfig()
    {
        if (config == null)
        {
            config = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath(ConfigFileName));
        }
        
        return config; 
    }
}