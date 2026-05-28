using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ContactApp.Models
{
    /// <summary>
    /// Класс контакта.
    /// </summary>
    public class Contact
    {
        private string _fullName;
        private DateTime _birthDate;
        private string _phoneNumber;
        private string _socialUrl;

        /// <summary>
        /// Возвращает и задает ФИО контакта.
        /// </summary>
        public string FullName
        {
            get {  return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ФИО не может быть пустым.");

                if (value.Length > 150)
                    throw new ArgumentException("ФИО не может быть больше 150 символов.");

                _fullName = value;
            }
        }

        /// <summary>
        /// Возвращает и задает дату рождения.
        /// </summary>
        public DateTime BirthDate
        {
            get { return _birthDate; }
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Дата рождения не может быть больше сегодняшней.");

                _birthDate = value;
            }
        }

        /// <summary>
        /// Возвращает и задает номер телефона.
        /// Начинается с '+' и дальше только цифры.
        /// </summary>
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Телефон не может быть пустым.");

                value = value.Trim();

                if (value[0] != '+')
                    throw new ArgumentException("Телефон должен начинаться с " + ".");

                for (int i = 1; i < value.Length; i++)
                {
                    if (!char.IsDigit(value[i]))
                        throw new ArgumentException("Телефон должен содержать только '+' в начале и цифры.");

                    _phoneNumber = value;
                }
            }
        }

        /// <summary>
        /// Возвращает и задает ссылку в соцсети.
        /// Может быть пустой.
        /// </summary>
        public string SocialUrl
        {
            get { return _socialUrl; }
            set
            {
                string url = value?.Trim();

                if (string.IsNullOrEmpty(url))
                {
                    _socialUrl = url;
                    return;
                }

                try
                {
                    Uri uri = new Uri(url);
                    _socialUrl = url;
                }
                catch (UriFormatException)
                {
                    throw new ArgumentException("Некорректный URL в соцсети.");
                }
            }
        }

        /// <summary>
        /// Создает пустой экземпляр класса Contact.
        /// </summary>
        public Contact() { }

        /// <summary>
        /// Создает экземпляр класса Contact.
        /// </summary>
        /// <param name="fullName">ФИО, не более 150 символов.</param>
        /// <param name="birthDate">Дата рождения.</param>
        /// <param name="phoneNumber">Телефон в формате '+....'.</param>
        /// <param name="socialUrl">URL в соцсети (может быть пустым).</param>
        public Contact(string fullName, DateTime birthDate, string phoneNumber, string socialUrl)
        {
            FullName = fullName;
            BirthDate = birthDate;
            PhoneNumber = phoneNumber;
            SocialUrl = socialUrl;
        }

        /// <summary>
        /// Возвращает строковое представление контакта.
        /// </summary>
        /// <returns>ФИО, дата рождения, телефон.</returns>
        public override string ToString()
        {
            return $"{FullName}, {BirthDate:dd.MM.yyyy}, {PhoneNumber}";
        }
    }
}
