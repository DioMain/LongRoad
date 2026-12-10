using LongRoad.Core;
using LongRoad.Core.Scriptables;
using LongRoad.Domain.Interfaces;
using System;

namespace LongRoad.Services
{
    public class LocationService : IService
    {
        private readonly GameData _data;
        private readonly PersonService _people;
        private readonly TravelService _travel;
        private readonly MoneyService _money;

        public event Action OnChanged;

        public LocationService(
            GameData data,
            PersonService people,
            TravelService travel,
            MoneyService money)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _people = people ?? throw new ArgumentNullException(nameof(people));
            _travel = travel ?? throw new ArgumentNullException(nameof(travel));
            _money = money ?? throw new ArgumentNullException(nameof(money));

            _travel.OnArrived += HandleArrived;
            _travel.OnDeparted += HandleDeparted;
        }

        public bool TryBuyGas(int units)
        {
            if (!CanInteract() || units <= 0)
                return false;

            var location = _data.CurrentLocation;
            if (!location.HasGasStation)
                return false;

            var cost = location.PriceForGas * units;
            if (_data.Car == null || !_money.TrySpend(cost))
                return false;

            _data.Car.SetFuel(_data.Car.Fuel + units);
            OnChanged?.Invoke();
            return true;
        }

        public bool TryBuyEntertainment()
        {
            if (!CanInteract())
                return false;

            var location = _data.CurrentLocation;
            if (!location.HasEntertainment)
                return false;

            if (!_money.TrySpend(location.PriceForEntertainment))
                return false;

            for (var i = 0; i < _people.People.Count; i++)
            {
                var person = _people.People[i];
                person.SetMood(person.Mood + location.EntertainmentMoodBonus);
            }

            OnChanged?.Invoke();
            return true;
        }

        public bool TryUseHospital(PersonEntity person)
        {
            if (!CanInteract() || person == null)
                return false;

            var location = _data.CurrentLocation;
            if (!location.HasHospital)
                return false;

            if (!_money.TrySpend(location.PriceForHospital))
                return false;

            person.SetHeal(person.Prototype.DefaultHeal);
            OnChanged?.Invoke();
            return true;
        }

        private bool CanInteract()
        {
            return _data.CurrentLocation != null;
        }

        private void HandleArrived(Location location)
        {
            OnChanged?.Invoke();
        }

        private void HandleDeparted(Location _)
        {
            OnChanged?.Invoke();
        }
    }
}
