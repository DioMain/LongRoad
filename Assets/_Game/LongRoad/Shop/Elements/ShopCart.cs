using LongRoad.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace LongRoad.Shop.Elements
{
    public class ShopCart : LongRoadBehaviour
    {
        private readonly List<ShopCartItem> _items = new();

        [SerializeField]
        private GameObject cartItemPrefab;
        [Space]
        [SerializeField]
        private GameObject cartContent;
        [SerializeField]
        private GameObject descriptionContent;
        [Space]
        [SerializeField]
        private TextMeshProUGUI itemNameLabel;
        [SerializeField]
        private TextMeshProUGUI itemDescriptionLabel;

        public override void Init()
        {
            Local.ShopUi.OnItemSelected += ShopUi_OnItemSelected;

            Local.Shop.OnItemAddedToCart += Shop_OnItemAddedToCart;
            Local.Shop.OnItemRemovedFromCart += Shop_OnItemRemovedFromCart;

            Local.Shop.OnBuyed += Shop_OnBuyed;

            cartContent.SetActive(true);
            descriptionContent.SetActive(false);
        }

        private void Shop_OnBuyed()
        {
            foreach (var item in _items)
            {
                item.Dispose();
                Destroy(item.gameObject);
            }
            _items.Clear();
        }

        private void Shop_OnItemAddedToCart(ShopService.CartItem cartItem, int _)
        {
            var existItem = _items.FirstOrDefault(i => i.ItemTag == cartItem.Item.Tag);

            if (existItem != null)
            {
                existItem.Refresh();
            }
            else
            {
                var obj = Instantiate(cartItemPrefab, cartContent.transform);

                var newItem = obj.GetComponent<ShopCartItem>();

                newItem.Init(cartItem);

                _items.Add(newItem);
            }
        }

        private void Shop_OnItemRemovedFromCart(ShopService.CartItem cartItem, int _)
        {
            var existItem = _items.FirstOrDefault(i => i.ItemTag == cartItem.Item.Tag);

            if (existItem != null)
            {
                if (cartItem.Count > 0)
                {
                    existItem.Refresh();
                }
                else
                {
                    existItem.Dispose();
                    Destroy(existItem.gameObject);
                    _items.Remove(existItem);
                }
            }
        }

        private void ShopUi_OnItemSelected(ShopService.ShopItem item)
        {
            if (item == null)
            {
                cartContent.SetActive(true);
                descriptionContent.SetActive(false);
            } 
            else
            {
                cartContent.SetActive(false);

                itemNameLabel.text = item.Item.GetName(Game.Localization);
                itemDescriptionLabel.text = item.Item.GetDescription(Game.Localization);

                descriptionContent.SetActive(true);
            }
        }

        public override void Dispose()
        {
            Local.ShopUi.OnItemSelected -= ShopUi_OnItemSelected;

            Local.Shop.OnItemAddedToCart -= Shop_OnItemAddedToCart;
            Local.Shop.OnItemRemovedFromCart -= Shop_OnItemRemovedFromCart;

            foreach (var item in _items)
            {
                item.Dispose();
                Destroy(item.gameObject);
            }
            _items.Clear();
        }
    }
}
