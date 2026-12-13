using LongRoad.Core;
using LongRoad.Core.Scriptables;
using LongRoad.Domain.Interfaces;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LongRoad.Services
{
    public class ShopService : IService
    {
        public class ShopItem
        {
            public Item Item;
            public float Price;
            public int Stock;

            public bool HasDiscount;
            public float DiscountFactor;
        }

        public class CartItem
        {
            public Item Item;

            public float PriceByOne;
            public float TotalPrice => PriceByOne * Count;

            public int Count;
        }

        public enum BuyProblem
        {
            Price, Weight, CartEmpty
        }

        private readonly GameData _data;
        private readonly TravelService _travel;
        private readonly InventoryService _inventory;
        private readonly MoneyService _money;

        public bool InShop { get; private set; } = false;

        public float CartPrice => ShoppingCart.Sum(i => i.TotalPrice);
        public float CartWeight => ShoppingCart.Sum(i => i.Item.Weight * i.Count);

        public ShopItem[] Assortment { get; private set; } = new ShopItem[0];
        public List<CartItem> ShoppingCart { get; private set; } = new List<CartItem>();

        public event Action OnEnter;
        public event Action OnExit;
        public event Action OnAssortmentRefreshed;
        public event Action<CartItem, int> OnItemAddedToCart;
        public event Action<CartItem, int> OnItemRemovedFromCart;
        public event Action OnBuyed;
        public event Action<IEnumerable<BuyProblem>> OnBuyFailed;

        public ShopService(GameData data, TravelService travel, InventoryService inventory, MoneyService money)
        {
            _data = data;
            _travel = travel;
            _inventory = inventory;
            _money = money;

            _travel.OnArrived += travel_OnArrived;
        }

        private void travel_OnArrived(Location loc)
        {
            Assortment = loc.ShopItems.Select(item =>
            {
                float rnd = UnityEngine.Random.Range(0f, 1f);

                return new ShopItem
                {
                    Item = item.Item,
                    Price = item.Price,

                    Stock = UnityEngine.Random.Range(item.MinStock, item.MaxStock + 1),
                    HasDiscount = rnd <= item.DiscountProbability,
                    DiscountFactor = 1f - item.DiscountSize
                };
            }).ToArray();

            ShoppingCart.Clear();

            OnAssortmentRefreshed?.Invoke();
        }

        public bool TryAddToCart(Item item, int count)
        {
            var shopItem = Assortment.FirstOrDefault(i => i.Item.Tag == item.Tag);

            if (shopItem == null)
            {
                Debug.LogWarning("You attempted add [shopItem] which not have in the shop");
                return false;
            }

            if (shopItem.Stock < count)
            {
                Debug.LogWarning("You attempted add [shopItem], but in the shop does not have that many in stock");
                return false;
            }

            CartItem cartItem;
            if (ShoppingCart.Any(i => i.Item.Tag == item.Tag))
            {
                cartItem = ShoppingCart.First(i => i.Item.Tag == item.Tag);
                cartItem.Count += count;
            }
            else
            {
                cartItem = new CartItem()
                {
                    Item = item,
                    Count = count,
                    PriceByOne = shopItem.HasDiscount ? Mathf.Round(shopItem.Price * shopItem.DiscountFactor) : shopItem.Price,
                };

                ShoppingCart.Add(cartItem);
            }

            shopItem.Stock -= count;
            OnItemAddedToCart?.Invoke(cartItem, count);

            return true;
        }
        public bool TryRemoveFromCart(Item item, int count)
        {
            var cartItem = ShoppingCart.FirstOrDefault(i => i.Item.Tag == item.Tag);
            var shopItem = Assortment.FirstOrDefault(i => i.Item.Tag == item.Tag);

            if (cartItem == null)
            {
                Debug.LogWarning("You attempted remove [cartItem] which not have in the shopping cart");
                return false;
            }

            cartItem.Count -= count;
            if (cartItem.Count <= 0)
            {
                ShoppingCart.Remove(cartItem);
            }

            shopItem.Stock += count;
            OnItemRemovedFromCart?.Invoke(cartItem, count);

            return true;
        }

        public IEnumerable<BuyProblem> CheckBuy()
        {
            var rawProblems = new List<BuyProblem>();

            if (ShoppingCart.Count == 0)
            {
                rawProblems.Add(BuyProblem.CartEmpty);
            }

            if (_money.Balance < CartPrice)
            {
                rawProblems.Add(BuyProblem.Price);
            }

            if (_inventory.CurrentWeight + CartWeight > _data.Car.MaxWeight)
            {
                rawProblems.Add(BuyProblem.Weight);
            }

            return rawProblems;
        }
        public bool TryBuy(out IEnumerable<BuyProblem> problems)
        {
            problems = CheckBuy();
            if (problems.Count() > 0)
            {
                Debug.Log($"Some problems while buy: {string.Join(", ", problems.Select(i => i.ToString()))}");
                OnBuyFailed?.Invoke(problems);
                return false;
            }

            foreach (var cartItem in ShoppingCart)
            {
                bool result = _inventory.TryAdd(cartItem.Item, cartItem.Count);

                if (!result)
                {
                    Debug.LogError("Failed buy items by inventory problem");
                    return false;
                }
            }

            _money.TrySpend(CartPrice);

            ShoppingCart.Clear();
            OnBuyed?.Invoke();

            return true;
        }

        public void Enter()
        {
            InShop = true;
            OnEnter?.Invoke();
        }
        public void Exit()
        {
            InShop = false;
            OnExit?.Invoke();
        }
    }
}
