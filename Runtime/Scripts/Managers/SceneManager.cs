// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;
using LCHFramework.Extensions;
using LCHFramework.Managers.UI;
using LCHFramework.Utilities;
using UniRx;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.U2D;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace LCHFramework.Managers
{
    public interface ILoadSceneUI
    {
        public Awaitable LoadAsync(Func<string> getMessage, float fadeInDuration, float fadeOutDuration, Func<float> getPercentOrNull, Func<bool> getIsDone);
    }
    
    public enum LoadSceneMode
    {
        None,
        LoadingUI,
        ScreenFadeUI,
    }
    
#if UNITY_6000_5_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public static partial class SceneManager
    {
        private static string GetErrorMessage(params object[] args) => string.Format("{0} (이)가 발생하였습니다. 앱을 재시작해주세요.", args);
        
        
        
        private static bool uiIsDone;
        private static int loadSceneProcess;
        private static AsyncOperationHandle<List<IResourceLocator>> updateAddressableCatalogs;
        private static AsyncOperationHandle downloadAddressable;
        private static AsyncOperationHandle<SceneInstance> loadScene;
        
        
        public static bool IsLoadingScene { get; private set; }
        public static string SceneAddress { get; private set; } = string.Empty;
        public static string PrevSceneAddress { get; private set; } = string.Empty;
        private static string[] PrevAtlasAddresses { get; set; } = Array.Empty<string>();
        public static string Message { get; private set; } = string.Empty;
        public static string PrevMessage { get; private set; } = string.Empty;
        
        
        
        public static float DefaultFadeOutDuration(LoadSceneMode loadSceneMode) => loadSceneMode switch
        {
            LoadSceneMode.LoadingUI => Loading.DefaultFadeInDuration,
            LoadSceneMode.ScreenFadeUI => ScreenFader.DefaultFadeInDuration,
            _ => 0
        };
        
        public static float DefaultFadeInDuration(LoadSceneMode loadSceneMode) => loadSceneMode switch
        {
            LoadSceneMode.LoadingUI => Loading.DefaultFadeOutDuration,
            LoadSceneMode.ScreenFadeUI => ScreenFader.DefaultFadeOutDuration,
            _ => 0
        };
        
        public static string DefaultLoadingMessage(LoadSceneMode loadSceneMode) => loadSceneMode switch
        {
            LoadSceneMode.LoadingUI => Loading.DefaultLoadingMessage,
            LoadSceneMode.ScreenFadeUI => ScreenFader.DefaultFadeMessage,
            _ => string.Empty
        };
        
        public static string DefaultErrorMessage(int errorCode, string error) => GetErrorMessage($"{error}{errorCode}");
        
        
        
        public static Awaitable LoadSceneAsync(string sceneAddress, string addressLabel, string[] atlasAddresses, LoadSceneMode loadSceneMode, bool isUpdateCatalogs = true, string message = "")
            => LoadSceneAsync(sceneAddress, addressLabel, atlasAddresses, loadSceneMode, DefaultFadeOutDuration(loadSceneMode), DefaultFadeInDuration(loadSceneMode), DefaultLoadingMessage(loadSceneMode), isUpdateCatalogs, message);
        
        public static Awaitable LoadSceneAsync(string sceneAddress, string addressLabel, string[] atlasAddresses, LoadSceneMode loadSceneMode, float fadeOutDuration, float fadeInDuration, string loadingMessage, bool isUpdateCatalogs = true, string message = "")
            => LoadSceneAsync(sceneAddress, addressLabel, atlasAddresses, loadSceneMode, fadeOutDuration, fadeInDuration, loadingMessage, DefaultErrorMessage, isUpdateCatalogs, message);
        
        public static async Awaitable LoadSceneAsync(string sceneAddress, string addressLabel, string[] atlasAddresses, LoadSceneMode loadSceneMode, float fadeOutDuration, float fadeInDuration, string loadingMessage, Func<int, string, string> getErrorMessage, bool isUpdateCatalogs = true, string message = "")
        {
            var log = $"[{nameof(SceneManager)}/{nameof(LoadSceneAsync)}] {nameof(sceneAddress)}: {sceneAddress}, {nameof(message)}: {message}";
            if (!IsLoadingScene) Debug.Log($"{log}.");
            else { Debug.LogWarning($"{log}, {nameof(IsLoadingScene)}: {IsLoadingScene}!"); return; }
            
            
            SoundManager.Instance.StopAll();
            IsLoadingScene = true;
            uiIsDone = false;
            loadSceneProcess = -1;
            updateAddressableCatalogs = default;
            downloadAddressable = default;
            loadScene = default;
            PrevMessage = Message;
            Message = message;
            
            
            var startTime = Time.time;
            var loadSceneUIorNull = (ILoadSceneUI)(loadSceneMode switch
            {
                LoadSceneMode.LoadingUI => Loading.Instance,
                LoadSceneMode.ScreenFadeUI => ScreenFader.Instance,
                _ => null
            });
            if (loadSceneUIorNull != null) _ = loadSceneUIorNull.LoadAsync(
                () => {
                    var isValid = (loadSceneProcess < 1 ? updateAddressableCatalogs : loadSceneProcess < 2 ? downloadAddressable : loadScene).IsValid();
                    if (!isValid) return loadingMessage;
                    
                    var operationException = loadSceneProcess < 1 ? $"{updateAddressableCatalogs.OperationException}" : loadSceneProcess < 2 ? AddressablesManager.GetDownloadError(downloadAddressable) : $"{loadScene.OperationException}";
                    var status = (loadSceneProcess < 1 ? updateAddressableCatalogs : loadSceneProcess < 2 ? downloadAddressable : loadScene).Status;
                    var hasOperationException = !string.IsNullOrEmpty(operationException);
                    if (hasOperationException) UnityEngine.Debug.LogException(new Exception(operationException));
                    return hasOperationException ? getErrorMessage(loadSceneProcess, "오류")
                        : status == AsyncOperationStatus.Failed ? getErrorMessage(loadSceneProcess, "실패")
                        : loadingMessage;
                },
                fadeOutDuration,
                fadeInDuration,
                () => {
                    var isValid = (loadSceneProcess < 1 ? updateAddressableCatalogs : loadSceneProcess < 2 ? downloadAddressable : loadScene).IsValid();
                    if (!isValid) return 0;
                    
                    var percentComplete = (loadSceneProcess < 1 ? updateAddressableCatalogs : loadSceneProcess < 2 ? downloadAddressable : loadScene).PercentComplete;
                    return Math.Min(Time.time - (startTime + fadeOutDuration), percentComplete);
                },
                () => uiIsDone);
            MessageBroker.Default.Publish(new LoadSceneFadeOutMessage { sceneAddress = PrevSceneAddress, nextSceneAddress = sceneAddress });
            await Awaitable.WaitForSecondsAsync(fadeOutDuration);
            
            
            await UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("LoadScene");
            
            
            SoundManager.Instance.ClearAll();
            PrevAtlasAddresses.ForEach(AddressablesLoadManager<SpriteAtlas>.ReleaseAsset);
            // await Resources.UnloadUnusedAssets();
            // GC.Collect();
            loadSceneProcess = 0;
            if (isUpdateCatalogs) await AddressablesManager.UpdateCatalogsAsync(true, 
                null, 
                updateCatalogs => updateAddressableCatalogs = updateCatalogs,
                result => result?.ForEach((t, i) => Debug.Log($"Update Catalogs({i}): {t}. {string.Join(", ", t)}"))
            );
            
            
            loadSceneProcess = 1;
            await AddressablesManager.DownloadAsync(addressLabel,
                null, 
                downloadSizeByte => {
                    Debug.Log($"Download Size: {FileUtility.ToHumanReadableFileSize(downloadSizeByte)}");
                    return AwaitableUtility.FromResult(true);
                },
                download => downloadAddressable = download
            );
            
            
            PrevAtlasAddresses = atlasAddresses;
            await atlasAddresses.Select(AddressablesLoadManager<SpriteAtlas>.LoadAssetAsync).ForEachAsync(async loadAtlas => await loadAtlas.ToAwaitable());
            
            
            loadSceneProcess = 2;
            PrevSceneAddress = SceneAddress;
            SceneAddress = sceneAddress;
            await (loadScene = Addressables.LoadSceneAsync(sceneAddress)).ToAwaitable();
            
            
            await MessageBroker.Default.Receive<LoadSceneFadeInMessage>().Where(t => t.sceneAddress == sceneAddress).First();
            
            
            await Awaitable.WaitForSecondsAsync(startTime + fadeOutDuration + 1 - Time.time);
            
            
            uiIsDone = true;
            await Awaitable.WaitForSecondsAsync(fadeInDuration);
            
            
            IsLoadingScene = false;
            MessageBroker.Default.Publish(new LoadSceneCompletedMessage { prevSceneAddress = PrevSceneAddress, sceneAddress = sceneAddress });
        }
        
        
        
        public struct LoadSceneFadeOutMessage { public string sceneAddress; public string nextSceneAddress; }
    
        public struct LoadSceneFadeInMessage { public string sceneAddress; }
    
        public struct LoadSceneCompletedMessage { public string prevSceneAddress; public string sceneAddress; }
    }
}