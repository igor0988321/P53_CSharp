using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public class InvalidData : Exception
    {
        public InvalidData(string mes) : base(mes) 
        {
        
        }
    }
    public abstract class Document
    {
        public string Title { get; set; }

        protected Document(string title)
        {
            Title = title;
        }

        public abstract void Print();
    }

    public class Report : Document
    {
        public string Name { get; set; }

        public Report(string title, string name) : base(title) 
        {
            Name = name;
        }

        public override void Print()
        {
            Console.WriteLine($"Звіт {Title}, Автор {Name}");
        }
    }

    public class Invoice : Document
    {
        public string CName { get; set; }
        public decimal CAmount { get; set; }

        public Invoice(string title, string cname, decimal camount) : base(title) 
        {
            CName = cname;
            CAmount = camount;
        }

        public override void Print()
        {
            if(string.IsNullOrWhiteSpace(Title))
            {
                throw new InvalidData("Не вказано назву");
            }

            if(string.IsNullOrWhiteSpace(CName))
            {
                throw new InvalidData($"У рахунку {Title} не вказано ім*я");
            }

            Console.WriteLine($"Рахунок Назва {Title}, Клієнт {CName}, Сумма {CAmount}");
        }
    }
}
