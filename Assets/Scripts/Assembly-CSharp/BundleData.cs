using System;
using System.Xml.Serialization;

[Serializable]
[XmlRoot(ElementName = "BundleData")]
public class BundleData
{
	[XmlAttribute(AttributeName = "BundleName")]
	public string BundleName { get; set; }

	[XmlAttribute(AttributeName = "codeOfDownloaded")]
	public int codeOfDownloaded { get; set; }

	[XmlAttribute(AttributeName = "codeOfUpdate")]
	public int codeOfUpdate { get; set; }
}
