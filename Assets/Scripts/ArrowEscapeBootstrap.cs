using UnityEngine;

namespace Jiantou.ArrowEscape
{
    public static class ArrowEscapeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureGameIsPresent()
        {
            if (Object.FindFirstObjectByType<ArrowEscapeGame>() != null)
            {
                return;
            }

            var gameObject = new GameObject("Arrow Escape Game");
            gameObject.AddComponent<ArrowEscapeGame>();
        }
    }
}
