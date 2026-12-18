using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Класс товара.
    /// </summary>
    public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
    {
        private readonly int _id;
        private string _name;
        private string _info;
        private double _cost;

        private Category _category;

        /// <summary>
        /// Событие, возникающее при изменении названия товара.
        /// </summary>
        public event EventHandler<EventArgs> NameChanged;

        /// <summary>
        /// Событие, возникающее при изменении стоимости товара.
        /// </summary>
        public event EventHandler<EventArgs> CostChanged;

        /// <summary>
        /// Событие, возникающее при изменении описания товара.
        /// </summary>
        public event EventHandler<EventArgs> InfoChanged;

        /// <summary>
        /// Возвращает уникальный идентификатор товара.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Получает и задает название товара.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название товара не может быть пустым.");

                ValueValidator.AssertStringOnLength(value, 200, nameof(Name));

                if (_name != value)
                {
                    _name = value;
                    NameChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Получает и задает описание товара.
        /// </summary>
        public string Info
        {
            get { return _info; }
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Описание товара не может быть пустым.");

                ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));

                if (_info != value)
                {
                    _info = value;
                    InfoChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Получает и задает стоимость товара.
        /// </summary>
        public double Cost
        {
            get { return _cost; }
            set
            {
                if ((value < 0) || (value > 100000))
                    throw new ArgumentException("Стоимость товара должна быть от 0 до 100 000.");

                if (_cost != value)
                {
                    _cost = value;
                    CostChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Возвращает и задает категорию товара.
        /// </summary>
        public Category Category
        {
            get { return _category; }
            set { _category = value; }
        }

        /// <summary>
        /// Возвращает строковое представление товара.
        /// </summary>
        /// <returns>Название товара.</returns>
        public override string ToString()
        {
            return $"{Id}. {Name}";
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Item"/>.
        /// </summary>
        /// <param name="name">Название товара.</param>
        /// <param name="info">Описание товара.</param>
        /// <param name="cost">Стоимость товара.</param>
        /// <param name="category">Категория товара.</param>
        public Item(string name, string info, double cost, Category category)
        {
            Name = name;
            Info = info;
            Cost = cost;

            _id = IdGenerator.GetNextId();

            Category = category;
        }

        /// <inheritdoc/>
        public object Clone()
        {
            return new Item(Name, Info, Cost, Category);
        }

        /// <inheritdoc/>
        public bool Equals(Item other)
        {
            if (other is null) return false;

            if (ReferenceEquals(this, other)) return true;

            return Name == other.Name && Info == other.Info && Cost == other.Cost && Category == other.Category;
        }

        public override bool Equals(object obj)
        {
                return Equals(obj as Item);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Info, Cost, Category);
        }


        /// <inheritdoc/>
        public int CompareTo(Item other)
        {
            if (other is null) return 1;
            return Cost.CompareTo(other.Cost);
        }
    }
}