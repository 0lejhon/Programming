using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Tabs;
using System.Drawing.Text;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {

        private Store _store;

        private PriorityOrdersTab _priorityOrdersTab;

        public MainForm()
        {
            InitializeComponent();

            _store = new Store();

            _priorityOrdersTab = new PriorityOrdersTab();
            _priorityOrdersTab.Items = _store.Items;

            priorityOrdersTab1.Controls.Add(_priorityOrdersTab);

            itemsTab1.Items = _store.Items;
            customerTab1.Customers = _store.Customers;

            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;
            cartsTab1.RefreshData();

            ordersTab1.Customers = _store.Customers;
            ordersTab1.UpdateOrders();

            // Подписываемся на событие изменения товаров во вкладке ItemsTab
            itemsTab1.ItemsChanged += ItemsTab1_ItemsChanged;
        }

        /// <summary>
        /// Обработчик события изменения товаров.
        /// Обновляет данные во всех остальных вкладках.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ItemsTab1_ItemsChanged(object sender, EventArgs e)
        {
            // Обновляем данные во вкладке корзины
            cartsTab1.RefreshData();

            // Обновляем данные во вкладке приоритетных заказов
            _priorityOrdersTab.Items = _store.Items;
            _priorityOrdersTab.UpdatePriorityOrder();

            // Обновляем данные во вкладке заказов (товары в заказах могут измениться)
            ordersTab1.UpdateOrders();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
                cartsTab1.RefreshData();

            if (tabControl1.SelectedIndex == 3)
                ordersTab1.UpdateOrders();
        }
    }
}