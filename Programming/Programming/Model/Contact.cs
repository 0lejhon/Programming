namespace Programming.Model
{
    public class Contact
    {
        private string _name;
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
                _name = value.Trim();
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

        public Contact(string name, string phoneNumber, string email, string isFavorite)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            IsFavorite = isFavorite;
        }
    }
}