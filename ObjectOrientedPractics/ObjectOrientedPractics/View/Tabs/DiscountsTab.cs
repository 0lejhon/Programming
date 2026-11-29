using ObjectOrientedPractics.Model.Discounts;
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

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class DiscountsTab : UserControl
    {
        public DiscountsTab()
        {
            InitializeComponent();
            InitializeTestData();
            UpdateUI();
        }

        private List<Item> _testItems;
        private PointsDiscount _pointsDiscount;

        private void InitializeTestData()
        {
            _testItems = new List<Item>
            {
                new Item("Телефон", "Смартфон", 30000, Category.Electronics),
                new Item("Футболка", "Хлопковая", 1500, Category.Clothes),
                new Item("Кроссовки", "Спортивные", 5000, Category.Shoes)
            };

            _pointsDiscount = new PointsDiscount();
        }

        private void UpdateUI()
        {
            InfoLabel.Text = _pointsDiscount.Info;

            double total = 0;
            foreach (Item item in _testItems)
            {
                total += item.Cost;
            }

            ProductsAmountLabel.Text = total.ToString("F2") + " руб.";

            double discount = _pointsDiscount.Calculate(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            double discount = _pointsDiscount.Calculate(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
            InfoLabel.Text = _pointsDiscount.Info;
        }

        private void ApplyBtn_Click(object sender, EventArgs e)
        {
            double discount = _pointsDiscount.Apply(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
            InfoLabel.Text = _pointsDiscount.Info;
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            _pointsDiscount.Update(_testItems);
            InfoLabel.Text = _pointsDiscount.Info;
            double discount = _pointsDiscount.Calculate(_testItems);
            DiscountAmountLabel.Text = discount.ToString("F2") + " руб.";
        }
    }
}
