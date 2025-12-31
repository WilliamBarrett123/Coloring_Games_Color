using System;
using System.Collections.Generic;
using System.Xml.Serialization;

[Serializable]
[XmlRoot(ElementName = "PatchInfo")]
public class PatchInfo
{
	[XmlElement(ElementName = "BundleDetails")]
	public List<BundleData> lstBundleDetails;
}
