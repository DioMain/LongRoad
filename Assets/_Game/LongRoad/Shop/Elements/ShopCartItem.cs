using LongRoad.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LongRoad.Shop.Elements
{
    public class ShopCartItem : LongRoadBehaviour
    {
        [SerializeField]
        private Image iconImage;
        [SerializeField]
        private TextMeshProUGUI nameText;
        [SerializeField]
        private TextMeshProUGUI counterText;

        public string ItemTag => item.Item.Tag;

        private ShopService.CartItem item;

        public void Init(ShopService.CartItem item)
        {
            this.item = item;

            Init();

            Refresh();
        }

        public void Refresh()
        {
            iconImage.sprite = item.Item.Icon;
            nameText.text = item.Item.GetName(Game.Localization);
            counterText.text = $"{item.Count}x";
        }

        public void OnDeleteButton()
        {
            Local.Shop.TryRemoveFromCart(item.Item, 1);
        }
    }
}
