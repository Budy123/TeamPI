using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataSaver : SingleTone<DataSaver>
{
    public void SaveData()
    {
        PlayerPrefs.SetFloat("SoundVolumn_Main", DataController._Instance.MainSoundVolumn);
        PlayerPrefs.SetFloat("SoundVolumn_BGM", DataController._Instance.BackgorundMusicVolumn);
        PlayerPrefs.SetFloat("SoundVolumn_SE", DataController._Instance.SoundEffectVolumn);
        PlayerPrefs.SetFloat("SoundVolumn_UI", DataController._Instance.UIVolumn);
    }

    public void LoadData()
    {
        DataController._Instance.MainSoundVolumn = PlayerPrefs.GetFloat("SoundVolumn_Main");
        DataController._Instance.BackgorundMusicVolumn =  PlayerPrefs.GetFloat("SoundVolumn_BGM");
        DataController._Instance.SoundEffectVolumn =  PlayerPrefs.GetFloat("SoundVolumn_SE");
        DataController._Instance.UIVolumn = PlayerPrefs.GetFloat("SoundVolumn_UI");
    }
}
