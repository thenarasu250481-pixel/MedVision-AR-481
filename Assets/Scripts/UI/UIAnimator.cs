using System.Collections;
using UnityEngine;

namespace ARMedicalAnatomy.UI
{
    public static class UIAnimator
    {
        public static Coroutine FadeAndSlideIn(MonoBehaviour host, CanvasGroup group, RectTransform rect, float duration = 0.28f, float slideDistance = 36f)
        {
            return host.StartCoroutine(AnimateFadeSlide(group, rect, duration, slideDistance));
        }

        public static Coroutine PulseTransform(MonoBehaviour host, Transform target, float peakScale = 1.07f, float duration = 0.22f)
        {
            return host.StartCoroutine(AnimatePulse(target, peakScale, duration));
        }

        private static IEnumerator AnimateFadeSlide(CanvasGroup group, RectTransform rect, float duration, float slideDistance)
        {
            if (group == null || rect == null)
            {
                yield break;
            }

            Vector2 endPos = rect.anchoredPosition;
            Vector2 startPos = endPos - new Vector2(0f, slideDistance);

            float elapsed = 0f;
            group.alpha = 0f;
            rect.anchoredPosition = startPos;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f); // EaseOutCubic
                group.alpha = eased;
                rect.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, eased);
                yield return null;
            }

            group.alpha = 1f;
            rect.anchoredPosition = endPos;
        }

        private static IEnumerator AnimatePulse(Transform target, float peakScale, float duration)
        {
            if (target == null)
            {
                yield break;
            }

            Vector3 baseScale = Vector3.one;
            float half = duration * 0.5f;
            float t = 0f;

            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / half);
                target.localScale = Vector3.Lerp(baseScale, baseScale * peakScale, p);
                yield return null;
            }

            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / half);
                target.localScale = Vector3.Lerp(baseScale * peakScale, baseScale, p);
                yield return null;
            }

            target.localScale = baseScale;
        }
    }
}
