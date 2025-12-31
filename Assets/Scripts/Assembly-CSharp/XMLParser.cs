using System.Xml.Linq;

public class XMLParser
{
	public enum PersistantDirectory
	{
		CommonLevels = 0,
		SpecialLevels = 1,
		Episodelevels = 2,
		None = 3
	}

	public enum FileLocation
	{
		ApplicationResource = 1,
		PersistantResource = 2
	}

	private static string persistant_path;

	private static XDocument xDoc;

	private static bool FileExist;

	private static byte[] bytes;

	private static string str1;

	public static XDocument ParseXML(string path, FileLocation location, bool isEncrypted = true, string directoryName = "None")
	{
		return null;
	}

	public static bool fileExists(string path, FileLocation location)
	{
		return false;
	}

	public static bool FileExistsInDirectory(string fileName, string directoryName, bool doEncrypt = true)
	{
		return false;
	}

	public static void SaveXMLToPath(XDocument xDoc, string fileName, string directoryName, bool doEncrypt = true)
	{
	}

	public static void SaveXML(XDocument xDoc, string fileName, bool doEncrypt = true)
	{
	}

	public static void deleteFile(string path, FileLocation location)
	{
	}
}
