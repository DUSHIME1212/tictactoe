using UnityEngine;

namespace TicTacToe.Utilities
{
    /// <summary>
    /// Helper class for platform-specific functionality
    /// </summary>
    public static class PlatformHelper
    {
        public static bool IsMobile()
        {
            #if UNITY_ANDROID || UNITY_IOS
            return true;
            #else
            return false;
            #endif
        }

        public static bool IsWebGL()
        {
            #if UNITY_WEBGL
            return true;
            #else
            return false;
            #endif
        }

        public static bool IsStandalone()
        {
            #if UNITY_STANDALONE
            return true;
            #else
            return false;
            #endif
        }

        public static string GetPlatformName()
        {
            #if UNITY_ANDROID
            return "Android";
            #elif UNITY_IOS
            return "iOS";
            #elif UNITY_WEBGL
            return "WebGL";
            #elif UNITY_STANDALONE_WIN
            return "Windows";
            #elif UNITY_STANDALONE_OSX
            return "macOS";
            #elif UNITY_STANDALONE_LINUX
            return "Linux";
            #else
            return "Unknown";
            #endif
        }
    }
}