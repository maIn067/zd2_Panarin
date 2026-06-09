using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace UP_2_LINQ
{
    //класс телефонной книги с методами управления контактами
    class PhoneBook
    {
        //список всех контактов книги
        private List<Contact> contacts = new List<Contact>();
        //возвращает все контакты, отсортированные по имени
        public List<Contact> GetAll()
        {
            return contacts.OrderBy(c => c.Name).ToList();
        }
        //возвращает количество контактов в книге
        public int Count()
        {
            return contacts.Count;
        }
        //проверяет корректность данных контакта
        public static string ValidateContact(string name, string phone)
        {
            //проверка имени на пустоту
            if (name == null || name.Trim() == "")
            {
                return "Имя не может быть пустым";
            }
            //уборка лишних пробелов в начале и конце
            name = name.Trim();

            //имя должно быть от 2 до 30 символов
            if (name.Length < 2 || name.Length > 30)
            {
                return "имя должно быть от 2 до 30 символов";
            }

            //проверка каждого символа в имени
            foreach(char c in name)
            {
                //разрешаются буквы пробел и дефис
                bool isLetter = char.IsLetter(c);
                bool isSpace = c == ' ';
                bool isDash = c == '-';

                //если не пробел не буква и не пробел - ошибка
                if (isLetter == false && isSpace == false && isDash == false)
                {
                    return "Имя может содержать только буквы пробел и дефис";
                }
            }
            //проверка телефона на пустоту
            if (phone == null || phone.Trim() == "")
            {
                return "телефон не сожет быть пустым";
            }
            //уборка лишних пробелов
            phone = phone.Trim();
            //подсчет кол-ва символов и проверка
            int digitCount = 0;
            foreach(char c in phone)
            {
                //цифра => счетчик увеличивается
                if (char.IsDigit(c))
                {
                    digitCount = digitCount + 1;
                    continue;
                }
                //разрешается плюс минус скобки и пробел
                bool isPlus = c == '+';
                bool isDash = c == '-';
                bool OP = c == '(';
                bool CL = c == ')';
                bool isSpace = c == ' ';

                //если символ из запрещенных - ошибка
                if (isPlus == false && isDash == false && OP == false && CL == false && isSpace == false)
                {
                    return "телефон может содержать только цифры , +, -, скобки и пробелы";
                }
            }
            //в телефоне м.б от 7 до 15 цифр
            if (digitCount < 7 || digitCount > 15)
            {
                return "Телефон может содержать от 7 до 15 символов";
            }

            return "";
        }
        //добавляет контакт по готовому объекту Contact
        public string Add(Contact contact)
        {
            if (contact == null)
            {
                return "Контакт не может быть пустым";
            }
            string error = ValidateContact(contact.Name, contact.Phone);
            if (error != "")
            {
                return error;
            }
            bool exists = contacts.Any(c => c.Name == contact.Name);
            if (exists)
            {
                return $"Контакт с именем «{contact.Name}» уже существует";
            }
            contacts.Add(contact);
            return "";
        }
        //перегрузка добавляет контакт по имени и телефону
        public string Add(string name, string phone)
        {
            Contact contact = new Contact();
            contact.Name = name;
            contact.Phone = phone;
            return Add(contact);
        }
        //удаляет контакт по готовому объекту Contact
        public string Remove(Contact contact)
        {
            if (contact == null)
            {
                return "Контакт не может быть пустым";
            }
            return Remove(contact.Name);
        }
        //перегрузка удаляет контакт по имени
        public string Remove(string name)
        {
            if (name == null || name.Trim() == "")
            {
                return "Имя не может быть пустым";
            }
            Contact found = contacts.FirstOrDefault(c => c.Name == name);
            if (found == null)
            {
                return $"Контакт с именем «{name}» не найден";
            }
            contacts.Remove(found);
            return "";
        }
        //ищет контакты по части имени без учёта регистра
        public List<Contact> FindByName(string query)
        {
            if (query == null || query.Trim() == "")
            {
                return new List<Contact>();
            }
            string lower = query.ToLower();
            return contacts.Where(c => c.Name.ToLower().Contains(lower)).OrderBy(c => c.Name).ToList();
        }
        //удаляет все контакты из книги
        public void Clear()
        {
            contacts.Clear();
        }
    }
}
