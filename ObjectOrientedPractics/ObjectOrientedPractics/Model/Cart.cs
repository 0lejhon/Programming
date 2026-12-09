using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Корзина товаров покупателя.
    /// </summary>
    public class Cart : ICloneable
    {
        private List<Item> _items;

        /// <summary>
        /// Список товаров в корзине.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        /// <summary>
        /// Общая стоимость всех товаров корзины.
        /// </summary>
        public double Amount
        {
            get
            {
                if (_items == null || _items.Count == 0)
                    return 0.0;

                double amount = 0.0;

                foreach (Item item in _items)
                    amount += item.Cost;

                return amount;
            }
        }

        /// <summary>
        /// Создает пустую корзину.
        /// </summary>
        public Cart()
        {
            _items = new List<Item>();
        }


        /// <inheritdoc/>
        public object Clone()
        {
            var cloned = new Cart();
            if (_items != null)
            {
                foreach (var item in _items)
                    cloned.Items.Add((Item)item.Clone());
            }
            return cloned;
        }
    }
}
