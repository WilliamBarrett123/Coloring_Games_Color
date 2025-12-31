using UnityEngine;

namespace SimplySVG
{
	public class GlobalSettings : ScriptableObject
	{
		private static GlobalSettings current;

		private static string[] searchPaths;

		public ImportSettings defaultImportSettings;

		public Material defaultMaterial;

		public LogLevel levelOfLog;

		public int maxUnsupportedFeatureWarningCount;

		public bool extraDevelopementChecks;

		public int logLevelInteger => 0;

		public static GlobalSettings Get()
		{
			return null;
		}
	}
}
