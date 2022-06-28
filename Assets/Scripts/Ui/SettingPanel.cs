using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingPanel : MonoBehaviour
{
    //“Ù–ß
    public void SoundToggleClick(bool isToggle)
    {
        // DataManager.instance.saveSystemData.isPlaySound = isToggle;
    }

    //“Ù¿÷
    public void MusicToggleClick(bool isToggle)
    {
       // DataManager.instance.saveSystemData.isPlayMusic = isToggle;
        if (isToggle)
        {
            //SoundManager.instance.bgMusicAudioSource.Play();
        }
        else
        {
           // SoundManager.instance.bgMusicAudioSource.Pause();
        }
    }   

    public void VibrateToggleClick(bool isToggle)
    {
        //DataManager.instance.saveSystemData.isVibrate = isToggle;
       // if (DataManager.instance.saveSystemData.isVibrate) SoundManager.instance.Vibrate();

    }
}
