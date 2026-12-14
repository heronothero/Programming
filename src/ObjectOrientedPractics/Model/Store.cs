using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит все данные
    /// </summary>
    public class Store
    {
        /// <summary>
        /// Список товаров
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Список покупателей
        /// </summary>
        private List<Customer> _customers;

        private List<Customer> _archivedCustomers;

        /// <summary>
        /// Свойство товаров
        /// </summary>
        public List<Item> Items
        {
            get => _items;
            set => _items = value ?? new List<Item>();
        }

        public List<Customer> ArchivedCustomers
        {
            get => _archivedCustomers;
            set => _archivedCustomers = value ?? new List<Customer>();
        }

        /// <summary>
        /// Свойство покупателей
        /// </summary>
        public List<Customer> Customers
        {
            get => _customers;
            set => _customers = value ?? new List<Customer>();
        }

        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Store()
        {
            _items = new List<Item>();
            _customers = new List<Customer>();
        }
    }
}
