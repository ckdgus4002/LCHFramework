// Copyright (c) 2026 LCH (ckdgus4002@gmail.com). All rights reserved.

using UnityEngine;

namespace LCHFramework.Extensions
{
    public static class AudioSourceExtension
    {
        public static bool IsStopped(this AudioSource audioSource) => audioSource == null || (!audioSource.isPlaying && audioSource.timeSamples < 1);
    }
}