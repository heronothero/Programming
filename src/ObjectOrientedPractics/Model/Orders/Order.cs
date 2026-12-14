using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Представляет заказ пользователя, содержащий список товаров, адрес доставки, статус и время создания заказа
    /// </summary>
    public class Order : ICloneable, IEquatable<Order>
    {
        private int _id;
        private DateTime _createdAt;
        private List<Item> _items;
        private Address _deliveryAddress;
        private OrderStatus _orderStatus;

        /// <summary>
        /// Уникальный идентификатор заказа
        /// </summary>
        public int Id { get => _id; private set => _id = value; }

        /// <summary>
        /// Дата и время создания заказа
        /// </summary>
        public DateTime CreatedAt { get => _createdAt; private set => _createdAt = value; }

        /// <summary>
        /// Список товаров в заказе
        /// </summary>
        public List<Item> Items
        {
            get => _items;
            set => _items = value ?? new List<Item>();
        }

        /// <summary>
        /// Адрес доставки
        /// </summary>
        public Address DeliveryAddress
        {
            get => _deliveryAddress;
            set => _deliveryAddress = value ?? new Address();
        }

        /// <summary>
        /// Статус заказа
        /// </summary>
        public OrderStatus OrderStatus
        {
            get => _orderStatus;
            set => _orderStatus = value;
        }

        /// <summary>
        /// Сумма заказа (общая стоимость)
        /// </summary>
        public decimal Amount
        {
            get
            {
                if (_items == null || _items.Count == 0)
                    return 0;

                decimal sum = 0;

                foreach (var item in _items)
                {
                    sum += item.Cost;
                }

                return sum;
            }
        }

        /// <summary>
        /// Сумма применённой скидки
        /// </summary>
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Итоговая сумма заказа с учётом скидки
        /// </summary>
        public decimal Total
        {
            get
            {
                // Итоговая стоимость не может быть отрицательной.
                decimal discount = Math.Max(0m, DiscountAmount);
                return Math.Max(0m, Amount - discount);
            }
        }

        /// <summary>
        /// Создает новый заказ с указанными товарами и адресом доставки
        /// При создании устанавливается уникальный идентификатор и текущая дата/время
        /// Изначально статус заказа New
        /// </summary>
        /// <param name="items">Товары</param>
        /// <param name="deliveryAddress">Адрес доставки</param>
        public Order(List<Item> items, Address deliveryAddress)
        {
            _id = IdGenerator.GetNextIdOrder();
            _createdAt = DateTime.Now;
            _orderStatus = OrderStatus.New;
            _deliveryAddress = deliveryAddress ?? new Address();
            _items = items ?? new List<Item>();
        }

        /// <summary>
        /// Создаёт новый пустой заказ со статусом New
        /// </summary>
        public Order()
        {
            _id = IdGenerator.GetNextIdOrder();
            _createdAt = DateTime.Now;
            _orderStatus = OrderStatus.New;
            _deliveryAddress = new Address();
            _items = new List<Item>();
        }

        /// <summary>
        /// Защищённый конструктор для клонирования
        /// </summary>
        protected Order(int id, DateTime createdAt, OrderStatus status, Address deliveryAddress, List<Item> items)
        {
            _id = id;
            _createdAt = createdAt;
            _orderStatus = status;
            _deliveryAddress = (Address)deliveryAddress?.Clone() ?? new Address();
            _items = items ?? new List<Item>();
        }

        /// <summary>
        /// Создаёт глубокую копию заказа
        /// </summary>
        /// <returns>Копия объекта заказа</returns>
        public object Clone()
        {
            return new Order(
                Id,
                CreatedAt,
                OrderStatus,
                DeliveryAddress,
                Items.Select(i => (Item)i.Clone()).ToList()
            )
            {
                DiscountAmount = DiscountAmount
            };
        }

        /// <summary>
        /// Определяет равенство заказов по всем значимым полям
        /// </summary>
        public bool Equals(Order other)
        {
            if (other == null) return false;

            return Id == other.Id
                && CreatedAt == other.CreatedAt
                && OrderStatus == other.OrderStatus
                && DeliveryAddress.Equals(other.DeliveryAddress)
                && Items.SequenceEqual(other.Items);
        }

        /// <summary>
        /// Определяет равенство объектов
        /// </summary>
        public override bool Equals(object obj)
        {
            return Equals(obj as Order);
        }

        public override string ToString()
        {
            return $"Заказ №{Id + 1}";
        }
    }
}
