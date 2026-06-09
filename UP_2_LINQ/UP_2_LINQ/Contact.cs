using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_2_LINQ
{
    //класс для контакта телефонной книги
    class Contact
    {
        //имя контакта
        public string Name { get; set; }
        //телефон контакта
        public string Phone { get; set; }
        //возвращает строковое представление контакта
        public override string ToString()
        {
            return $"{Name} — {Phone}";
        }
    }
}
