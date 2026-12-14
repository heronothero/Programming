using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет адрес доставки (почтовый индекс, страна, город и детали адреса)
    /// </summary>
    public class Address : ICloneable, IEquatable<Address>
    {
        /// <summary>
        /// Почтовый индекс
        /// </summary>
        private int _index;

        /// <summary>
        /// Страна
        /// </summary>
        private string _country;

        /// <summary>
        /// Город
        /// </summary>
        private string _city;

        /// <summary>
        /// Улица
        /// </summary>
        private string _street;

        /// <summary>
        /// Здание
        /// </summary>
        private string _building;

        /// <summary>
        /// Квартира
        /// </summary>
        private string _apartment;

        /// <summary>
        /// Событие изменения любого поля адреса.
        /// </summary>
        public event EventHandler AddressChanged;

        /// <summary>
        /// Почтовый индекс
        /// </summary>
        public int Index
        {
            get => _index;
            set
            {
                if (value < 100000 || value > 999999)
                    throw new ArgumentException("Индекс должен быть шестизначным");
                if (_index == value) return;
                _index = value;
                OnAddressChanged();
            }
        }

        /// <summary>
        /// Страна
        /// </summary>
        public string Country
        {
            get => _country;
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(Country));
                if (_country == value) return;
                _country = value;
                OnAddressChanged();
            }
        }

        /// <summary>
        /// Город
        /// </summary>
        public string City
        {
            get => _city;
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(City));
                if (_city == value) return;
                _city = value;
                OnAddressChanged();
            }
        }

        /// <summary>
        /// Улица
        /// </summary>
        public string Street
        {
            get => _street;
            set
            {
                ValueValidator.AssertStringOnLength(value, 100, nameof(Street));
                if (_street == value) return;
                _street = value;
                OnAddressChanged();
            }
        }

        /// <summary>
        /// Здание
        /// </summary>
        public string Building
        {
            get => _building;
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Building));
                if (_building == value) return;
                _building = value;
                OnAddressChanged();
            }
        }

        /// <summary>
        /// Квартира
        /// </summary>
        public string Apartment
        {
            get => _apartment;
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Apartment));
                if (_apartment == value) return;
                _apartment = value;
                OnAddressChanged();
            }
        }

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public Address()
        {
            _index = 100000;
            _country = "";
            _city = "";
            _street = "";
            _building = "";
            _apartment = "";
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="index">Почтовый индекс</param>
        /// <param name="country">Страна</param>
        /// <param name="city">Город</param>
        /// <param name="street">Улица</param>
        /// <param name="building">Здание</param>
        /// <param name="apartment">Квартира</param>
        public Address(int index, string country, string city, string street, string building, string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }

        /// <summary>
        /// Уведомляет подписчиков об изменении адреса.
        /// </summary>
        private void OnAddressChanged()
        {
            AddressChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Возвращает строковое представление адреса
        /// </summary>
        /// <returns>Измененный тип данных адреса</returns>
        public override string ToString()
        {
            return $"{Index}, {Country}, {City}, {Street}, {Building}, {Apartment}";
        }

        /// <summary>
        /// Создает копию адреса
        /// </summary>
        public object Clone()
        {
            return new Address(Index, Country, City, Street, Building, Apartment);
        }

        /// <summary>
        /// Определяет равенство адресов по всем полям
        /// </summary>
        public bool Equals(Address other)
        {
            if (other == null) return false;

            return Index == other.Index
                && Country == other.Country
                && City == other.City
                && Street == other.Street
                && Building == other.Building
                && Apartment == other.Apartment;
        }

        /// <summary>
        /// Определяет равенство объектов
        /// </summary>
        public override bool Equals(object obj)
        {
            return Equals(obj as Address);
        }


    }
}
