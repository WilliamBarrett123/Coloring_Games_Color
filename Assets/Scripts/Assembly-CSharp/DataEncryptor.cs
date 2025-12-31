using System.Security.Cryptography;
using UnityEngine;

public class DataEncryptor : MonoBehaviour
{
	private static byte[] keyArray;

	private static byte[] toEncryptArray;

	private static ICryptoTransform cTransform;

	private static RijndaelManaged rDel;

	private static byte[] resultArray;

	public static string GetEncryptedString(string toEncrypt)
	{
		return null;
	}

	public static string Encrypt(string toEncrypt)
	{
		return null;
	}

	public static string Decrypt(string toDecrypt)
	{
		return null;
	}
}
