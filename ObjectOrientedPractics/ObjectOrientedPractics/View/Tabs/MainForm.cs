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


            itemsTab1.ItemsChanged += ItemsTab1_ItemsChanged;
        }

        private void ItemsTab1_ItemsChanged(object sender, EventArgs e)
        {
            cartsTab1.RefreshData();

            _priorityOrdersTab.Items = _store.Items;
            _priorityOrdersTab.UpdatePriorityOrder();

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