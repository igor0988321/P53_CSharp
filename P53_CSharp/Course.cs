using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public class Course
    {
        public string name { get; set;  }
        public int date { get; set; }

        public Course(string name, int date)
        {
            this.name = name;
            this.date = date;
        }

        public override string ToString()
        {
            return $"Курс {name}, Тривалість {date}";
        }
    }

    public class OnlineCourse : Course
    {
        public string form { get; set; }

        public OnlineCourse(string name, int date, string form) : base(name, date) 
        {
            this.form = form;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Платформаа {form}";
        }
    }
}
