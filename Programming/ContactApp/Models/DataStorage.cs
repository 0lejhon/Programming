using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactApp.Models
{
    /// <summary>
    /// Класс для загрузки и сохранения контактов в файл.
    /// Формат файла: одна строка = один контакт.
    /// Формат строки: "ФИО | дата | телефон | URL".
    /// </summary>
    public class DataStorage
    {
        private readonly string _filePath;

        /// <summary>
        /// Создает экземпляр хранилища.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        public DataStorage(string fileName)
        {
            string appDataPath = Application.StartupPath;

            Directory.CreateDirectory(appDataPath);

            _filePath = Path.Combine(appDataPath, fileName);
        }

        /// <summary>
        /// Загружает список контактов из файла.
        /// Если файла нет - возвращает пустой список.
        /// </summary>
        /// <returns></returns>
        public List<Contact> LoadContacts()
        {
            List<Contact> contacts = new List<Contact>();

            if (!File.Exists(_filePath))
                return contacts;

            foreach (string line in File.ReadAllLines(_filePath))
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 4)
                {
                    try
                    {
                        Contact contact = new Contact(
                                parts[0],
                                DateTime.Parse(parts[1]),
                                parts[2],
                                parts[3]
                                );
                        contacts.Add(contact);
                    }
                    catch { }
                }
            }
            return contacts;
        }

        /// <summary>
        /// Сохраняет списко контактов в файл.
        /// </summary>
        /// <param name="contacts"></param>
        public void SaveContacts(List<Contact> contacts)
        {
            List<string> lines = new List<string>();

            foreach (Contact c in contacts)
            {
                string line = $"{c.FullName} | {c.BirthDate:s} | {c.PhoneNumber} | {c.SocialUrl}";
                lines.Add(line);
            }

            File.WriteAllLines(_filePath, lines);
        }
    }
}
