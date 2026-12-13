using LongRoad.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LongRoad.Shop.Elements
{
    public class ShopShelfItem : LongRoadBehaviour
    {
        [SerializeField]
        private Sprite normalPriceLabelSprite;
        [SerializeField]
        private Sprite discountPriceLabelSprite;

        [SerializeField]
        private Image itemImage;
        [SerializeField]
        private Image priceLabelImage;
        [SerializeField]
        private TextMeshProUGUI priceLabelText;
        [SerializeField]
        private TextMeshProUGUI stockText;
        [SerializeField]
        private TextMeshProUGUI soldoutText;

        [SerializeField]
        private Image buttonImage;

        private ShopService.ShopItem shopItem;

        public void Init(ShopService.ShopItem shopItem)
        {
            this.shopItem = shopItem;

            Init();

            Local.Shop.OnItemAddedToCart += OnRefreshCartItemHandle;
            Local.Shop.OnItemRemovedFromCart += OnRefreshCartItemHandle;

            Local.ShopUi.OnItemSelected += ShopUi_OnItemSelected;

            Refresh();
        }

        public void Refresh()
        {
            itemImage.sprite = shopItem.Item.Icon;

            priceLabelImage.sprite = shopItem.HasDiscount ? discountPriceLabelSprite : normalPriceLabelSprite;

            priceLabelText.text = (shopItem.HasDiscount ? Mathf.Round(shopItem.Price * shopItem.DiscountFactor) : shopItem.Price).ToString();

            stockText.text = $"{shopItem.Stock}x";

            stockText.enabled = shopItem.Stock > 0;
            soldoutText.enabled = shopItem.Stock <= 0;
        }

        public void OnClick()
        {
            if (shopItem.Stock <= 0)
                return;

            if (Local.ShopUi.SelectedItem?.Item.Tag == shopItem.Item.Tag)
            {
                Local.ShopUi.SelectItem(null);
            }
            else
            {
                Local.ShopUi.SelectItem(shopItem);
            }
        }

        private void OnRefreshCartItemHandle(ShopService.CartItem cartItem, int _)
        {
            if (cartItem.Item.Tag == shopItem.Item.Tag)
            {
                Refresh();
            }
        }

        private void ShopUi_OnItemSelected(ShopService.ShopItem selectedItem)
        {
            buttonImage.color = Local.ShopUi.SelectedItem?.Item.Tag == shopItem.Item.Tag ? new Color(0, 0, 0, 0.2f) : new Color(0, 0, 0, 0);
        }

        public override void Dispose()
        {
            Local.Shop.OnItemAddedToCart -= OnRefreshCartItemHandle;
            Local.Shop.OnItemRemovedFromCart -= OnRefreshCartItemHandle;

            Local.ShopUi.OnItemSelected -= ShopUi_OnItemSelected;
        }
    }
}
