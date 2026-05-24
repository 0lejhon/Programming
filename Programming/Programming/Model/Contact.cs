namespace Programming.Model
{
    /// <summary>
    /// Класс контакта.
    /// </summary>
    public class Contact
    {
        private string _name;
        private string _surname;
        private string _phoneNumber;
        private string _email;
        private string _isFavorite;

        /// <summary>
        /// Возвращает и задает имя. Только буквы английского алфавита, не пустое.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя не может быть пустым");

                AssertStringContainsOnlyLetters(value, "Name");
                _name = value.Trim();
            }
        }

        /// <summary>
        /// Возвращает и задает фамилию. Только буквы английского алфавита, не пустое.
        /// </summary>
        public string Surname
        {
            get { return _surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Фамилия не может быть пустой");
                AssertStringContainsOnlyLetters(value, "Surname");
                _surname = value.Trim();
            }
        }

        /// <summary>
        /// Возвращает и задает номер телефона. Не пустой.
        /// </summary>
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Номер телефона не может быть пустым");
                _phoneNumber = value.Trim();
            }
        }

        /// <summary>
        /// Возвращает и задает электронную почту.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Возвращает и задает статус избранного.
        /// </summary>
        public string IsFavorite
        {
            get { return _isFavorite; }
            set { _isFavorite = value; }
        }

        /// <summary>
        /// Создает пустой экземпляр класса <see cref="Contact"/>.
        /// </summary>
        public Contact() { }

        /// <summary>
        /// Создает экземпляр класса <see cref="Contact"/>.
        /// </summary>
        /// <param name="name">Имя. Только буквы английского алфавита, не пустое.</param>
        /// <param name="phoneNumber">Номер телефона. Не пустой.</param>
        /// <param name="email">Электронная почта.</param>
        /// <param name="isFavorite">Статус избранного.</param>
        /// <param name="surname">Фамилия. Только буквы английского алфавита, не пустое.</param>
        public Contact(string name, string phoneNumber, string email, string isFavorite, string surname)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            IsFavorite = isFavorite;
            Surname = surname;
        }

        private void AssertStringContainsOnlyLetters(string value, string propertyName)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if ((value[i] < 'a') || (value[i] > 'z') && (value[i] < 'A' || value[i] > 'Z'))
                    throw new ArgumentException($"Значение свойства {propertyName} содержит недопустимые символы. Разрешены только символы английского алфавита");
            }
        }
    }
}   