using LongRoad.Managers;
using LongRoad.Services;
using TMPro;
using UnityEngine;

namespace LongRoad.Shop.Elements
{
    public class ShopItemBuyCounter : LongRoadBehaviour
    {
        [SerializeField]
        private GameObject container;
        [SerializeField]
        private TextMeshProUGUI countLabel;
        [SerializeField]
        private AudioClip addItemToCartClip;

        private int count = 0;

        public override void Init()
        {
            Local.ShopUi.OnItemSelected += ShopUi_OnItemSelected;
        }

        private void ShopUi_OnItemSelected(ShopService.ShopItem obj)
        {
            if (obj == null)
            {
                container.SetActive(false);
            }
            else
            {
                count = 1;
                Refresh();

                container.SetActive(true);
            }
        }

        public void Refresh()
        {
            countLabel.text = count.ToString();
        }

        public void PlusButton()
        {
            Game.Audio.PlaySfx(AudioManager.CommonSfxClip.Click);

            count = Mathf.Clamp(count + 1, 1, Local.ShopUi.SelectedItem.Stock);

            Refresh();
        }

        public void MinusButton()
        {
            Game.Audio.PlaySfx(AudioManager.CommonSfxClip.Click);

            count = Mathf.Clamp(count - 1, 1, Local.ShopUi.SelectedItem.Stock);

            Refresh();
        }

        public void AddButton()
        {
            Game.Audio.PlaySfx(addItemToCartClip);

            Local.Shop.TryAddToCart(Local.ShopUi.SelectedItem.Item, count);
            Local.ShopUi.SelectItem(null);
        }

        public override void Dispose()
        {
            Local.ShopUi.OnItemSelected -= ShopUi_OnItemSelected;
        }
    }
}
