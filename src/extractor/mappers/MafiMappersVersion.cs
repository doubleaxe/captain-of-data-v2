using Mafi;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CaptainOfData.Exctractor.Mappers
{
	internal class VersionData
	{
		public readonly string ExtractTime;
		public readonly GameVersionData GameVersion;

		public VersionData()
		{
			ExtractTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
			GameVersion = new GameVersionData();
		}
	}

	internal class GameVersionData
	{
		public readonly string Update;
		public readonly string Version;
		public readonly string Build;

		public GameVersionData()
		{
			Update = Mafi.GameVersion.NAME;
			Version = Mafi.GameVersion.FULL_VERSION;
			Build = ParseBuild(Mafi.GameVersion.FULL_DISPLAY_VALUE.ToString());
		}

		private static string ParseBuild(string fullDisplayValue)
		{
			Match match = Regex.Match(fullDisplayValue ?? "", @"\(b(\d+)\)");
			return match.Success ? "b" + match.Groups[1].Value : null;
		}
	}
}
