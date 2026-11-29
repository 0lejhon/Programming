using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Discounts;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class PercentDiscountTab : UserControl
    {
        public PercentDiscountTab()
        {
            InitializeComponent();
            InitializeTestData();
            UpdateUI();
        }

        private List<Item> _testItems;
        private PercentDiscount _percentDiscount;

        private void InitializeTestData()
        {
            _testItems = new List<Item>
            {
                new Item("Телефон", "Смартфон", 30000, Category.Electronics),
                new Item("Ноутбук", "Игровой", 50000, Category.Electronics),
                new Item("Футболка", "Хлопковая", 1500, Category.Clothes),
                new Item("Кроссовки", "Спортивные", 5000, Category.Shoes)
            };

            _percentDiscount = new PercentDiscount(Category.Electronics);
        }

        private void UpdateUI()
        {
            InfoLabel.Text = _percentDiscount.Info;

            double total = 0;
            foreach (Item item in _testItems)
            {
                total += item.Cost;
            }
            ProductsAmountLabel.Text = total.ToString("F2") + " руб.";

            double discount = _percentDiscount.Calculate(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            double discount = _percentDiscount.Calculate(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
            InfoLabel.Text = _percentDiscount.Info;
        }

        private void ApplyBtn_Click(object sender, EventArgs e)
        {
            double discount = _percentDiscount.Apply(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
            InfoLabel.Text = _percentDiscount.Info;
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            _percentDiscount.Update(_testItems);
            InfoLabel.Text = _percentDiscount.Info;
            double discount = _percentDiscount.Calculate(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
        }
    }
}
