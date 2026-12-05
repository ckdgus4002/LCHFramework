// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Linq;
using System.Threading;
using LCHFramework.Extensions;
using LCHFramework.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LCHFramework.Managers.UI
{
    public class Loading : Loading<Loading>
    {
    }
    
    [RequireComponent(typeof(CanvasGroup))]
    public class Loading<T> : MonoSingleton<T>, ILoadSceneUI where T : Loading<T>
    {
        public const float DefaultFadeInDuration = 0.5f;
        public const float DefaultFadeOutDuration = 0.5f;
        public const string DefaultLoadingMessage = "";
        
        
        
        public TMP_Text messageText;
        public Slider slider;
        
        
        private GameObject wrapper;
        private CancellationTokenSource cancellationTokenSource;
        
        
        public override bool IsShown => wrapper.activeInHierarchy;
        
        protected override bool IsDontDestroyOnLoad => transform.parent == null;
        
        public virtual string[] LoadingMessages => _loadingMessages ??= new[] { DefaultLoadingMessage };
        private string[] _loadingMessages;
        
        private CanvasGroup CanvasGroup => _canvasGroup == null ? _canvasGroup = GetComponent<CanvasGroup>() : _canvasGroup;
        private CanvasGroup _canvasGroup;
        
        
        
        private void Reset()
        {
            messageText = GetComponentsInChildren<TMP_Text>().FirstOrDefault(t => t.name.Contains("Message", StringComparison.OrdinalIgnoreCase) && t.name.Contains("Text", StringComparison.OrdinalIgnoreCase));
            slider = GetComponentInChildren<Slider>();
        }
        
        protected override void Awake()
        {
            base.Awake();
            
            wrapper = transform.GetChild(0).gameObject;
        }
        
        
        
        public Awaitable LoadAsync(Func<float> getPercentOrNull, Func<bool> getIsDone)
            => LoadAsync(() => LoadingMessages.Pick(), DefaultFadeInDuration, DefaultFadeOutDuration, getPercentOrNull, getIsDone);
        
        public async Awaitable LoadAsync(Func<string> getMessage, float fadeInDuration, float fadeOutDuration, Func<float> getPercentOrNull, Func<bool> getIsDone)
        {
            CancellationTokenSourceUtility.RestartTokenSource(ref cancellationTokenSource);
            
            wrapper.SetActive(true);
            var startTime = Time.time;
            while (true)
            {
                CanvasGroup.alpha = (Time.time - startTime) / fadeInDuration;
                var message = getMessage.Invoke();
                messageText.SetActive(!string.IsNullOrEmpty(message));
                messageText.text = message;
                var isDone = getIsDone.Invoke();
                slider.value = isDone ? 1 
                    : getPercentOrNull != null && startTime + fadeInDuration <= Time.time ? getPercentOrNull.Invoke() 
                    : 0;
                if (!isDone)
                {
                    await Awaitable.NextFrameAsync(cancellationTokenSource.Token).SuppressCancellationThrow();
                    if (cancellationTokenSource == null || cancellationTokenSource.IsCancellationRequested) return;
                }
                else
                    break;
            }
            
            var endTime = Time.time;
            while (true)
            {
                CanvasGroup.alpha = 1 - (Time.time - endTime) / fadeOutDuration;
                var message = getMessage.Invoke();
                messageText.SetActive(!string.IsNullOrEmpty(message));
                messageText.text = message;
                slider.value = 1;
                if (Time.time - endTime <= fadeOutDuration)
                {
                    await Awaitable.NextFrameAsync(cancellationTokenSource.Token).SuppressCancellationThrow();
                    if (cancellationTokenSource == null || cancellationTokenSource.IsCancellationRequested) return;
                }
                else
                    break;
            }
            
            wrapper.SetActive(false);
        }
    }
}