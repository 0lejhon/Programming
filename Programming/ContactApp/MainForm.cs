using System;
using ContactApp.Models;

namespace ContactApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            _storage = new DataStorage("contacts.json");
            _contacts = _storage.LoadContacts();
            FillContactsListBox();
            SetupEvents();
        }

        private readonly DataStorage _storage;
        private readonly List<Contact> _contacts;
        private Contact _currentContact;

        /// <summary>
        /// Заполняет ContactListBox списком полных имен контактов(отсортированным по алфавиту).
        /// </summary>
        private void FillContactsListBox()
        {
            ContactsListBox.Items.Clear();
            SortContacts();
            foreach (var contact in _contacts)
            {
                ContactsListBox.Items.Add(contact.FullName);
            }
        }


        /// <summary>
        /// Сортировака списка контактов по ФИО в алфавитном порядке.
        /// </summary>
        private void SortContacts()
        {
            int n = _contacts.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (_contacts[j].FullName.CompareTo(_contacts[j + 1].FullName) > 0)
                    {
                        Contact temp = _contacts[j];
                        _contacts[j] = _contacts[j + 1];
                        _contacts[j + 1] = temp;
                    }
                }
            }
        }

        private void SetupEvents()
        {
            ContactsListBox.SelectedIndexChanged += new System.EventHandler(ContactsListBox_SelectedIndexChanged);
        }

        /// <summary>
        /// Загружает выбранный контакт в правую панель(NameTextBox, BirthDTP и т.д.).
        /// </summary>
        private void LoadContactToForm()
        {
            int index = ContactsListBox.SelectedIndex;
            if (index == -1)
            {
                ClearForm();
                return;
            }

            _currentContact = _contacts[index];
            NameTextBox.Text = _currentContact.FullName;
            BirthDTP.Value = _currentContact.BirthDate;
            PhoneTextBox.Text = _currentContact.PhoneNumber;
            VKTextBox.Text = _currentContact.SocialUrl;
        }

        /// <summary>
        /// Очищает правую панель (очистка полей ввода).
        /// </summary>
        private void ClearForm()
        {
            NameTextBox.Text = "";
            BirthDTP.Value = DateTime.Today;
            PhoneTextBox.Text = "";
            VKTextBox.Text = "";
            _currentContact = null;
        }

        private void ContactsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadContactToForm();
        }

        /// <summary>
        /// Обработчик кнопки "Add".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                Contact contact = new Contact(
                    NameTextBox.Text.Trim(),
                    BirthDTP.Value.Date,
                    PhoneTextBox.Text.Trim(),
                    VKTextBox.Text.Trim()
                );

                _contacts.Add(contact);
                SortContacts();
                FillContactsListBox();
                ClearForm();
            }
            catch(ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
            }
            
        }

        /// <summary>
        /// Обработчик кнопки "Edit".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            if (_currentContact == null)
                return;

            try
            {
                _currentContact.FullName = NameTextBox.Text.Trim();
                _currentContact.BirthDate = BirthDTP.Value.Date;
                _currentContact.PhoneNumber = PhoneTextBox.Text.Trim();
                _currentContact.SocialUrl = VKTextBox.Text.Trim();

                SortContacts();
                FillContactsListBox();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
            }
        }

        /// <summary>
        /// Обработчик кнопки "Delete".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (_currentContact == null)
                return;

            _contacts.Remove(_currentContact);
            FillContactsListBox();
            ClearForm();
        }

        /// <summary>
        /// Проверка вводимых данных (ФИО, дата рождения, телефон).
        /// </summary>
        /// <returns>True, если все данные введены правильно.</returns>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || NameTextBox.Text.Length > 150)
            {
                MessageBox.Show("ФИО не может быть пустым и должно быть более 150 символов.", "Ошибка");
                return false;
            }

            if (BirthDTP.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Дата рождения не может быть больше сегодняшней.", "Ошибка");
                return false;
            }

            string phone = PhoneTextBox.Text.Trim();
            if (string.IsNullOrEmpty(phone) || phone[0] != '+' ||
                !phone.Substring(1).All(char.IsDigit))
            {
                MessageBox.Show("Телефон должен начинаться с '+' и содержать только цифры.", "Ошибка");
                return false;
            }

            return true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _storage.SaveContacts(_contacts);
            base.OnFormClosing(e);
        }
    }
}
