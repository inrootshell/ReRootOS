using UnityEngine;
using System.Collections.Generic;
public class AudioManager : MonoBehaviour               //音频管理器
{
    private static AudioManager instance;               //管理器实例

    private AudioSource audioSource;                    //音源组件

    private float audioMaxVolume = 100f;                //最大声音

    private Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();

    private const string audioPath = "Audios/";
    public static AudioManager Instance                 //用于获取单例的属性器
    {
        get 
        {
            return instance;
        }
    }

    private void Awake()
    {
        if(null == instance)            //如果实例为空
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            instance = this;            //将当前对象实例设置为实例
            DontDestroyOnLoad(this);    //过场景保存
        }
        else
        {
            Destroy(this);              //如果出现多余的实例则销毁
        }
    }

    public AudioClip LoadAudioClip(string audioClipName)    //加载声音片段
    {
        if(false == audioDict.ContainsKey(audioClipName))   //字典中没有该音频
        {
            Debug.Log(audioPath + audioClipName);
            AudioClip audioClip = Resources.Load<AudioClip>(audioPath + audioClipName); //加载音频
            
            if(null == audioClip)
            {
                Debug.LogError("Audio loading failed!");
                return null;
            }

            audioDict.Add(audioClip.name, audioClip);       //加载并添加音频资源
        }
        return audioDict[audioClipName];                    //返回音频片段
    }

    public void SetAudioVolume(float volume)                //声音最大为100
    {
        audioSource.volume = volume / audioMaxVolume;
    }

    public void SetAudioClip(AudioClip audioClip)
    {
        audioSource.clip = audioClip;
    }

    public void PlaySound(string soundName)                 //播放音效
    {
        audioSource.PlayOneShot(LoadAudioClip(soundName));
    }

    public void PlayAudioClip(string audioClipName)         //播放音频
    {
        audioSource.clip = LoadAudioClip(audioClipName);
        audioSource.Play();
    }
}
