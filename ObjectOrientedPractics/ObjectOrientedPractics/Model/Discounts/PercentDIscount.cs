using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Discounts
{
    public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
    {
        private int _percent;
        private Category _category;
        private double _totalSpent;

        public int Percent
        {
            get { return _percent; }
            private set
            {
                if (value < 1 || value > 10)
                    throw new ArgumentException("Процент скидки должен быть от 1 до 10%.");
                _percent = value;
            }
        }

        public Category Category
        {
            get { return _category; }
        }

        public double TotalSpent
        {
            get { return _totalSpent; }
        }

        public string Info
        {
            get
            {
                return "Процентная \"" + Category + "\" - " + Percent + "%";
            }
        }

        public PercentDiscount(Category category)
        {
            _category = category;
            Percent = 1;
            _totalSpent = 0.0;
        }

        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0)
                return 0.0;

            double categoryTotal = 0.0;
            foreach (Item item in items)
            {
                if (item.Category == _category)
                    categoryTotal += item.Cost;
            }

            if (categoryTotal == 0)
                return 0.0;

            double discount = categoryTotal * Percent / 100.0;

            return Math.Round(discount, 2);
        }

        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;

            double categoryTotal = 0.0;
            foreach (Item item in items)
            {
                if (item.Category == _category)
                    categoryTotal += item.Cost;
            }

            if (categoryTotal == 0)
                return;

            _totalSpent = _totalSpent + categoryTotal;

            int newPercent = 1 + (int)(_totalSpent / 1000);
            if (newPercent > 10)
                newPercent = 10;

            Percent = newPercent;   
        }


        /// <inheritdoc/>
        public int CompareTo(PercentDiscount other)
        {
            if (other is null) return 1;

            return Percent.CompareTo(other.Percent);
        }
    }
}
