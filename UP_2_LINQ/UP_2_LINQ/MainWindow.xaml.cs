using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace UP_2_LINQ
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //телефонная книга экземпляр
        private PhoneBook phoneBook = new PhoneBook();
        public MainWindow()
        {
            InitializeComponent();
            RefreshList();
        }
        //обновляет список контактов в окне
        private void RefreshList()
        {
            ContactsList.Items.Clear();
            List<Contact> all = phoneBook.GetAll();
            foreach (Contact contact in all)
            {
                ContactsList.Items.Add(contact);
            }
            StatusText.Text = $"Контактов: {phoneBook.Count()}";
        }
        //обработчик выбора контакта в списке
        private void ContactsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ContactsList.SelectedItem == null)
            {
                return;
            }
            Contact selected = (Contact)ContactsList.SelectedItem;
            NameBox.Text = selected.Name;
            PhoneBox.Text = selected.Phone;
        }
        private void MenuShowAll_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            RefreshList();
        }
        private void MenuAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text;
            string phone = PhoneBox.Text;
            string error = phoneBook.Add(name, phone);
            if (error != "")
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NameBox.Text = "";
            PhoneBox.Text = "";
            RefreshList();
        }
        private void MenuRemove_Click(object sender, RoutedEventArgs e)
        {
            if (ContactsList.SelectedItem == null)
            {
                MessageBox.Show("Выберите контакт для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            Contact selected = (Contact)ContactsList.SelectedItem;
            string error = phoneBook.Remove(selected);
            if (error != "")
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            RefreshList();
        }
        private void MenuFind_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text;
            if (query.Trim() == "")
            {
                MessageBox.Show("Введите текст для поиска", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            ContactsList.Items.Clear();
            List<Contact> found = phoneBook.FindByName(query);
            foreach (Contact contact in found)
            {
                ContactsList.Items.Add(contact);
            }

            StatusText.Text = $"Найдено: {found.Count}";
        }
        private void MenuResetFind_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            RefreshList();
        }
        private void MenuLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV-файлы (*.csv) | *.csv | Все файлы (*.*) | *.*";
            bool chosen = dialog.ShowDialog() == true;
            if (chosen == false)
            {
                return;
            }
            if (File.Exists(dialog.FileName) == false)
            {
                MessageBox.Show("Файл не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            //загрузка контактов из файла
            PhoneBookLoader.Load(phoneBook, dialog.FileName);
            RefreshList();
            StatusText.Text = $"Загружено контактов: {phoneBook.Count()}";
        }
        private void MenuSave_Click(object sender, RoutedEventArgs e)
        {
            if (phoneBook.Count() == 0)
            {
                MessageBox.Show("Книга пуста, сохранять нечего", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV-файлы (*.csv) | *.csv | Все файлы (*.*) | *.*";
            bool chosen = dialog.ShowDialog() == true;
            if (chosen == false)
            {
                return;
            }
            //сохранение контактов в файл
            PhoneBookLoader.Save(phoneBook, dialog.FileName);
            StatusText.Text = "Файл сохранён.";
        }
        private void MenuClear_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show("Очистить всю телефонную книгу", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }
            phoneBook.Clear();
            RefreshList();
        }
        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
