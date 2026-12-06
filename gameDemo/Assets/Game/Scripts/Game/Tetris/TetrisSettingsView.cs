using UnityEngine.UI;
using TMPro;

namespace GameDemo
{
    public sealed class TetrisSettingsView : UIView
    {
        private PrefabBinder binder;
        protected override void OnCreate()
        {
            binder = GetComponent<PrefabBinder>();
            binder.SetButton("Back", () => TetrisGame.Instance.CloseSettings());
            binder.SetToggle("Sound", value => { AudioKit.Settings.IsSoundOn.Value = value; ArchiveManager.Save(); });
            binder.SetToggle("Ghost", value => { TetrisPreferences.Ghost = value; ArchiveManager.Save(); });
            binder.SetSlider("Volume", value =>
            {
                AudioKit.Settings.SoundVolume.Value = value;
                binder.GetObj<TMP_Text>("VolumeValue").text = $"{value * 100:0}%";
            });
        }
        protected override void OnOpen(object data)
        {
            binder.GetObj<Toggle>("Sound").SetIsOnWithoutNotify(AudioKit.Settings.IsSoundOn.Value);
            binder.GetObj<Toggle>("Ghost").SetIsOnWithoutNotify(TetrisPreferences.Ghost);
            var volume = AudioKit.Settings.SoundVolume.Value;
            binder.GetObj<Slider>("Volume").SetValueWithoutNotify(volume);
            binder.GetObj<TMP_Text>("VolumeValue").text = $"{volume * 100:0}%";
        }
        protected override void OnClose() => ArchiveManager.Save();
    }
}
