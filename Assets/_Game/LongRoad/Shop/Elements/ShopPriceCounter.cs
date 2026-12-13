using LongRoad.Core.Inventory;
using LongRoad.Services;
using System.Linq;
using TMPro;
using UnityEngine;

namespace LongRoad.Shop.Elements
{
    public class ShopPriceCounter : LongRoadBehaviour
    {
        [SerializeField]
        private Color okColor = Color.green;
        [SerializeField]
        private Color problemColor = Color.red;

        [SerializeField]
        private TextMeshProUGUI totalPriceText;
        [SerializeField]
        private TextMeshProUGUI moneyText;
        [SerializeField]
        private TextMeshProUGUI weightText;

        public override void Init()
        {
            Local.Shop.OnAssortmentRefreshed += Shop_OnAssortmentRefreshed;
            Local.Shop.OnItemAddedToCart += Shop_OnItemAddedToCart;
            Local.Shop.OnItemRemovedFromCart += Shop_OnItemRemovedFromCart;
            Local.Shop.OnBuyed += Shop_OnBuyed;

            Refresh();
        }

        private void Refresh()
        {
            var problems = Local.Shop.CheckBuy();

            totalPriceText.text = Local.Shop.CartPrice.ToString().PadLeft(5, '0');

            moneyText.text = Game.Localization.GetMainString("shop_price_counter_money", new object[] { Local.Money.Balance });
            moneyText.color = problems.Any(i => i == ShopService.BuyProblem.Price) ? problemColor : okColor;

            weightText.text = Game.Localization.GetMainString("shop_price_counter_car_weight", 
                new object[] { Local.Inventory.CurrentWeight + Local.Shop.CartWeight, Local.Data.Car.MaxWeight });
            weightText.color = problems.Any(i => i == ShopService.BuyProblem.Weight) ? problemColor : okColor;
        }

        private void Shop_OnBuyed()
        {
            Refresh();
        }

        private void Shop_OnItemRemovedFromCart(ShopService.CartItem arg1, int arg2)
        {
            Refresh();
        }

        private void Shop_OnItemAddedToCart(ShopService.CartItem arg1, int arg2)
        {
            Refresh();
        }

        private void Shop_OnAssortmentRefreshed()
        {
            Refresh();
        }

        public override void Dispose()
        {
            Local.Shop.OnAssortmentRefreshed -= Shop_OnAssortmentRefreshed;
            Local.Shop.OnItemAddedToCart -= Shop_OnItemAddedToCart;
            Local.Shop.OnItemRemovedFromCart -= Shop_OnItemRemovedFromCart;
            Local.Shop.OnBuyed -= Shop_OnBuyed;
        }
    }
}
