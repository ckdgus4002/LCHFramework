// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections;
using System.Collections.Generic;
using LCHFramework.Extensions;
using LCHFramework.Utilities;
using UniRx;
using UnityEngine;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

// ReSharper disable StaticMemberInGenericType
namespace LCHFramework.Managers
{
    public enum AudioPlayType
    {
        /// 동시 재생.
        NestableAudio, 
        /// 재생중이던것을 멈추고 재생.
        StoppableAudio, 
        /// 재생중이지 않으면 재생.
        SkippableAudio, 
    }
    
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial struct SoundPlayResult
    {
        public static SoundPlayResult fail = new() { isFail = true };
        
        public bool isFail;
        public bool isSuccess;
        public float audioClipLength;
        public AudioSource audioSource;
    }
    
    public partial class SoundManager : SoundManager<SoundManager>
    {
    }
    
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial class SoundManager<T> : MonoSingleton<T> where T : SoundManager<T>
    {
        public const string Bgm = "Bgm";
        public const string Narration = "Narration";
        public const string Sfx = "Sfx";
        public const string DefaultAudioSourcePoolName = Sfx;
        public const AudioPlayType DefaultAudioPlayType = AudioPlayType.NestableAudio;
        public const float DefaultVolume = 1f;
        public const bool DefaultLoop = false;
        public const float FadeDuration = 1f;
        private const string MasterVolumePrefsKey = "MasterVolume";

        // Keep the fixed channel map. Awake reloads volumes from PlayerPrefs each session.
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        private static readonly Dictionary<string, string> LocalVolumesPrefsKey = new() { { Bgm, $"{Bgm}Volume" }, { Narration, $"{Narration}Volume" }, { Sfx, $"{Sfx}Volume" }, };
        
        
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        public static readonly ReactiveProperty<float> MasterVolume = new();
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        public static readonly Dictionary<string, ReactiveProperty<float>> LocalVolumes = new() { { Bgm, new ReactiveProperty<float>() }, { Narration, new ReactiveProperty<float>() }, { Sfx, new ReactiveProperty<float>() }, };
        
        
        public static float TimeScale
        {
            get => _timeScale;
            set
            {
                Instance.audioSourcePools.ForEach(t => t.Value.SetAudioSourcesTimeScale(value));
                _timeScale = value;
            }
        }
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        private static float _timeScale;
        
        
        
        public static IEnumerator FadeAudioSourceVolumeCor(AudioSource audioSource, float startVolume, float endVolume, float duration = FadeDuration, Action callback = null)
        {
            var startTime = Time.time;
            var endTime = startTime + Mathf.Min(audioSource.clip.length, duration);
            while (audioSource != null && Time.time < endTime)
            {
                audioSource.volume = Mathf.Lerp(startVolume, endVolume, (Time.time - startTime) / (endTime - startTime));
                yield return null;
            }
            if (audioSource != null) audioSource.volume = endVolume;
            callback?.Invoke();
        }
        
        
        
        public readonly Dictionary<string, AudioSourcePool> audioSourcePools = new();
        
        
        protected override bool IsDontDestroyOnLoad => transform.parent == null;
        
        public override bool IsDestroyPrevInstance => false;
        
        
        
        protected override void Awake()
        {
            base.Awake();
            
            MasterVolume.Value = PlayerPrefs.GetFloat(MasterVolumePrefsKey, DefaultVolume);
            MasterVolume.Subscribe(value => OnVolumeChanged(MasterVolumePrefsKey, value)).AddTo(this);
            foreach (var (poolName, localVolume) in LocalVolumes)
            {
                var go = new GameObject($"{poolName}");
                go.transform.SetParent(transform);
                audioSourcePools.Add(poolName, go.AddComponent<AudioSourcePool>());
                
                localVolume.Value = PlayerPrefs.GetFloat(LocalVolumesPrefsKey[poolName], DefaultVolume);
                localVolume.Subscribe(value => OnVolumeChanged(LocalVolumesPrefsKey[poolName], value)).AddTo(this);
            }
        }
        
        protected override void OnEnable()
        {
            base.OnEnable();
            
            TimeScale = Time.timeScale;
        }
        
        
        
        protected virtual void OnVolumeChanged(string prefsKey, float volume) => PlayerPrefsUtility.SetFloat(prefsKey, volume);
        
        
        
        public async Awaitable<SoundPlayResult> PlayAsync(string audioClipAddress, string audioSourcePoolName = DefaultAudioSourcePoolName, AudioPlayType audioPlayType = DefaultAudioPlayType, float volume = DefaultVolume, bool loop = DefaultLoop, Vector3? position = null, bool canFadeAudioSourceVolume = false)
        {
            var audioClip = await AddressablesLoadManager<AudioClip>.LoadAssetAsync(audioClipAddress).ToAwaitable();
            return Play(audioClip, audioSourcePoolName, audioPlayType, volume, loop, position, canFadeAudioSourceVolume);
        }
        
        public SoundPlayResult Play(string audioClipAddress, string audioSourcePoolName = DefaultAudioSourcePoolName, AudioPlayType audioPlayType = DefaultAudioPlayType, float volume = DefaultVolume, bool loop = DefaultLoop, Vector3? position = null, bool canFadeAudioSourceVolume = false)
        {
            var audioClip = AddressablesLoadManager<AudioClip>.LoadAssetAsync(audioClipAddress).WaitForCompletion();
            return Play(audioClip, audioSourcePoolName, audioPlayType, volume, loop, position, canFadeAudioSourceVolume);
        }
        
        public virtual SoundPlayResult Play(AudioClip audioClip, string audioSourcePoolName = DefaultAudioSourcePoolName, AudioPlayType audioPlayType = DefaultAudioPlayType, float volume = DefaultVolume, bool loop = DefaultLoop, Vector3? position = null, bool canFadeAudioSourceVolume = false)
        {
            var audioSourcePool = !audioSourcePools.TryGetValue(audioSourcePoolName, out var result) ? audioSourcePools[DefaultAudioSourcePoolName] : result;
            var soundPlayResult = audioSourcePool.Play(audioClip, volume, loop, position ?? transform.position, audioPlayType, canFadeAudioSourceVolume);
            Debug.Log($"[{nameof(SoundManager)}] {nameof(Play)}: {(audioClip == null ? "null" : audioClip.name)}, Result: {soundPlayResult.isSuccess}, {nameof(audioPlayType)}: {audioPlayType}, {nameof(volume)}: {volume}, {nameof(loop)}: {loop}.");
            return soundPlayResult;
        }
        
        public void StopAll() => audioSourcePools.ForEach(t => t.Value.StopAllAudioSources());
        
        public void PauseAll() => audioSourcePools.ForEach(t => t.Value.PauseAllAudioSources());
        
        public void UnPauseAll() => audioSourcePools.ForEach(t => t.Value.UnPauseAllAudioSources());
        
        public void ClearAll() => audioSourcePools.ForEach(t => t.Value.ClearAudioSourcePool());
    }
}