using Mafi.Core.Mods;

namespace CaptainOfData
{
	internal class ApplicationConfig
	{
		public string OutputFolder { get; set; }

		public static ApplicationConfig DefaultConfig()
		{
			ApplicationConfig defaultConfig = new ApplicationConfig();
			defaultConfig.OutputFolder = @"C:\Tmp";
			return defaultConfig;
		}

		public static ApplicationConfig FromJsonConfig(ModJsonConfig jsonConfig)
		{
			ApplicationConfig config = DefaultConfig();
			config.OutputFolder = jsonConfig.GetString("OutputFolder", config.OutputFolder);
			return config;
		}
	}

}
