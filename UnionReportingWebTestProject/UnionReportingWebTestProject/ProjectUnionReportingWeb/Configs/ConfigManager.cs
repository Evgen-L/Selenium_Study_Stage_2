using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

public class ConfigManager
{
    private static Config config;
    private const string ConfigFileName = "config.json";

    public static Config Config {
        get
        {
            if (config == null)
            {
                config = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath(ConfigFileName));
            }
        
            return config; 
        }
    }
}