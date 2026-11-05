using ObjectOrientedPractics.Model;
using System.Drawing.Text;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {

        private Store _store;

        public MainForm()
        {
            InitializeComponent();

            _store = new Store();

            itemsTab1.Items = _store.Items;
            customerTab1.Customers = _store.Customers;
        }

    }
}
