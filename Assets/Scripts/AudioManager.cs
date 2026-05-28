using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    public static AudioManager Instance => instance;

    private AudioSource bgmSource;
    private AudioSource sfxSource;

    // 音效频率参数（程序化生成）
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.volume = 0.3f;
        bgmSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = 0.7f;
        sfxSource.playOnAwake = false;

        StartCoroutine(PlayBGM());
    }

    IEnumerator PlayBGM()
    {
        while (true)
        {
            AudioClip bgm = GenerateBGMClip();
            bgmSource.clip = bgm;
            bgmSource.Play();
            yield return new WaitForSeconds(bgm.length);
            Destroy(bgm);
        }
    }

    public void PlayMoveSound()
    {
        if (sfxSource.isPlaying) return;
        AudioClip clip = GenerateTickClip(440f, 0.05f);
        sfxSource.PlayOneShot(clip, 0.3f);
        Destroy(clip, 0.1f);
    }

    public void PlayBumpSound()
    {
        AudioClip clip = GenerateTickClip(200f, 0.15f);
        sfxSource.PlayOneShot(clip, 0.5f);
        Destroy(clip, 0.2f);
    }

    public void PlayWinSound()
    {
        AudioClip clip = GenerateWinClip();
        sfxSource.PlayOneShot(clip, 0.8f);
        Destroy(clip, clip.length + 0.1f);
    }

    // 程序化生成BGM - 简单的循环旋律
    AudioClip GenerateBGMClip()
    {
        int sampleRate = 44100;
        float duration = 4f;
        int samples = Mathf.FloorToInt(sampleRate * duration);
        float[] data = new float[samples];

        // 简单琶音旋律
        float[] notes = { 262f, 330f, 392f, 523f, 392f, 330f, 262f, 294f };
        float noteDuration = duration / notes.Length;
        float fadeInOut = 0.05f;

        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            int noteIndex = Mathf.FloorToInt(t / noteDuration) % notes.Length;
            float freq = notes[noteIndex];
            float noteTime = t % noteDuration;

            // 正弦波 + 柔和泛音
            float sample = Mathf.Sin(2 * Mathf.PI * freq * t) * 0.5f;
            sample += Mathf.Sin(2 * Mathf.PI * freq * 2 * t) * 0.15f;
            sample += Mathf.Sin(2 * Mathf.PI * freq * 0.5f * t) * 0.2f;

            // 包络
            float env = 1f;
            if (noteTime < fadeInOut) env = noteTime / fadeInOut;
            else if (noteTime > noteDuration - fadeInOut) env = (noteDuration - noteTime) / fadeInOut;

            data[i] = sample * 0.4f * env;
        }

        AudioClip clip = AudioClip.Create("BGM", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip GenerateTickClip(float freq, float duration)
    {
        int sampleRate = 44100;
        int samples = Mathf.FloorToInt(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = 1f - (t / duration);
            envelope = Mathf.Pow(envelope, 3);
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * envelope * 0.3f;
        }

        AudioClip clip = AudioClip.Create("SFX", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip GenerateWinClip()
    {
        int sampleRate = 44100;
        float duration = 1.5f;
        int samples = Mathf.FloorToInt(sampleRate * duration);
        float[] data = new float[samples];

        // 上行音阶
        float[] notes = { 523f, 659f, 784f, 1047f };

        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float noteDuration = duration / notes.Length;
            int noteIndex = Mathf.FloorToInt(t / noteDuration);
            if (noteIndex >= notes.Length) noteIndex = notes.Length - 1;
            float freq = notes[noteIndex];
            float noteTime = t % noteDuration;

            float sample = Mathf.Sin(2 * Mathf.PI * freq * t);
            sample += Mathf.Sin(2 * Mathf.PI * freq * 1.5f * t) * 0.3f;

            float env = 1f - (noteTime / noteDuration);
            env = Mathf.Pow(env, 2);

            data[i] = sample * env * 0.5f;
        }

        AudioClip clip = AudioClip.Create("WinSFX", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}