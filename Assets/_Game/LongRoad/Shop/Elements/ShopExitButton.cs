using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LongRoad.Shop.Elements
{
    public class ShopExitButton : LongRoadBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private Button button;

        [SerializeField]
        private GameObject onHoverContainer;

        public void OnClick()
        {
            Game.Audio.PlaySfx(Managers.AudioManager.CommonSfxClip.Click);

            Local.Shop.Exit();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            onHoverContainer.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            onHoverContainer.SetActive(false);
        }
    }
}
