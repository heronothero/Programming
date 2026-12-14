using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Вкладка для работы с приоритетными заказами
    /// </summary>
    public partial class PriorityOrdersTab : UserControl
    {
        public event EventHandler PriorityOrderChanged;

        private List<Customer> _customers = new List<Customer>();
        private List<Item> _items = new List<Item>();
        private List<PriorityOrder> _priorityOrders = new List<PriorityOrder>();
        private PriorityOrder _currentOrder;
        private bool _isUpdating;
        private ComboBox _ordersComboBox;
        private ComboBox _itemsComboBox;
        private DateTimePicker _deliveryDatePicker;
        private Label _orderPickerLabel;
        private Label _itemPickerLabel;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers
        {
            get => _customers;
            set { _customers = value ?? new List<Customer>(); RefreshData(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Item> Items
        {
            get => _items;
            set { _items = value ?? new List<Item>(); UpdateItemsComboBox(); }
        }

        /// <summary>
        /// Инициализация компонентов в PriotityOrdersTab
        /// </summary>
        public PriorityOrdersTab()
        {
            InitializeComponent();
            ConfigureControls();
        }

        private void ConfigureControls()
        {
            Dock = DockStyle.Fill;
            tableLayoutPanel1.Dock = DockStyle.Fill;

            _orderPickerLabel = new Label { Text = "Priority order:", AutoSize = true, Margin = new Padding(6, 9, 6, 3) };
            _ordersComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260, Margin = new Padding(3, 3, 12, 3) };
            _ordersComboBox.SelectedIndexChanged += OrdersComboBox_SelectedIndexChanged;

            _itemPickerLabel = new Label { Text = "Product:", AutoSize = true, Margin = new Padding(6, 9, 6, 3) };
            _itemsComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220, Margin = new Padding(3, 3, 6, 3) };

            _deliveryDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Width = 110,
                Margin = new Padding(3)
            };
            _deliveryDatePicker.ValueChanged += DeliveryDatePicker_ValueChanged;

            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(4),
                BackColor = SystemColors.Control
            };
            topPanel.Controls.Add(_orderPickerLabel);
            topPanel.Controls.Add(_ordersComboBox);
            topPanel.Controls.Add(_itemPickerLabel);
            topPanel.Controls.Add(_itemsComboBox);
            topPanel.Controls.Add(new Label { Text = "Delivery date:", AutoSize = true, Margin = new Padding(6, 9, 3, 3) });
            topPanel.Controls.Add(_deliveryDatePicker);

            Controls.Add(tableLayoutPanel1);
            Controls.Add(topPanel);
            topPanel.BringToFront();

            OrderItemsTextBox.ReadOnly = true;
            OrderItemsTextBox.ScrollBars = ScrollBars.Vertical;
            StatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
            DeliveryTimeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DeliveryTimeComboBox.DataSource = Enum.GetValues(typeof(DeliveryTimeRange));
            addressControl1.AddressChanged += AddressControl_AddressChanged;
        }

        public void RefreshData()
        {
            int? selectedId = _currentOrder?.Id;
            _priorityOrders = new List<PriorityOrder>();
            foreach (Customer customer in _customers)
            {
                if (customer?.Orders == null) continue;
                foreach (Order order in customer.Orders)
                    if (order is PriorityOrder priorityOrder)
                        _priorityOrders.Add(priorityOrder);
            }

            _isUpdating = true;
            _ordersComboBox.BeginUpdate();
            _ordersComboBox.Items.Clear();
            foreach (PriorityOrder order in _priorityOrders)
                _ordersComboBox.Items.Add(order);
            _ordersComboBox.EndUpdate();

            int index = selectedId.HasValue
                ? _priorityOrders.FindIndex(order => order.Id == selectedId.Value)
                : -1;
            if (index < 0 && _priorityOrders.Count > 0) index = 0;
            _ordersComboBox.SelectedIndex = index;
            _isUpdating = false;

            if (index >= 0) SelectOrder(_priorityOrders[index]);
            else ClearFields();
            UpdateItemsComboBox();
        }

        private void UpdateItemsComboBox()
        {
            if (_itemsComboBox == null) return;
            _itemsComboBox.BeginUpdate();
            _itemsComboBox.Items.Clear();
            foreach (Item item in _items)
                _itemsComboBox.Items.Add(item);
            _itemsComboBox.EndUpdate();
            if (_itemsComboBox.Items.Count > 0) _itemsComboBox.SelectedIndex = 0;
        }

        private void OrdersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            SelectOrder(_ordersComboBox.SelectedItem as PriorityOrder);
        }

        private void SelectOrder(PriorityOrder order)
        {
            _currentOrder = order;
            if (order == null) { ClearFields(); return; }

            _isUpdating = true;
            IdTextBox.Text = order.Id.ToString();
            CreatedTextBox.Text = order.CreatedAt.ToString("g");
            StatusComboBox.SelectedItem = order.OrderStatus;
            DeliveryTimeComboBox.SelectedItem = order.DeliveryTimeRange;
            _deliveryDatePicker.Value = order.DeliveryDate < DateTime.Today ? DateTime.Today : order.DeliveryDate;
            addressControl1.Address = order.DeliveryAddress;
            UpdateOrderItems();
            SumLabel.Text = order.Total.ToString("0.00") + " ₽";
            _isUpdating = false;
        }

        private void ClearFields()
        {
            _currentOrder = null;
            _isUpdating = true;
            IdTextBox.Clear();
            CreatedTextBox.Clear();
            OrderItemsTextBox.Clear();
            SumLabel.Text = "0.00 ₽";
            _isUpdating = false;
        }

        private void UpdateOrderItems()
        {
            if (_currentOrder == null) { OrderItemsTextBox.Clear(); return; }
            OrderItemsTextBox.Lines = _currentOrder.Items
                .Select((item, index) => (index + 1) + ". " + item.Name + " — " + item.Cost.ToString("0.00") + " ₽")
                .ToArray();
            SumLabel.Text = _currentOrder.Total.ToString("0.00") + " ₽";
        }

        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentOrder == null || !(StatusComboBox.SelectedItem is OrderStatus)) return;
            _currentOrder.OrderStatus = (OrderStatus)StatusComboBox.SelectedItem;
            NotifyChanged();
        }

        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentOrder == null || !(DeliveryTimeComboBox.SelectedItem is DeliveryTimeRange)) return;
            _currentOrder.DeliveryTimeRange = (DeliveryTimeRange)DeliveryTimeComboBox.SelectedItem;
            NotifyChanged();
        }

        private void DeliveryDatePicker_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentOrder == null) return;
            _currentOrder.DeliveryDate = _deliveryDatePicker.Value.Date;
            NotifyChanged();
        }

        private void AddressControl_AddressChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentOrder == null) return;
            _currentOrder.DeliveryAddress = addressControl1.Address;
            NotifyChanged();
        }

        private void AddItemButton_Click(object sender, EventArgs e)
        {
            if (_currentOrder == null)
            {
                MessageBox.Show("Сначала выберите приоритетный заказ.", "Нет выбранного заказа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Item item = _itemsComboBox.SelectedItem as Item;
            if (item == null)
            {
                MessageBox.Show("Нет доступных товаров для добавления.", "Товары не найдены", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _currentOrder.Items.Add(item);
            UpdateOrderItems();
            NotifyChanged();
        }

        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (_currentOrder == null || _currentOrder.Items.Count == 0) return;
            int selectedIndex = GetSelectedItemIndex();
            if (selectedIndex < 0)
            {
                MessageBox.Show("Укажите номер товара для удаления в начале строки (например, 1).", "Выберите товар", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _currentOrder.Items.RemoveAt(selectedIndex);
            UpdateOrderItems();
            NotifyChanged();
        }

        private int GetSelectedItemIndex()
        {
            // В текстовом списке выбирается строка; индекс определяется по выделенной строке.
            int caretLine = OrderItemsTextBox.GetLineFromCharIndex(OrderItemsTextBox.SelectionStart);
            return caretLine >= 0 && caretLine < _currentOrder.Items.Count ? caretLine : -1;
        }

        private void ClearOrderButton_Click(object sender, EventArgs e)
        {
            if (_currentOrder == null || _currentOrder.Items.Count == 0) return;
            DialogResult result = MessageBox.Show("Удалить все товары из выбранного заказа?", "Очистка заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;
            _currentOrder.Items.Clear();
            UpdateOrderItems();
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            PriorityOrderChanged?.Invoke(this, EventArgs.Empty);
        }

        private void IdTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void CreatedTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void addressControl1_Load(object sender, EventArgs e)
        {

        }

        private void OrderItemsTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void SumLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
