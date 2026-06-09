using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace UP_2_LINQ
{
    //статический класс для загрузки и сохранения контактов в CSV файл
    static class PhoneBookLoader
    {
        //загрузка контактов из CSV-файла в телефонную книгу
        public static void Load(PhoneBook phoneBook, string fileName)
        {
            //если книги нет или файл не найден ничего не происходит
            if (phoneBook == null)
            {
                return;
            }
            if (File.Exists(fileName) == false)
            {
                return;
            }
            //очищение книги перед загрузкой новых данных
            phoneBook.Clear();
            string[] lines = File.ReadAllLines(fileName);
            foreach (string line in lines)
            {
                //пропуск пустых строк
                if (line.Trim() == "")
                {
                    continue;
                }
                //разбитие строки по разделителю ";"
                string[] parts = line.Split(';');
                if (parts.Length < 2)
                {
                    continue;
                }
                string name = parts[0].Trim();
                string phone = parts[1].Trim();
                //добавление контактп в книгу
                phoneBook.Add(name, phone);
            }
        }
        //сохраняет контакты из телефонной книги в CSV файл
        public static void Save(PhoneBook phoneBook, string fileName)
        {
            if (phoneBook == null)
            {
                return;
            }
            List<Contact> all = phoneBook.GetAll();
            List<string> lines = new List<string>();
            foreach (Contact contact in all)
            {
                //формирует строку в формате имя;телефон
                string line = $"{contact.Name};{contact.Phone}";
                lines.Add(line);
            }
            //записывает все строки в файл
            File.WriteAllLines(fileName, lines);
        }
    }
}
