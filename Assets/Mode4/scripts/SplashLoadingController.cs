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
            // Give the existing Canvas a frame to display the completed bar before activating the next scene.
            yield return null;
            loading.allowSceneActivation = true;
        }

        void UpdateProgress(float value)
        {
            Progress = Mathf.Clamp01(value);
            if (progressFill != null) progressFill.fillAmount = Progress;
            if (percentageText != null) percentageText.text = Mathf.FloorToInt(Progress * 100f) + "%";
        }
    }
}
