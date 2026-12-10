using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LongRoad.Managers
{
    public class SunManager : LongRoadBehaviour
    {
        [SerializeField]
        private Light2D sun;

        public float Intensity => sun.intensity;
        public Color Color => sun.color;

        private Tween intensityChangeTween = null;
        private Tween colorChangeTween = null;

        public override void Init()
        {
            sun.color = Color.white;
        }

        public void SetIntensity(float newValue, float time = 0, Ease easing = Ease.Linear)
        {
            intensityChangeTween?.Kill();

            if (time <= 0)
            {
                sun.intensity = newValue;
                return;
            }

            intensityChangeTween = DOTween.To(() => sun.intensity, (val) => sun.intensity = val, newValue, time)
                                          .SetEase(easing);

            intensityChangeTween.onComplete = () =>
            {
                intensityChangeTween = null;
            };

            intensityChangeTween.Play();
        }

        public void SetColor(Color newValue, float time = 0, Ease easing = Ease.Linear)
        {
            colorChangeTween?.Kill();

            if (time <= 0)
            {
                sun.color = newValue;
                return;
            }

            colorChangeTween = DOTween.To(() => sun.color, (val) => sun.color = val, newValue, time)
                                      .SetEase(easing);

            colorChangeTween.onComplete = () =>
            {
                colorChangeTween = null;
            };

            colorChangeTween.Play();
        }

        public override void Dispose()
        {
            intensityChangeTween?.Kill();
            colorChangeTween?.Kill();
        }
    }
}
