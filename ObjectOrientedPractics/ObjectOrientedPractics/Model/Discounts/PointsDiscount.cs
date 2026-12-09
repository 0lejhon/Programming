using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Discounts
{
    public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
    {
        private int _points;

        public int Points
        {
            get { return _points; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Количество не может быть отрицательным.");
                _points = value;
            }
        }

        public string Info
        {
            get
            {
                return "Накопительная - " + Points + " баллов";
            }
        }

        public PointsDiscount()
        {
            Points = 0;
        }

        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0)
                return 0.0;

            double totalCost = 0.0;
            foreach (Item item in items)
            {
                totalCost += item.Cost;
            }

            double maxDiscount = totalCost * 0.30;
            double discount = Math.Min(Points, maxDiscount);

            return Math.Round(discount, 2);
        }

        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);

            if (discount > 0)
                Points = Points - (int)Math.Round(discount);

            return discount;
        }

        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;

            double totalCost = 0.0;
            foreach (Item item in items)
            {
                totalCost += item.Cost;
            }

            int earnedPoints = (int)Math.Ceiling(totalCost * 0.10);
            Points = Points + earnedPoints;
        }


        /// <inheritdoc/>
        public int CompareTo(PointsDiscount other)
        {
            if (other is null) return 1;

            return Points.CompareTo(other.Points);
        }
    }
}
