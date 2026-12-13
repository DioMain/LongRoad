using LongRoad.Core;
using LongRoad.UI.Elements.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace LongRoad.UI.Elements
{
    public class PartyUI : LongRoadUIElement
    {
        private readonly List<PartyPersonItemUI> _partyPersonItems = new();

        public override void Init()
        {
            UI.Hud.Q("party-content").Query("person-card").ForEach((card) =>
            {
                _partyPersonItems.Add(new PartyPersonItemUI(card));
            });

            Local.Persons.OnPersonAdded += PartyUpdatedHandler;
            Local.Persons.OnPersonRemoved += PartyUpdatedHandler;
            Local.Persons.OnModifiersApplied += People_OnModifiersApplied;

            Refresh();
        }

        public void Refresh()
        {
            for (int i = 0; i < 4; i++)
            {
                var person = i < Local.Persons.Count() ? Local.Persons.People[i] : null;

                _partyPersonItems[i].Person = person;
            }

            RefreshItems();
        }

        public void RefreshItems()
        {
            foreach (var item in _partyPersonItems.Where(i => i.Person != null))
            {
                item.Refresh();
            }
        }

        private void PartyUpdatedHandler(PersonEntity _)
        {
            Refresh();
        }

        private void People_OnModifiersApplied()
        {
            RefreshItems();
        }

        public override void Dispose()
        {
            Local.Persons.OnPersonAdded -= PartyUpdatedHandler;
            Local.Persons.OnPersonRemoved -= PartyUpdatedHandler;
            Local.Persons.OnModifiersApplied -= People_OnModifiersApplied;

            foreach (var item in _partyPersonItems)
            {
                item.Dispose();
            }
            _partyPersonItems.Clear();
        }
    }
}
