using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Contacts.Model
{
    /// <summary>
    /// Контакт с проверкой вводимых данных и уведомлением об изменениях.
    /// </summary>
    public partial class Contact : ObservableObject, System.ComponentModel.IDataErrorInfo
    {
        private static readonly Regex PhoneRegex = new Regex(
            @"^[0-9+\-() ]*$",
            RegexOptions.Compiled);

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _phone = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        /// <summary>
        /// Общая ошибка объекта. Подробные ошибки возвращаются индексатором.
        /// </summary>
        public string Error => string.Empty;

        /// <summary>
        /// Возвращает сообщение об ошибке для указанного свойства.
        /// </summary>
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Name):
                        if (Name == null || Name.Length > 100)
                            return "Имя должно содержать не более 100 символов.";
                        break;

                    case nameof(Phone):
                        if (Phone == null || Phone.Length > 100)
                            return "Номер телефона должен содержать не более 100 символов.";
                        if (!PhoneRegex.IsMatch(Phone))
                            return "Допустимы только цифры и символы + - ( ) и пробел.";
                        break;

                    case nameof(Email):
                        if (Email == null || Email.Length > 100)
                            return "Email должен содержать не более 100 символов.";
                        if (!Email.Contains("@"))
                            return "Email должен содержать символ @.";
                        break;
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// Создаёт пустой контакт.
        /// </summary>
        public Contact()
        {
        }

        /// <summary>
        /// Создаёт контакт с указанными данными.
        /// </summary>
        public Contact(string name, string phone, string email)
        {
            Name = name;
            Phone = phone;
            Email = email;
        }
    }
}
