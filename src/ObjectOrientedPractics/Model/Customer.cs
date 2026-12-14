using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Класс покупателя
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// уникальный идентификатор пользователя
        /// </summary>
        private int _id;

        /// <summary>
        /// ФИО покупателя
        /// </summary>
        private string _fullName;

        /// <summary>
        /// Адрес покупателя
        /// </summary>
        private Address _address = new Address();

        /// <summary>
        /// Корзина покупатеоя
        /// </summary>
        private Cart _cart;

        /// <summary>
        /// Список заказов покупателя
        /// </summary>
        private List<Order> _orders;

        /// <summary>
        /// Является ли покупатель прриоритетным
        /// </summary>
        public bool IsPriority { get; set; } = false;

        /// <summary>
        /// Свойство идентификатора
        /// </summary>
        public int Id { get => _id; private set => _id = value; }

        /// <summary>
        /// Свойство ФИО, при котором оно не может быть пустым и превышать 200 символов
        /// </summary>
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ФИО не может быть пустым.");

                string normalizedValue = value.Trim();

                if (normalizedValue.Length > 200)
                    throw new ArgumentException("ФИО не должно превышать 200 символов.");

                if (normalizedValue.Any(char.IsDigit))
                    throw new ArgumentException("ФИО не должно содержать цифры.");

                _fullName = normalizedValue;
            }
        }

        /// <summary>
        /// Свойство адреса
        /// </summary>
        public Address Address
        {
            get => _address;
            set => _address = value;
        }

        /// <summary>
        /// Свойство корзины
        /// </summary>
        public Cart Cart
        {
            get => _cart;
            set => _cart = value ?? new Cart();
        }

        /// <summary>
        /// Свойство заказов
        /// </summary>
        public List<Order> Orders
        {
            get => _orders;
            set => _orders = value ?? new List<Order>();
        }

        public List<IDiscount> Discounts { get; set; }

        /// <summary>
        /// Переписывает в строчные данные
        /// </summary>
        /// <returns>Возвращает результат данных в строковом типе</returns>
        public override string ToString()
        {
            return FullName;
        }

        /// <summary>
        /// Конструктор класса клиента
        /// </summary>
        /// <param name="id">Уникальный идентификатор клиента</param>
        /// <param name="fullName">ФИО клиента</param>
        /// <param name="address">Адрес клиента</param>
        /// <param name="cart">Корзина клиента</param>
        /// <param name="orders">Заказы клиента</param>
        public Customer()
        {
            _id = IdGenerator.GetNextIdCustomer();
            _fullName = "Andrew Stone";
            _address = new Address();
            _cart = new Cart();
            _orders = new List<Order>();
            Discounts = new List<IDiscount>();
            Discounts.Add(new PointsDiscount());
        }
    }
}
