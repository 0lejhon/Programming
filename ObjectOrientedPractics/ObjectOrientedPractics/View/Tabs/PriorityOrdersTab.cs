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
    public partial class PriorityOrdersTab : UserControl
    {
        public PriorityOrdersTab()
        {
            InitializeComponent();

            _priorityOrder = new PriorityOrder();

            InitializeComboBoxes();
            UpdatePriorityOrder();
        }

        private PriorityOrder _priorityOrder;

        private List<Item> _items;

        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        private void InitializeComboBoxes()
        {
            OrdersStatusComboBox.Items.Clear();

            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
                OrdersStatusComboBox.Items.Add(status);

            DeliveryTimeComboBox.Items.Clear();

            foreach (DeliveryTime deliveryTime in Enum.GetValues(typeof(DeliveryTime)))
            {
                DeliveryTimeComboBox.Items.Add(deliveryTime);
            }
        }

        private void UpdatePriorityOrder()
        {
            OrdersIdTextBox.Text = _priorityOrder.Id.ToString();
            OrdersDateTextBox.Text = _priorityOrder.CreationDate.ToString();
            OrderAmountLabel.Text = _priorityOrder.Amount.ToString();

            addressControl1.Address = _priorityOrder.Address;

            OrdersItemsListBox.Items.Clear();

            OrdersStatusComboBox.SelectedItem = _priorityOrder.Status;
            DeliveryTimeComboBox.SelectedItem = _priorityOrder.DesiredDeliveryTime;

            foreach (Item item in _priorityOrder.Items)
                OrdersItemsListBox.Items.Add(item);

        }

        private void AddOrderBtn_Click(object sender, EventArgs e)
        {
            if (_items == null || _items.Count == 0)
            {
                MessageBox.Show("В магазине нет товаров.");
                return;
            }
            Random random = new Random();

            int index = random.Next(_items.Count);

            _priorityOrder.Items.Add(_items[index]);

            UpdatePriorityOrder();
        }

        private void RemoveOrderBtn_Click(object sender, EventArgs e)
        {
            if (_priorityOrder == null)
            {
                MessageBox.Show("Сначала создайте или выберите заказ.");
                return;
            }

            if (OrdersItemsListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления.");
                return;
            }

            Item selectedItem = OrdersItemsListBox.SelectedItem as Item;

            int index = OrdersItemsListBox.SelectedIndex;

            _priorityOrder.Items.Remove(selectedItem);

            UpdatePriorityOrder();

            if (OrdersItemsListBox.Items.Count > 0)
            {
                if (index >= OrdersItemsListBox.Items.Count)
                    index = OrdersItemsListBox.Items.Count - 1;

                OrdersItemsListBox.SelectedIndex = index;
            }
        }

        private void ClearOrderBtn_Click(object sender, EventArgs e)
        {
            if (_priorityOrder == null)
            {
                MessageBox.Show("Сначала создайте или выберите заказ.");
                return;
            }

            _priorityOrder = new PriorityOrder();

            UpdatePriorityOrder();
        }

        private void OrdersStatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (OrdersStatusComboBox.SelectedIndex == null)
                return;

            _priorityOrder.Status = (OrderStatus)OrdersStatusComboBox.SelectedItem;
        }

        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DeliveryTimeComboBox.SelectedItem == null)
                return;

            _priorityOrder.DesiredDeliveryTime = (DeliveryTime)DeliveryTimeComboBox.SelectedItem;
        }

    }
}
