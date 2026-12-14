using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace Contacts.Model.Services
{
    /// <summary>
    /// Сохраняет и загружает коллекцию контактов в формате JSON.
    /// </summary>
    public class ContactSerializer
    {
        /// <summary>
        /// Путь к файлу с контактами.
        /// </summary>
        public string FilePath { get; set; }

        public ContactSerializer()
        {
            FilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Contacts",
                "contacts.json");
        }

        /// <summary>
        /// Сохраняет контакты в JSON-файл.
        /// </summary>
        public void Save(IReadOnlyCollection<Contact> contacts)
        {
            if (contacts == null)
                throw new ArgumentNullException(nameof(contacts));

            string? directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = JsonConvert.SerializeObject(
                contacts,
                Formatting.Indented);

            File.WriteAllText(FilePath, json);
        }

        /// <summary>
        /// Загружает контакты из JSON-файла.
        /// Если файл отсутствует или пуст, возвращает пустой список.
        /// </summary>
        public List<Contact> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Contact>();

            string json = File.ReadAllText(FilePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Contact>();

            return JsonConvert.DeserializeObject<List<Contact>>(json)
                   ?? new List<Contact>();
        }
    }
}
