using System;
using System.Collections.Generic;
using System.Xml.Serialization;

[Serializable]
[XmlRoot(ElementName = "SaveWorksheetInfo")]
public class SaveWorksheetInfo
{
	[XmlElement(ElementName = "PartsInfo")]
	public List<PartsInfo> lstPartsInfo;
}
