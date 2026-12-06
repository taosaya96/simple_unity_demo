using System;
using System.Globalization;
using GameDemo;
using Sabresaurus.PlayerPrefsUtilities;
using UnityEngine;

namespace GameDemo
{
public static class PlayerPrefsUtility
{
    // Each encrypted player pref key is given a prefix (this helps the Editor to identify them)
    public const string KEY_PREFIX = "ENC-";

    // Each encrypted value is prefixed with a type identifier (because encrypted values are stored as strings)
    public const string VALUE_FLOAT_PREFIX = "0";

    public const string VALUE_INT_PREFIX = "1";
    public const string VALUE_STRING_PREFIX = "2";
    public const string VALUE_BOOL_PREFIX = "3";

    /// <summary>
    ///     Determines if the specified player pref key refers to an encrypted record
    /// </summary>
    public static bool IsEncryptedKey(string key) {
        // Encrypted keys use a special prefix
        if (key.StartsWith(KEY_PREFIX)) return true;

        return false;
    }

    /// <summary>
    ///     Decrypts the specified key
    /// </summary>
    public static string DecryptKey(string encryptedKey) {
        if (encryptedKey.StartsWith(KEY_PREFIX)) {
            // Remove the key prefix from the encrypted key
            var strippedKey = encryptedKey.Substring(KEY_PREFIX.Length);
            // Return the decrypted key
            return SimpleEncryption.DecryptString(strippedKey);
        }

        throw new InvalidOperationException("Could not decrypt item, no match found in known encrypted key prefixes");
    }

    public static bool HasKey(string key) {
        var encryptedKey = KEY_PREFIX + SimpleEncryption.EncryptString(key);
        return PlayerPrefs.HasKey(encryptedKey);
    }

    /// <summary>
    ///     Encrypted version of PlayerPrefs.SetFloat(), stored key and value is encrypted in player prefs
    /// </summary>
    public static void SetEncryptedFloat(string key, float value) {
        var encryptedKey = SimpleEncryption.EncryptString(key);
        var encryptedValue = SimpleEncryption.EncryptFloat(value);

        // Store the encrypted key and value (with relevant identifying prefixes) in PlayerPrefs
        PlayerPrefs.SetString(KEY_PREFIX + encryptedKey, VALUE_FLOAT_PREFIX + encryptedValue);
    }

    /// <summary>
    ///     Encrypted version of PlayerPrefs.SetInt(), stored key and value is encrypted in player prefs
    /// </summary>
    public static void SetEncryptedInt(string key, int value) {
        var encryptedKey = SimpleEncryption.EncryptString(key);
        var encryptedValue = SimpleEncryption.EncryptInt(value);

        // Store the encrypted key and value (with relevant identifying prefixes) in PlayerPrefs
        PlayerPrefs.SetString(KEY_PREFIX + encryptedKey, VALUE_INT_PREFIX + encryptedValue);
    }

    /// <summary>
    ///     Encrypted version of PlayerPrefs.SetString(), stored key and value is encrypted in player prefs
    /// </summary>
    public static void SetEncryptedString(string key, string value) {
        var encryptedKey = SimpleEncryption.EncryptString(key);
        var encryptedValue = SimpleEncryption.EncryptString(value);

        // Store the encrypted key and value (with relevant identifying prefixes) in PlayerPrefs
        PlayerPrefs.SetString(KEY_PREFIX + encryptedKey, VALUE_STRING_PREFIX + encryptedValue);
    }

    /// <summary>
    ///     Encrypted version of EditorPrefs.SetBool(), stored key and value is encrypted in player prefs
    /// </summary>
    public static void SetEncryptedBool(string key, bool value) {
        var encryptedKey = SimpleEncryption.EncryptString(key);
        var encryptedValue = SimpleEncryption.EncryptBool(value);

        // Store the encrypted key and value (with relevant identifying prefixes) in PlayerPrefs
        PlayerPrefs.SetString(KEY_PREFIX + encryptedKey, VALUE_BOOL_PREFIX + encryptedValue);
    }

    public static void SetEncryptedDateTime(string key, DateTime value) {
        // Convert to an ISO 8601 compliant string ("o"), so that it's fully qualified, then store in PlayerPrefs
        SetEncryptedString(key, value.ToString("o", CultureInfo.InvariantCulture));
        //PlayerPrefs.SetString(key, value.ToString("o", CultureInfo.InvariantCulture));
    }

    public static void SetEncryptedTimeSpan(string key, TimeSpan value) {
        // Use the TimeSpan's ToString() method to encode it as a string which is then stored in PlayerPrefs
        SetEncryptedString(key, value.ToString());
    }

    public static void SetEncryptedObject<T>(string key, T value) where T : class {
        var json = JsonCore.Serialize(value);
        SetEncryptedString(key, json);
    }

    public static void SetEncryptedEnum(string key, Enum value) {
        SetEncryptedString(key, value.ToString());
    }

    /// <summary>
    ///     Helper method that can handle any of the encrypted player pref types, returning a float, int or string based
    ///     on what type of value has been stored.
    /// </summary>
    public static object GetEncryptedValue(string encryptedKey, string encryptedValue) {
        // See what type identifier the encrypted value starts
        if (encryptedValue.StartsWith(VALUE_FLOAT_PREFIX))
            // It's a float, so decrypt it as a float and return the value
            return GetEncryptedFloat(SimpleEncryption.DecryptString(encryptedKey.Substring(KEY_PREFIX.Length)));

        if (encryptedValue.StartsWith(VALUE_INT_PREFIX))
            // It's an int, so decrypt it as an int and return the value
            return GetEncryptedInt(SimpleEncryption.DecryptString(encryptedKey.Substring(KEY_PREFIX.Length)));

        if (encryptedValue.StartsWith(VALUE_STRING_PREFIX))
            // It's a string, so decrypt it as a string and return the value
            return GetEncryptedString(SimpleEncryption.DecryptString(encryptedKey.Substring(KEY_PREFIX.Length)));

        if (encryptedValue.StartsWith(VALUE_BOOL_PREFIX))
            // It's a string, so decrypt it as a string and return the value
            return GetEncryptedBool(SimpleEncryption.DecryptString(encryptedKey.Substring(KEY_PREFIX.Length)));

        throw new InvalidOperationException("Could not decrypt item, no match found in known encrypted key prefixes");
    }

    /// <summary>
    ///     Encrypted version of PlayerPrefs.GetFloat(), an unencrypted key is passed and the value is returned decrypted
    /// </summary>
    public static float GetEncryptedFloat(string key, float defaultValue = 0.0f) {
        // Encrypt and prefix the key so we can look it up from player prefs
        var encryptedKey = KEY_PREFIX + SimpleEncryption.EncryptString(key);

        // Look up the encrypted value
        var fetchedString = PlayerPrefs.GetString(encryptedKey);

        if (!string.IsNullOrEmpty(fetchedString)) {
            // Strip out the type identifier character
            fetchedString = fetchedString.Remove(0, 1);

            // Decrypt and return the float value
            return SimpleEncryption.DecryptFloat(fetchedString);
        }

        // No existing player pref value, so return defaultValue instead
        return defaultValue;
    }

    /// <summary>
    ///     Encrypted version of PlayerPrefs.GetInt(), an unencrypted key is passed and the value is returned decrypted
    /// </summary>
    public static int GetEncryptedInt(string key, int defaultValue = 0) {
        // Encrypt and prefix the key so we can look it up from player prefs
        var encryptedKey = KEY_PREFIX + SimpleEncryption.EncryptString(key);

        // Look up the encrypted value
        var fetchedString = PlayerPrefs.GetString(encryptedKey);

        if (!string.IsNullOrEmpty(fetchedString)) {
            // Strip out the type identifier character
            fetchedString = fetchedString.Remove(0, 1);

            // Decrypt and return the int value
            return SimpleEncryption.DecryptInt(fetchedString);
        }

        // No existing player pref value, so return defaultValue instead
        return defaultValue;
    }

    /// <summary>
    ///     Encrypted version of PlayerPrefs.GetString(), an unencrypted key is passed and the value is returned decrypted
    /// </summary>
    public static string GetEncryptedString(string key, string defaultValue = "") {
        // Encrypt and prefix the key so we can look it up from player prefs
        var encryptedKey = KEY_PREFIX + SimpleEncryption.EncryptString(key);

        // Look up the encrypted value
        var fetchedString = PlayerPrefs.GetString(encryptedKey);

        if (!string.IsNullOrEmpty(fetchedString)) {
            // Strip out the type identifier character
            fetchedString = fetchedString.Remove(0, 1);

            // Decrypt and return the string value
            return SimpleEncryption.DecryptString(fetchedString);
        }

        // No existing player pref value, so return defaultValue instead
        return defaultValue;
    }

    /// <summary>
    ///     Encrypted version of EditorPrefs.GetBool(), an unencrypted key is passed and the value is returned decrypted
    /// </summary>
    public static bool GetEncryptedBool(string key, bool defaultValue = false) {
        // Encrypt and prefix the key so we can look it up from player prefs
        var encryptedKey = KEY_PREFIX + SimpleEncryption.EncryptString(key);

        // Look up the encrypted value
        var fetchedString = PlayerPrefs.GetString(encryptedKey);

        if (!string.IsNullOrEmpty(fetchedString)) {
            // Strip out the type identifier character
            fetchedString = fetchedString.Remove(0, 1);

            // Decrypt and return the int value
            return SimpleEncryption.DecryptBool(fetchedString);
        }

        // No existing player pref value, so return defaultValue instead
        return defaultValue;
    }

    public static DateTime GetEncryptedDateTime(string key, DateTime defaultValue = new()) {
        // Fetch the string value from PlayerPrefs
        //string stringValue = PlayerPrefs.GetString(key);
        var stringValue = GetEncryptedString(key);

        if (!string.IsNullOrEmpty(stringValue))
            // Make sure to parse it using Roundtrip Kind otherwise a local time would come out as UTC
            return DateTime.Parse(stringValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

        // No existing player pref value, so return defaultValue instead
        return defaultValue;
    }

    public static TimeSpan GetEncryptedTimeSpan(string key, TimeSpan defaultValue = new()) {
        // Fetch the string value from PlayerPrefs
        var stringValue = GetEncryptedString(key);

        if (!string.IsNullOrEmpty(stringValue))
            // Parse the string and return the TimeSpan
            return TimeSpan.Parse(stringValue);

        // No existing player pref value, so return defaultValue instead
        return defaultValue;
    }

    public static T GetEncryptedObject<T>(string key, T defaultValue = null) where T : class {
        var stringValue = GetEncryptedString(key);
        if (!string.IsNullOrEmpty(stringValue))
            return JsonCore.Deserialize<T>(stringValue);

        return defaultValue;
    }

    public static T GetEncryptedEnum<T>(string key, T defaultValue = default) where T : Enum {
        var stringValue = GetEncryptedString(key);

        if (!string.IsNullOrEmpty(stringValue)) return (T)Enum.Parse(typeof(T), stringValue);

        return defaultValue;
    }
}

}

