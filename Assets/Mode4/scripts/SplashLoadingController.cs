using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WeDraw.Mode4
{
    /// <summary>Updates the saved splash UI and opens build index 1 after the configured minimum duration.</summary>
    [DisallowMultipleComponent]
    public sealed class SplashLoadingController : MonoBehaviour
    {
        const int TargetSceneIndex = 1;

        [Header("Loading timing")]
        [Tooltip("Minimum splash duration in seconds. Activation also waits for scene index 1 to finish preparing.")]
        [SerializeField, Min(0f)] float loadingSeconds = 3f;

        [Header("Saved UI references")]
        [SerializeField] Image progressFill;
        [SerializeField] TMP_Text percentageText;

        [Header("Optional loading presentation")]
        [SerializeField] LoadingScreenMotion motion;

        public float Progress { get; private set; }
        public float LoadingSeconds => loadingSeconds;

        IEnumerator Start()
        {
            UpdateProgress(0f);
            if (SceneManager.sceneCountInBuildSettings <= TargetSceneIndex)
            {
                Debug.LogError("Splash needs an enabled scene at build index 1. Add Splash at 0 and the main scene at 1.", this);
                yield break;
            }

            AsyncOperation loading = SceneManager.LoadSceneAsync(TargetSceneIndex, LoadSceneMode.Single);
            if (loading == null) yield break;
            loading.allowSceneActivation = false;
            float elapsed = 0f;
            float duration = Mathf.Max(0f, loadingSeconds);
            while (elapsed < duration || loading.progress < 0.9f)
            {
                elapsed += Time.unscaledDeltaTime;
                float timerProgress = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
                UpdateProgress(Mathf.Min(timerProgress, Mathf.Clamp01(loading.progress / 0.9f)));
                yield return null;
            }

            UpdateProgress(1f);
            bool revealWithOverlay = motion != null && motion.CanPresent;
            GameObject overlayRoot = null;
            if (revealWithOverlay)
            {
                // Keep the opaque splash above the next scene during its activation frame.
                var canvas = GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    canvas = canvas.rootCanvas;
                    canvas.overrideSorting = true;
                    canvas.sortingOrder = short.MaxValue;
                    overlayRoot = canvas.transform.root.gameObject;
                }
                else overlayRoot = transform.root.gameObject;

                DontDestroyOnLoad(overlayRoot);
                yield return motion.PlayCompletion(false);
            }
            else yield return null;

            loading.allowSceneActivation = true;
            if (!revealWithOverlay) yield break;

            while (!loading.isDone) yield return null;
            // Let the destination run Start and its first layout/render before revealing it.
            yield return null;
            Canvas.ForceUpdateCanvases();
            yield return null;
            if (motion != null && motion.CanPresent) yield return motion.PlayExitFade();
            if (overlayRoot != null) Destroy(overlayRoot);
        }

        void UpdateProgress(float value)
        {
            Progress = Mathf.Clamp01(value);
            if (motion != null && motion.CanPresent)
            {
                motion.SetProgress(Progress);
                return;
            }
            if (progressFill != null) progressFill.fillAmount = Progress;
            if (percentageText != null) percentageText.text = Mathf.FloorToInt(Progress * 100f) + "%";
        }
    }
}
