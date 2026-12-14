using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// Главная форма приложения
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Основной магазин с товарами и покупателями
        /// </summary>
        private Store _store;
        private readonly string _dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "store.json");
        private bool _isLoading;
        private List<Customer> _knownActiveCustomers = new List<Customer>();

        /// <summary>
        /// Инициализация компонентов и связывание вкладок с данными
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            _isLoading = true;
            try
            {
                _store = ProjectSerializer.Load(_dataPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить сохранённые данные: " + ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _store = new Store();
            }

            if (_store.ArchivedCustomers == null) _store.ArchivedCustomers = new List<Customer>();
            _knownActiveCustomers = new List<Customer>(_store.Customers);

            itemsTab.Items = _store.Items;
            customersTab.Customers = _store.Customers;
            cartsTab.Items = _store.Items;
            cartsTab.Customers = _store.Customers;
            ordersTab.Customers = GetAllCustomersWithHistory();
            priorityOrdersTab1.Customers = GetAllCustomersWithHistory();
            priorityOrdersTab1.Items = _store.Items;

            itemsTab.ItemsChanged += ItemsTab_ItemsChanged;
            customersTab.CustomersChanged += CustomersTab_CustomersChanged;
            cartsTab.OrdersTab = ordersTab;
            cartsTab.DataChanged += CartsTab_DataChanged;
            ordersTab.OrderChanged += OrdersTab_OrderChanged;
            priorityOrdersTab1.PriorityOrderChanged += PriorityOrdersTab_PriorityOrderChanged;
            FormClosing += MainForm_FormClosing;
            _isLoading = false;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveStore();
        }

        private void OrdersTab_OrderChanged(object sender, EventArgs e)
        {
            SaveStore();
        }

        private void CustomersTab_CustomersChanged(object sender, EventArgs e)
        {
            foreach (Customer previousCustomer in _knownActiveCustomers)
            {
                if (!_store.Customers.Contains(previousCustomer) &&
                    !_store.ArchivedCustomers.Contains(previousCustomer))
                {
                    _store.ArchivedCustomers.Add(previousCustomer);
                }
            }

            _knownActiveCustomers = new List<Customer>(_store.Customers);

            cartsTab.Customers = _store.Customers;
            cartsTab.RefreshData();

            List<Customer> customersWithHistory = GetAllCustomersWithHistory();
            ordersTab.Customers = customersWithHistory;
            priorityOrdersTab1.Customers = customersWithHistory;
            SaveStore();
        }

        private List<Customer> GetAllCustomersWithHistory()
        {
            return _store.Customers
                .Concat(_store.ArchivedCustomers ?? new List<Customer>())
                .ToList();
        }

        /// <summary>
        /// Обрабатка загрузку главной формы
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            
        }

        private void SaveStore()
        {
            if (_isLoading || _store == null) return;
            try { ProjectSerializer.Save(_dataPath, _store); }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить данные: " + ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CartsTab_DataChanged(object sender, EventArgs e)
        {
            ordersTab.RefreshData();
            priorityOrdersTab1.RefreshData();
            SaveStore();
        }

        /// <summary>
        /// Обработка переключения вкладок
        /// </summary>
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == CartsTabPage)
                cartsTab.RefreshData();
            else if (tabControl.SelectedTab == OrderTabPage)
                ordersTab.RefreshData();
            else if (tabControl.SelectedTab == PriorityOrderTabPage)
                priorityOrdersTab1.RefreshData();
        }

        /// <summary>
        /// Обработчик изменения списка товаров — обновляет связанные вкладки
        /// </summary>
        private void ItemsTab_ItemsChanged(object sender, EventArgs e)
        {
            cartsTab.RefreshData();
            ordersTab.RefreshData();
            priorityOrdersTab1.Items = _store.Items;
            SaveStore();
        }

        private void itemsTab_Load(object sender, EventArgs e)
        {

        }

        private void PriorityOrdersTab_PriorityOrderChanged(object sender, EventArgs e)
        {
            SaveStore();
            ordersTab.RefreshData();
            priorityOrdersTab1.RefreshData();
        }
    }
}
