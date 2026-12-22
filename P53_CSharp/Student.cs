using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace P53_CSharp
{
    public class StudentCard : IComparable
    {
        public string? Series { get; set; }

        public int Number { get; set; }

        public override string ToString()
        {
            return $"{Series} {Number}";
        }

        public int CompareTo(object? obj)
        {
            if (obj == null)
                return 1;
            if (obj is StudentCard other)
            { 
                int seriess = string.Compare(this.Series, other.Series, StringComparison.OrdinalIgnoreCase);
            if (seriess != 0)
            {
                return seriess;
            }
                return this.Number.CompareTo(other.Number);
            }
            throw new ArgumentException("не правильний тип");
        }
    }

    public class Student : IComparable
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public DateOnly BirthDay { get; set; }

        public StudentCard? StudentCard { get; set; }

        public int CompareTo(object? obj)
        {
            if (obj is Student && obj != null)
            {
                Student? s = obj! as Student;
                return $"{LastName}{FirstName}".CompareTo($"{s!.LastName}{s.FirstName}");
            }
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"{LastName,-10} {FirstName,-10} {BirthDay:d} {StudentCard}";
        }

    }


    class Group : IEnumerable
    {
        Student[] students;

        public Group()
        {
            students = new Student[]
            {
                new Student
                {
                    FirstName = "Вася", LastName = "Пупкін", BirthDay = new DateOnly(2000, 5, 15),
                    StudentCard = new StudentCard
                    {
                        Series = "AB", Number = 123456
                    }
                },
                new Student
                {
                    FirstName = "Віка", LastName = "Фролова", BirthDay = new DateOnly(2000, 5, 10),
                    StudentCard = new StudentCard
                    {
                        Series = "AB", Number = 123455
                    }
                },
                new Student
                {
                    FirstName = "Ольга", LastName = "Степанова", BirthDay = new DateOnly(2001, 5, 15),
                    StudentCard = new StudentCard
                    {
                        Series = "AC", Number = 123456
                    }
                },
                new Student
                {
                    FirstName = "Петро", LastName = "Амосов", BirthDay = new DateOnly(2001, 1, 1),
                    StudentCard = new StudentCard
                    {
                        Series = "AC", Number = 123455
                    }
                }

            };
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return students.GetEnumerator();
        }

        public void Sort()
        {
            Array.Sort(students);
        }

        public void Sort(IComparer comparer)
        {
            Array.Sort(students, comparer);
        }
    };

    class DateComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if(ReferenceEquals(x, y))
            {
                return 0;
            }

            if(x == null)
            {
                return -1;
            }
            if (y == null)
            {
                return 1;
            }

            if(x is Student s1 && y  is Student s2)
            {
                return s1.BirthDay.CompareTo(s2.BirthDay);
            }

            throw new ArgumentException("Помилка");
        }
    }

    class StudentCardComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if(ReferenceEquals(x, y))
            {
                return 0;
            }

            if(x is null)
            {
                return -1;
            }

            if(y is null)
            {
                return 1;
            }

            if(x is Student s1 && y is Student s2)
            {
                if (s1.StudentCard is null && s2.StudentCard is null)
                {
                    return 0;
                }
                if(s1.StudentCard is null)
                {
                    return -1;
                }
                if(s2.StudentCard is null)
                {
                    return 1;
                }

                return s1.StudentCard.CompareTo(s2.StudentCard);
            }
            throw new ArgumentException("Не правильний тип");
        }
    }
}
