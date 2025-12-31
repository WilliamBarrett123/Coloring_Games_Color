using UnityEngine;
using UnityEngine.UI;

public static class LocalizationExtention
{
	private static LocaleText_uGUI locale;

	private static string _text;

	public static void setText(this Text _txt, string _text)
	{
	}

	public static void setText(this TextMesh _txt, string _text)
	{
	}

	public static void setTextWithID(this Text _txt, string _txtID)
	{
	}

	public static void setFormattedTextWithID(this Text _txt, string _txtID, TextFormation formation)
	{
	}

	public static void setTextWithID(this TextMesh _txt, string _txtID)
	{
	}

	public static void setFormattedTextWithID(this TextMesh _txt, string _txtID, TextFormation formation)
	{
	}

	public static string GetTextFromID(string _txtID)
	{
		return null;
	}

	public static string GetTextID(this Text _txt)
	{
		return null;
	}
}
