using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Класс покупателя.
    /// </summary>
    public class Customer
    {
        private readonly int _id;
        private string _fullname;
        private string _address;

        /// <summary>
        /// Возвращает уникальный идентификатор покупателя.
        /// </summary>
        public int Id { get { return _id; } }

        /// <summary>
        /// Возвращает и задает ФИО покупателя.
        /// </summary>
        public string Fullname 
        { 
            get { return _fullname; } 
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Fullname));

                _fullname = value;
            }
        }

        /// <summary>
        /// Возвращает и задает адрес доставки.
        /// </summary>
        public string Address
        {
            get { return _address; } 
            set
            {
                ValueValidator.AssertStringOnLength(value, 500, nameof(Address));

                _address = value;
            }
        }

        /// <summary>
        /// Возвращает строковое представление покупателя.
        /// </summary>
        /// <returns>ФИО покупателя..</returns>
        public override string ToString()
        {
            return $"{Id}. {Fullname}";
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Customer"/>.
        /// </summary>
        /// <param name="fullname">ФИО покупателя.</param>
        /// <param name="address">Адрес доставки.</param>
        public Customer(string fullname, string address)
        {
            Fullname = fullname;
            Address = address;

            _id = IdGenerator.GetNextId();
        }
    }
}
