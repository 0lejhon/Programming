using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class CustomerTab : UserControl
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CustomerTab"/>.
        /// </summary>
        public CustomerTab()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Хранит список покупателей.
        /// </summary>
        private List<Customer> _customers = new();

        private Customer _currentCustomer;


        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                if (value == null)
                    _customers = new List<Customer>();
                else
                    _customers = value;

                CustomersListBox.Items.Clear();
                foreach (Customer customer in _customers)
                    CustomersListBox.Items.Add(customer);
            }
        }

        /// <summary>
        /// Создает нового покупателя, добавляет его в список и выделяет его в списке покупателей.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">аргументы события.</param>
        private void CustomersAddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Customer customer = new Customer("Новый покупатель");

                _customers.Add(customer);
                CustomersListBox.Items.Add(customer);

                CustomersListBox.SelectedItem = customer;
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        /// <summary>
        /// Отображает данные выбранного покупателя в полях редактирования.
        /// </summary>
        /// <param name="sender">Источнкик события.</param>
        /// <param name="e">Аргументы события.</param>
        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedItem is not Customer customer)
                return;

            _currentCustomer = customer;

            IDCustomerTextBox.Text = customer.Id.ToString();
            NameCustomerTextBox.Text = customer.Fullname;
            addressControl1.Address = customer.Address;

            IsPriorityCheckBox.Checked = customer.IsPriority;

            UpdateDiscountsListBox();
        }

        /// <summary>
        /// Созраняет новое полное имя выбранного покупателя.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void NameCustomerTextBox_Leave(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedItem is not Customer customer)
                return;

            try
            {
                customer.Fullname = NameCustomerTextBox.Text;

                RefreshSelectedCustomer();
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                NameCustomerTextBox.Text = customer.Fullname;
            }
        }

        /// <summary>
        /// Обновляет отображение выбранного покупателя в списке.
        /// </summary>
        private void RefreshSelectedCustomer()
        {
            int selectedIndex = CustomersListBox.SelectedIndex;

            if (selectedIndex < 0)
                return;

            CustomersListBox.Items.RemoveAt(selectedIndex);
            CustomersListBox.Items.Insert(selectedIndex, _customers[selectedIndex]);
            CustomersListBox.SelectedIndex = selectedIndex;
        }

        /// <summary>
        /// Удаляет выбранного покупателя из списка покупателей и очищает поля редактирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void CustomersRemoveBtn_Click(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedItem is not Customer customer)
            {
                MessageBox.Show("Выберите покупателя для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _customers.Remove(customer);
            CustomersListBox.Items.Remove(customer);

            IDCustomerTextBox.Clear();
            NameCustomerTextBox.Clear();
        }

        /// <summary>
        /// Проверяет корректность полного имени покупателя и подсвечивает поле при некорректном значении.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void NameCustomerTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(NameCustomerTextBox.Text) || (NameCustomerTextBox.Text.Length > 200))
            {
                NameCustomerTextBox.BackColor = Color.LightPink;
            }
            else
            {
                NameCustomerTextBox.BackColor = Color.White;
            }
        }

        private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedItem is not Customer customer)
                return;

            customer.IsPriority = IsPriorityCheckBox.Checked;
        }

        private void UpdateDiscountsListBox()
        {
            DiscountsListBox.Items.Clear();

            if (_currentCustomer == null || _currentCustomer.Discounts == null) return;

            foreach (IDiscount discount in _currentCustomer.Discounts)
            {
                DiscountsListBox.Items.Add(discount.Info);
            }
        }

        private void AddDiscountsBtn_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Сначала выберите покупателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form categoryForm = new Form();
            categoryForm.Text = "Выбор категории скидки";
            categoryForm.Size = new Size(300, 150);
            categoryForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            categoryForm.StartPosition = FormStartPosition.CenterParent;
            categoryForm.MaximizeBox = false;
            categoryForm.MinimizeBox = false;

            Label label = new Label();
            label.Text = "Категория:";
            label.Location = new Point(20, 20);
            label.AutoSize = true;

            ComboBox categoryComboBox = new ComboBox();
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Location = new Point(100, 17);
            categoryComboBox.Width = 150;

            Array categories = Enum.GetValues(typeof(Category));
            foreach (object category in categories)
            {
                categoryComboBox.Items.Add(category);
            }

            categoryComboBox.SelectedIndex = 0;

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(100, 60);
            okButton.Size = new Size(75, 30);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(185, 60);
            cancelButton.Size = new Size(75, 30);

            categoryForm.Controls.Add(label);
            categoryForm.Controls.Add(categoryComboBox);
            categoryForm.Controls.Add(okButton);
            categoryForm.Controls.Add(cancelButton);
            categoryForm.AcceptButton = okButton;
            categoryForm.CancelButton = cancelButton;

            if (categoryForm.ShowDialog(this) == DialogResult.OK)
            {
                Category selectedCategoty = (Category)categoryComboBox.SelectedItem;

                bool exists = false;
                foreach (IDiscount discount in _currentCustomer.Discounts)
                {
                    if (discount is PercentDiscount pd && pd.Category == selectedCategoty)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    MessageBox.Show("Скидка на категорию \"" + selectedCategoty + "\" уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PercentDiscount newDiscount = new PercentDiscount(selectedCategoty);
                _currentCustomer.Discounts.Add(newDiscount);
                UpdateDiscountsListBox();
            }
        }

        private void RemoveDiscountsBtn_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Сначала выберите покупателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DiscountsListBox.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите скидку для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DiscountsListBox.SelectedIndex == 0)
            {
                MessageBox.Show("Накопительную скидку удалить нельзя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IDiscount discountToRemove = _currentCustomer.Discounts[DiscountsListBox.SelectedIndex];
            _currentCustomer.Discounts.Remove(discountToRemove);
            UpdateDiscountsListBox();
        }
    }
}