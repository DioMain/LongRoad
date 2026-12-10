using DG.Tweening;
using LongRoad.Core.Scriptables;
using LongRoad.UI.Abstractions;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LongRoad.Shop
{
    public class ShopManager : LongRoadBehaviour
    {
        private Location Location => Local.Data.CurrentLocation;

        [SerializeField]
        private Canvas canvas;
        [SerializeField]
        private RectTransform body;
        [SerializeField]
        private Light2D lamp;

        private Coroutine enterCoroutine;
        private Coroutine exitCoroutine;

        public override void Init()
        {
            Local.Travel.OnArrived += ArriveHandle;
            Local.Travel.OnDeparted += DepartHandle;

            body.anchoredPosition = new Vector2(1700, 0);
            canvas.gameObject.SetActive(false);
        }

        private void ArriveHandle(Location location)
        {
            
        }
        private void DepartHandle(Location location)
        {
            
        }

        public void Enter()
        {
            if (enterCoroutine != null)
            {
                Debug.LogWarning("You tried enter to shop while entering");
                return;
            }

            enterCoroutine = StartCoroutine(EnterCoroutine());
        }
        public void Exit()
        {
            if (exitCoroutine != null)
            {
                Debug.LogWarning("You tried exit from shop while exiting");
                return;
            }

            exitCoroutine = StartCoroutine(ExitCoroutine());
        }

        public IEnumerator EnterCoroutine()
        {
            canvas.gameObject.SetActive(true);

            var seq = DOTween.Sequence().SetEase(Ease.Linear);

            seq.Append(body.DOAnchorPosX(0, 2f).From(new Vector2(1700, 0)));

            seq.AppendCallback(() => { });

            seq.Append(body.DOAnchorPosX(100, 2f));

            seq.Append(body.DOAnchorPosX(100, 2f));

            yield return seq.WaitForCompletion();
        }
        public IEnumerator ExitCoroutine()
        {
            yield return null;
        }

        public override void Dispose()
        {
            Local.Travel.OnArrived -= ArriveHandle;
            Local.Travel.OnDeparted -= DepartHandle;
        }
    }
}
