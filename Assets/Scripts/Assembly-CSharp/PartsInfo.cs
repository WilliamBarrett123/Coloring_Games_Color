using System;
using System.Xml.Serialization;

[Serializable]
[XmlRoot(ElementName = "PartsInfo")]
public class PartsInfo
{
	[XmlAttribute(AttributeName = "partName")]
	public string partName;

	[XmlAttribute(AttributeName = "originalColor")]
	public string originalColor;

	[XmlAttribute(AttributeName = "isFilled")]
	public bool isFilled;

	[XmlAttribute(AttributeName = "fillType")]
	public FillType fillType;

	[XmlAttribute(AttributeName = "filledColor")]
	public string filledColor;

	[XmlAttribute(AttributeName = "filledTextureName")]
	public string filledTextureName;
}
