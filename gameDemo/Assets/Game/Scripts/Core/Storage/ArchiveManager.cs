using UnityEngine;

// Common archive entry point, without Arrow3D-specific reward and SDK dependencies.
namespace GameDemo
{
public static class ArchiveManager
{
    public static readonly SaveIntBindableProperty Level = new SaveIntBindableProperty("Level", 1);
    public static bool Vibrate {
        get => PlayerPrefsUtility.GetEncryptedBool("Vibrate", false);
        set => PlayerPrefsUtility.SetEncryptedBool("Vibrate", value);
    }
    public static void Save() => PlayerPrefs.Save();
}


}

