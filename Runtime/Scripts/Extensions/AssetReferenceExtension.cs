// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine.AddressableAssets;
#if UNITY_EDITOR
using UnityEditor.AddressableAssets;
#else
using System.Linq;
#endif
#if !UNITY_EDITOR && UNITY_WEBGL
using System.Collections.Generic;
using UnityEngine.ResourceManagement.ResourceLocations;
#endif

namespace LCHFramework.Extensions
{
    public static class AssetReferenceExtension
    {
        public static string GetAddress(this AssetReference assetReference)
        {
#if UNITY_EDITOR
            var assetEntry = AddressableAssetSettingsDefaultObject.Settings == null ? null : AddressableAssetSettingsDefaultObject.Settings.FindAssetEntry(assetReference.AssetGUID);
            return assetEntry == null ? string.Empty : assetEntry.address;
#elif !UNITY_WEBGL
            return Addressables.LoadResourceLocationsAsync(assetReference.RuntimeKey).WaitForCompletion().FirstOrDefault().PrimaryKey;
#else
            foreach (var t in Addressables.ResourceLocators)
                if (t.Locate(assetReference.RuntimeKey, null, out var locations))
                    if (locations.Exists()) return locations.First().PrimaryKey;
                    else break;   
            return string.Empty;
#endif
        }
        
        public static bool IsEmpty(this AssetReference assetReference) => !UnityEngine.Application.isPlaying ? assetReference.AssetGUID == string.Empty : !assetReference.RuntimeKeyIsValid();
    }
}