using System.Globalization;

namespace GameDemo
{
    public static class TetrisPreferences
    {
        public static long BestScore
        {
            get => long.TryParse(PlayerPrefsUtility.GetEncryptedString("Tetris.BestScore"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;
            private set => PlayerPrefsUtility.SetEncryptedString("Tetris.BestScore", value.ToString(CultureInfo.InvariantCulture));
        }
        public static bool Ghost
        {
            get => PlayerPrefsUtility.GetEncryptedBool("Tetris.Ghost", true);
            set => PlayerPrefsUtility.SetEncryptedBool("Tetris.Ghost", value);
        }
        public static void Record(long score) { if (score > BestScore) { BestScore = score; ArchiveManager.Save(); } }
    }
}
