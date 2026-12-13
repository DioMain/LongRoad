using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LongRoad.Shop.Elements
{
    public class ShopBuyButton : LongRoadBehaviour, IPointerClickHandler
    {
        [SerializeField]
        private Button btn;
        [SerializeField]
        private AudioClip clip;

        public override void Init()
        {
            Local.Shop.OnItemAddedToCart += ShopCartChangedHandle;
            Local.Shop.OnItemRemovedFromCart += ShopCartChangedHandle;

            Refresh();
        }

        public void Refresh()
        {
            btn.interactable = Local.Shop.CheckBuy().Count() == 0;
        }

        private void ShopCartChangedHandle(Services.ShopService.CartItem arg1, int arg2)
        {
            Refresh();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!btn.interactable)
                return;

            if (!Local.Shop.TryBuy(out var _))
            {
                Debug.Log("Buy failed");
            }

            Game.Audio.PlaySfx(clip);

            Refresh();
        }

        public override void Dispose()
        {
            Local.Shop.OnItemAddedToCart -= ShopCartChangedHandle;
            Local.Shop.OnItemRemovedFromCart -= ShopCartChangedHandle;
        }
    }
}
