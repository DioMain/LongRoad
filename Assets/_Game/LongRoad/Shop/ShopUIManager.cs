using DG.Tweening;
using LongRoad.Services;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LongRoad.Shop
{
    public class ShopUIManager : LongRoadBehaviour
    {
        [SerializeField]
        private Canvas canvas;
        [SerializeField]
        private RectTransform body;
        [SerializeField]
        private Light2D lamp;
        [SerializeField]
        private AudioClip enterSound;
        [SerializeField]
        private AudioSource shopMusicSource;
        [Space]
        [SerializeField]
        private LongRoadBehaviour[] uiElements;

        public ShopService.ShopItem SelectedItem { get; private set; }

        private Coroutine enterCoroutine;
        private Coroutine exitCoroutine;

        private Sequence lampRotateSeq = null;

        public event Action<ShopService.ShopItem> OnItemSelected;

        public override void Init()
        {
            body.anchoredPosition = new Vector2(1700, 0);
            canvas.gameObject.SetActive(false);

            Local.Shop.OnEnter += EnterHandle;
            Local.Shop.OnExit += ExitHandle;

            foreach (var child in uiElements)
            {
                child.Init();
            }
        }

        public void SelectItem(ShopService.ShopItem item)
        {
            SelectedItem = item;

            OnItemSelected?.Invoke(item);
        }

        private void EnterHandle()
        {
            if (enterCoroutine != null)
            {
                Debug.LogWarning("You tried enter to shop while entering");
                return;
            }

            enterCoroutine = StartCoroutine(EnterCoroutine());
        }
        private void ExitHandle()
        {
            if (exitCoroutine != null)
            {
                Debug.LogWarning("You tried exit from shop while exiting");
                return;
            }

            exitCoroutine = StartCoroutine(ExitCoroutine());
        }

        private IEnumerator EnterCoroutine()
        {
            Local.UI.SetActive(false);

            Local.CarModel.Model.SetMute(true);

            shopMusicSource.Play();
            Game.Audio.PauseMusic();

            canvas.gameObject.SetActive(true);

            var seq = DOTween.Sequence();

            Local.Sun.SetIntensity(.2f, 0.7f);

            seq.Append(body.DOAnchorPosX(0, 0.7f).From(new Vector2(1700, 0)).SetEase(Ease.InSine));

            seq.Append(body.DOAnchorPosX(100, 0.1f).SetEase(Ease.OutCubic));

            seq.Append(body.DOAnchorPosX(0, 0.2f).SetEase(Ease.InCubic));

            Game.Audio.PlaySfx(enterSound);

            seq.Play();

            lampRotateSeq = DOTween.Sequence();

            lampRotateSeq.Append(lamp.transform.DORotate(new Vector3(0, 0, 185), 6f).From(new Vector3(0, 0, 175)).SetEase(Ease.InOutSine));
            lampRotateSeq.Append(lamp.transform.DORotate(new Vector3(0, 0, 175), 6f).SetEase(Ease.InOutSine));

            lampRotateSeq.SetLoops(-1).Play();

            yield return seq.WaitForCompletion();

            enterCoroutine = null;
        }
        private IEnumerator ExitCoroutine()
        {
            shopMusicSource.Stop();
            Game.Audio.PlayMusic();

            SelectItem(null);

            Local.CarModel.Model.SetMute(false);

            var t = body.DOAnchorPosX(1700, 0.5f).SetEase(Ease.Linear).Play();

            Local.Sun.SetIntensity(1f, 0.5f);

            yield return t.WaitForCompletion();

            Local.UI.SetActive(true);

            lampRotateSeq?.Kill();

            canvas.gameObject.SetActive(false);

            exitCoroutine = null;
        }

        public override void Dispose()
        {
            lampRotateSeq?.Kill();

            Local.Shop.OnEnter -= EnterHandle;
            Local.Shop.OnExit -= ExitHandle;

            foreach (var child in uiElements)
            {
                child.Dispose();
            }
        }
    }
}
