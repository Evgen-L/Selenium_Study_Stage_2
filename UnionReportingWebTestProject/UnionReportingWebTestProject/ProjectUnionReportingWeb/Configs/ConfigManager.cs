using UnionReportingWebTestProject.Core;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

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