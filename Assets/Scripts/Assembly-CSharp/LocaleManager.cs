using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LocaleManager : Singleton<LocaleManager>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CinitLocale_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public Locale locale;

		public LocaleManager _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[HideInInspector]
	public List<Locale> locales;

	public bool CheckSystemLanguageOnFirstLauchOnly;

	public string TxtID;

	[HideInInspector]
	public XDocument xDocLocale;

	[HideInInspector]
	public XDocument xDocLocale_English;

	[HideInInspector]
	public Locale currentLocale;

	public static string DeviceSystemLanguage;

	private int myindex;

	private string Mylastlocale;

	public Dictionary<string, string> xDocLocaleDic;

	private string Prelocale;

	private XElement localeText;

	private XDocument xDocLocale_SystemLang;

	private string LastParseXml;

	private Locale systemLocale;

	private Font newFont;

	public static event Action<Locale> OnLocaleChangedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void SpawnLanguageButtonForDebugBuild()
	{
	}

	public void ChangeLocale(string languageCode)
	{
	}

	public string getlangname(string localecode, bool isname = true)
	{
		return null;
	}

	public string getSystemLanguageCode(bool isIgnoreHindi = false)
	{
		return null;
	}

	public Locale GetCurrentLocale()
	{
		return null;
	}

	public Locale GetLocaleFromCode(string languageCode)
	{
		return null;
	}

	public Locale GetLocaleFromName(string languageName)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CinitLocale_003Ed__23))]
	public void initLocale(Locale locale)
	{
	}

	private bool isArabicLang(Locale locale)
	{
		return false;
	}

	public string GetTextFromID(string _txtID)
	{
		return null;
	}

	public string GetTextFromIDByLocaleCode(string _txtID, string localeCode)
	{
		return null;
	}

	public Font GetFontFromLocale(string locale)
	{
		return null;
	}

	public void ChangeFontForText(Text txtComponent, bool isSystemFont = false, bool isnepalitohindi = false)
	{
	}

	public string GetFormattedTextFromID(string _txtID, TextFormation formation)
	{
		return null;
	}

	public string GetIDFromText(string _text)
	{
		return null;
	}

	public string GetAssetBundleNameFromCountryCode(string countryCode)
	{
		return null;
	}

	public string GetAssetBundleNameFromCountryCode_OLDNames(string countryCode)
	{
		return null;
	}

	public bool CheckforNewLanguage(string LangCode)
	{
		return false;
	}
}
