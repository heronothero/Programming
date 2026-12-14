using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.View.Controls;
using ObjectOrientedPractics.View.Forms;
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
    /// Вкладка управления покупателями
    /// </summary>
    public partial class CustomersTab : UserControl
    {
        public event EventHandler CustomersChanged;

        private void OnCustomersChanged() => CustomersChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Список всех покупателей
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Выбранный покупатель
        /// </summary>
        private Customer selectedCustomer;

        private bool _isUpdatingFullName;

        /// <summary>
        /// Инициализация компонентов и событий в CustomersTab
        /// </summary>
        public CustomersTab()
        {
            InitializeComponent();

            RemoveButton.Click += RemoveButton_Click;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;

            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            FullNameTextBox.Leave += FullNameTextBox_Leave;
            AddressControl.AddressChanged += AddressControl_AddressChanged;
        }

        /// <summary>
        /// Коллекция покупателей для работы с UI и внешних компонентов
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value ?? new List<Customer>();

                CustomersListBox.Items.Clear();

                foreach (var customer in _customers)
                {
                    CustomersListBox.Items.Add(customer);
                }
            }
        }

        /// <summary>
        /// Очистка всех полей ввода
        /// </summary>
        private void ClearFields()
        {
            IdCustomerTextBox.Text = "";
            FullNameTextBox.Text = "";
            AddressControl.Address = new Address();
        }

        private void IdCustomerTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void IdCustomerLabel_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обработка изменения ФИО текущего покупателя
        /// </summary>
        private void FullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingFullName) return;

            int index = CustomersListBox.SelectedIndex;
            if (index < 0) return;

            string value = FullNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(value) ||
                value.Length > 200 ||
                value.Any(char.IsDigit))
            {
                FullNameTextBox.BackColor = Color.LightPink;
                return;
            }

            try
            {
                _customers[index].FullName = value;
                CustomersListBox.Items[index] = _customers[index];

                FullNameTextBox.BackColor = Color.White;
                OnCustomersChanged();
            }
            catch (ArgumentException)
            {
                FullNameTextBox.BackColor = Color.LightPink;
            }
        }

        /// <summary>
        /// Возвращает последнее корректное ФИО, если пользователь оставил поле пустым.
        /// </summary>
        private void FullNameTextBox_Leave(object sender, EventArgs e)
        {
            if (selectedCustomer == null) return;

            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) ||
                FullNameTextBox.Text.Trim().Length > 200)
            {
                _isUpdatingFullName = true;
                FullNameTextBox.Text = selectedCustomer.FullName;
                _isUpdatingFullName = false;
                FullNameTextBox.BackColor = Color.White;
            }
        }


        /// <summary>
        /// Обработка выбора покупателя из списка
        /// </summary>
        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CustomersListBox.SelectedIndex;
            if (index < 0) return;

            selectedCustomer = _customers[index];

            IdCustomerTextBox.Text = selectedCustomer.Id.ToString();
            _isUpdatingFullName = true;
            FullNameTextBox.Text = selectedCustomer.FullName;
            _isUpdatingFullName = false;
            FullNameTextBox.BackColor = Color.White;
            AddressControl.Address = selectedCustomer.Address;
            IsPriorityCheckBox.Checked = selectedCustomer.IsPriority;
            UpdateDiscountsListBox();
        }

        /// <summary>
        /// Создание нового покупателя
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.FullName = "Andrew Stone";
            customer.Address = new Address();

            _customers.Add(customer);
            CustomersListBox.Items.Add(customer);

            CustomersListBox.SelectedIndex = _customers.Count - 1;
            OnCustomersChanged();
        }

        /// <summary>
        /// Удаление выбранного покупателя
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = CustomersListBox.SelectedIndex;
            if (index < 0) return;

            _customers.RemoveAt(index);
            CustomersListBox.Items.RemoveAt(index);

            ClearFields();
            selectedCustomer = null;
            OnCustomersChanged();
        }

        /// <summary>
        /// Генерация случайного покупателя и добавление в список
        /// </summary>
        private void GenerateButton_Click(object sender, EventArgs e)
        {
            Customer customer = CustomerFactory.CreateRandom();

            _customers.Add(customer);
            CustomersListBox.Items.Add(customer);

            CustomersListBox.SelectedIndex = _customers.Count - 1;
            OnCustomersChanged();
        }

        /// <summary>
        /// Обновление адреса текущего покупателя при изменениях в AddressControl
        /// </summary>
        private void AddressControl_AddressChanged(object sender, EventArgs e)
        {
            int index = CustomersListBox.SelectedIndex;
            if (index < 0) return;

            _customers[index].Address = AddressControl.Address;
            OnCustomersChanged();
        }

        private void AddressControl_Load(object sender, EventArgs e)
        {

        }

        private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (selectedCustomer != null)
                selectedCustomer.IsPriority = IsPriorityCheckBox.Checked;
            OnCustomersChanged();
        }

        private void DiscountsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Добавляет новую процентную скидку выбранному покупателю
        /// </summary>
        private void AddDiscountButton_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null) return;

            using (var form = new AddDiscountForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    bool alreadyExists = selectedCustomer.Discounts
                        .OfType<PercentDiscount>()
                        .Any(existingDiscount => existingDiscount.Category == form.SelectedCategory);

                    if (alreadyExists)
                    {
                        MessageBox.Show(
                            "Для этой категории у покупателя уже есть процентная скидка.",
                            "Скидка уже существует",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    var discount = new PercentDiscount(form.SelectedCategory);
                    selectedCustomer.Discounts.Add(discount);

                    UpdateDiscountsListBox();
                    OnCustomersChanged();
                }
            }
        }

        /// <summary>
        /// Убирает процентную скидку выбранному покупателю
        /// </summary>
        private void RemoveDiscountButton_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null) return;

            int index = DiscountsListBox.SelectedIndex;
            if (index <= 0) return;
            if (index >= selectedCustomer.Discounts.Count) return;

            selectedCustomer.Discounts.RemoveAt(index);

            UpdateDiscountsListBox();
            OnCustomersChanged();
        }

        /// <summary>
        /// Обновляет список скидок для выбранного покупателя
        /// </summary>
        private void UpdateDiscountsListBox()
        {
            if (selectedCustomer == null) return;

            DiscountsListBox.Items.Clear();

            foreach (var discount in selectedCustomer.Discounts)
            {
                DiscountsListBox.Items.Add(discount.Info);
            }
        }
    }
}
