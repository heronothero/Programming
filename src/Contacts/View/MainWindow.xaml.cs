using Contacts.ViewModel;
using System.Windows;
using Contacts.Model;
using System.Windows.Controls;

namespace View
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainVM();
        }

        private void ContactsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainVM viewModel &&
                sender is ListBox listBox &&
                listBox.SelectedItem is Contact selectedContact)
            {
                viewModel.SelectContactFromList(selectedContact);
            }
        }
    }
}
