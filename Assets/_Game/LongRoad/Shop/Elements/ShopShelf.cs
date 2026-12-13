using System.Collections.Generic;
using UnityEngine;

namespace LongRoad.Shop.Elements
{
    public class ShopShelf : LongRoadBehaviour
    {
        private readonly List<ShopShelfItem> shelfItems = new();

        [SerializeField]
        private GameObject shelfItemPrefab;

        public override void Init()
        {
            Local.Shop.OnAssortmentRefreshed += Shop_OnAssortmentRefreshed;
        }

        private void Refresh()
        {
            DisposeItems();

            foreach (var shopItem in Local.Shop.Assortment)
            {
                var obj = Instantiate(shelfItemPrefab, transform);

                var shelfItem = obj.GetComponent<ShopShelfItem>();

                shelfItem.Init(shopItem);

                shelfItems.Add(shelfItem);
            }
        }

        private void Shop_OnAssortmentRefreshed()
        {
            Refresh();
        }

        private void DisposeItems()
        {
            foreach (var shelfItem in shelfItems)
            {
                shelfItem.Dispose();
                Destroy(shelfItem.gameObject);
            }
            shelfItems.Clear();
        }

        public override void Dispose()
        {
            Local.Shop.OnAssortmentRefreshed -= Shop_OnAssortmentRefreshed;

            DisposeItems();
        }
    }
}
