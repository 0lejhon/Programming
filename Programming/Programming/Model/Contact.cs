namespace Programming.Model
{
    public class Contact
    {
        private string _name;
        private string _surname;
        private string _phoneNumber;
        private string _email;
        private string _isFavorite;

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

        public string Email { get; set; }

        public string IsFavorite
        {
            get { return _isFavorite; }
            set { _isFavorite = value; }
        }

        public Contact() { }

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