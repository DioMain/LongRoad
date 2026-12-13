using LongRoad.Core;
using System;
using UnityEngine.UIElements;

namespace LongRoad.UI.Elements.Models
{
    public class PartyPersonItemUI : IDisposable
    {
        private PersonEntity person;
        public PersonEntity Person
        {
            get => person;
            set
            {
                if (person != null)
                    person.OnStatsChanged -= Person_OnStatsChanged;

                if (value != null)
                {
                    root.style.display = DisplayStyle.Flex;
                    value.OnStatsChanged += Person_OnStatsChanged;
                }
                else
                {
                    root.style.display = DisplayStyle.None;
                }

                person = value;
            }
        }

        public string PersonTag => Person?.Prototype.Tag;

        private Image image;
        private VisualElement healBar;
        private VisualElement hungerBar;
        private VisualElement moodBar;
        private Label nameLabel;
        private VisualElement root;

        public PartyPersonItemUI(VisualElement root)
        {
            this.root = root;

            image = root.Q<Image>("person-image");

            healBar = root.Q("heal-bar").Q("bar-line");
            hungerBar = root.Q("hunger-bar").Q("bar-line");
            moodBar = root.Q("mood-bar").Q("bar-line");

            nameLabel = root.Q<Label>("person-name-label");

            root.style.display = DisplayStyle.None;

            Refresh();
        }

        private void Person_OnStatsChanged(PersonEntity person)
        {
            Refresh();
        }

        public void Refresh()
        {
            if (Person == null)
                return;

            image.sprite = Person.Prototype.Sprite;
            nameLabel.text = Person.Prototype.GetName(GameManager.L);

            var healRadio = Person.Heal / (float)Person.Prototype.DefaultHeal;
            healBar.style.width = Length.Percent(healRadio * 100f);

            var hungerRadio = Person.Hunger / (float)Person.Prototype.DefaultHunger;
            hungerBar.style.width = Length.Percent(hungerRadio * 100f);

            var moodRadio = Person.Mood / (float)Person.Prototype.DefaultMood;
            moodBar.style.width = Length.Percent(moodRadio * 100f);
        }

        public void Dispose()
        { 
            if (person != null)
                Person.OnStatsChanged -= Person_OnStatsChanged;
        }
    }
}
