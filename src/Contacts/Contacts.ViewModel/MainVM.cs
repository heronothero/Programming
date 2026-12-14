using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contacts.Model;
using Contacts.Model.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace Contacts.ViewModel
{
    /// <summary>
    /// ViewModel главного окна приложения.
    /// Содержит состояние интерфейса и команды работы с контактами.
    /// </summary>
    public partial class MainVM : ObservableObject
    {
        private readonly ObservableCollection<Contact> _allContacts;
        private readonly ContactSerializer _serializer;
        private ContactSnapshot? _editSnapshot;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        private Contact? _selectedContact;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private Contact? _selectedListContact;

        /// <summary>
        /// Контакт, выбранный в списке. При выборе контакта отменяет незавершённое
        /// добавление или редактирование и переключает правую панель на выбранный объект.
        /// </summary>
        public Contact? SelectedListContact
        {
            get => _selectedListContact;
            set
            {
                if (ReferenceEquals(_selectedListContact, value))
                    return;

                // Выбор существующего контакта отменяет создание нового.
                if (value != null)
                {
                    if (IsEditing && SelectedContact != null && _editSnapshot != null)
                        _editSnapshot.Restore(SelectedContact);

                    IsAdding = false;
                    IsEditing = false;
                    _editSnapshot = null;
                }

                SetProperty(ref _selectedListContact, value);

                // При выборе существующего контакта показываем его.
                // При снятии выделения вне режима добавления/редактирования очищаем форму.
                if (value != null)
                    SelectedContact = value;
                else if (!IsAdding && !IsEditing)
                    SelectedContact = null;

                RefreshCommandStates();
            }
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddCommand))]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        private bool _isEditing;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddCommand))]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        private bool _isAdding;

        /// <summary>
        /// Коллекция, отображаемая в списке контактов.
        /// </summary>
        public ObservableCollection<Contact> Contacts { get; }

        /// <summary>
        /// Представление коллекции контактов с фильтрацией по строке поиска.
        /// </summary>
        public ICollectionView ContactsView { get; }

        /// <summary>
        /// Показывает, находится ли пользователь в режиме создания или редактирования.
        /// </summary>
        public bool IsApplyVisible => IsAdding || IsEditing;

        /// <summary>
        /// Запрещает редактирование полей вне режимов добавления и редактирования.
        /// </summary>
        public bool IsContactReadOnly => !IsAdding && !IsEditing;

        public MainVM()
        {
            _serializer = new ContactSerializer();
            _allContacts = new ObservableCollection<Contact>(_serializer.Load());
            Contacts = new ObservableCollection<Contact>(_allContacts);
            ContactsView = CollectionViewSource.GetDefaultView(Contacts);
            ContactsView.Filter = FilterContact;
        }

        /// <summary>
        /// Обрабатывает выбор контакта в списке. Используется представлением
        /// для гарантированной отмены незавершённого добавления/редактирования.
        /// </summary>
        public void SelectContactFromList(Contact? contact)
        {
            if (IsEditing && SelectedContact != null && _editSnapshot != null)
                _editSnapshot.Restore(SelectedContact);

            IsAdding = false;
            IsEditing = false;
            _editSnapshot = null;

            SelectedListContact = contact;
            SelectedContact = contact;
            RefreshCommandStates();
        }

        partial void OnSearchTextChanged(string value)
        {
            ContactsView.Refresh();

            // Если выбранный контакт скрыт фильтром, снимаем выделение.
            if (SelectedListContact != null && !MatchesSearch(SelectedListContact))
                SelectedListContact = null;
        }

        private bool FilterContact(object item)
        {
            return item is Contact contact && MatchesSearch(contact);
        }

        private bool MatchesSearch(Contact contact)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            string query = SearchText.Trim();
            return (contact.Name?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                || (contact.Phone?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                || (contact.Email?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        partial void OnSelectedContactChanged(Contact? oldValue, Contact? newValue)
        {
            if (oldValue != null)
                oldValue.PropertyChanged -= OnSelectedContactPropertyChanged;

            if (newValue != null)
                newValue.PropertyChanged += OnSelectedContactPropertyChanged;

            ApplyCommand.NotifyCanExecuteChanged();
        }

        partial void OnIsAddingChanged(bool value)
        {
            OnPropertyChanged(nameof(IsApplyVisible));
            OnPropertyChanged(nameof(IsContactReadOnly));
        }

        partial void OnIsEditingChanged(bool value)
        {
            OnPropertyChanged(nameof(IsApplyVisible));
            OnPropertyChanged(nameof(IsContactReadOnly));
        }

        private void OnSelectedContactPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            ApplyCommand.NotifyCanExecuteChanged();
        }

        private void RefreshCommandStates()
        {
            AddCommand.NotifyCanExecuteChanged();
            EditCommand.NotifyCanExecuteChanged();
            RemoveCommand.NotifyCanExecuteChanged();
            ApplyCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanAdd))]
        private void Add()
        {
            // Снимаем выделение и создаём отдельный черновик,
            // который ещё не входит в коллекцию контактов.
            IsEditing = false;
            _editSnapshot = null;
            SelectedListContact = null;
            SelectedContact = new Contact();
            IsAdding = true;
            RefreshCommandStates();
        }

        private bool CanAdd()
        {
            return !IsAdding && !IsEditing;
        }

        [RelayCommand(CanExecute = nameof(CanEdit))]
        private void Edit()
        {
            if (SelectedContact == null || SelectedListContact == null)
                return;

            _editSnapshot = new ContactSnapshot(SelectedContact);
            IsEditing = true;
            IsAdding = false;
        }

        private bool CanEdit()
        {
            return SelectedListContact != null && !IsAdding && !IsEditing;
        }

        [RelayCommand(CanExecute = nameof(CanRemove))]
        private void Remove()
        {
            if (SelectedListContact == null)
                return;

            int removedIndex = Contacts.IndexOf(SelectedListContact);
            Contact removedContact = SelectedListContact;

            _allContacts.Remove(removedContact);
            Contacts.Remove(removedContact);

            if (Contacts.Count == 0)
                SelectedListContact = null;
            else
                SelectedListContact = Contacts[Math.Min(removedIndex, Contacts.Count - 1)];

            _serializer.Save(_allContacts);
        }

        private bool CanRemove()
        {
            return SelectedListContact != null && !IsAdding && !IsEditing;
        }

        [RelayCommand(CanExecute = nameof(CanApply))]
        private void Apply()
        {
            if (SelectedContact == null)
                return;

            if (IsAdding)
            {
                Contact newContact = SelectedContact;
                _allContacts.Add(newContact);
                Contacts.Add(newContact);
                IsAdding = false;
                SelectedListContact = newContact;
            }
            else
            {
                IsEditing = false;
            }

            _editSnapshot = null;
            _serializer.Save(_allContacts);
            RefreshCommandStates();
        }

        private bool CanApply()
        {
            if (SelectedContact == null || (!IsAdding && !IsEditing))
                return false;

            var contact = (IDataErrorInfo)SelectedContact;
            return string.IsNullOrEmpty(contact[nameof(Contact.Name)])
                && string.IsNullOrEmpty(contact[nameof(Contact.Phone)])
                && string.IsNullOrEmpty(contact[nameof(Contact.Email)]);
        }

        /// <summary>
        /// Снимок значений для отмены незавершённого редактирования.
        /// </summary>
        private sealed class ContactSnapshot
        {
            private readonly string _name;
            private readonly string _phone;
            private readonly string _email;

            public ContactSnapshot(Contact contact)
            {
                _name = contact.Name;
                _phone = contact.Phone;
                _email = contact.Email;
            }

            public void Restore(Contact contact)
            {
                contact.Name = _name;
                contact.Phone = _phone;
                contact.Email = _email;
            }
        }
    }
}
