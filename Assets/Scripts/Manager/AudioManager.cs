using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//声音管理器
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private AudioSource bgmSource; //播放背景音乐的音频
    private void Awake()
    {
        Instance = this;
        Debug.Log("AudioManager Awake");
    }

    //初始化
    public void Init()
    {
        bgmSource = gameObject.AddComponent<AudioSource>();
    }

    //播放背景音乐
    public void PlayBGM(string name,bool isLoop = true)
    {
        //加载BGM声音剪辑
        AudioClip clip = Resources.Load<AudioClip>("Sounds/BGM/" + name);
        bgmSource.clip = clip;//设置音频剪辑
        bgmSource.loop = isLoop; //设置是否循环播放
        bgmSource.Play(); //播放音频

        Debug.Log("播放音乐"+name);
        Debug.Log(clip);
    }
    //播放音效
    public void PlayEffect(string name)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + name);
        AudioSource.PlayClipAtPoint(clip,transform.position);//播放
    }
}
