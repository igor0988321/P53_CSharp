using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public class Books
    {
        public string Title { get; set; }
        public int Pages { get; set; }

        public Books(string title, int pages)
        {
            Title = title;
            Pages = pages;
        }


        public static bool operator ==(Books left, Books right)
        {
            if (ReferenceEquals(left, right)) 
                return true;
            if (left is null || right is null) 
                return false;

            return string.Equals(left.Title, right.Title, StringComparison.OrdinalIgnoreCase);
        }

        public static bool operator !=(Books left, Books right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"<<{Title}>> {Pages}";
        }

    }



    public class ReadingBooks
    {
        private List<Books> book = new List<Books>();

        public int Count => book.Count;

        public int TotalPages
        { 
            get
            {
                int count = 0;
                foreach(var books in book)
                {
                    count += books.Pages;
                }
                return count;
            }
        }

        public Books this[int index]
        {
            get
            {
                if(index < 0 || index >= book.Count)
                {
                    throw new IndexOutOfRangeException("книги з таким індексом немає");
                }
                return book[index];
            }


            set
            {
                if(index < 0 || index >= book.Count)
                {
                    throw new IndexOutOfRangeException("Книги з таким індексом немає");
                }
                book[index] = value;
            }
        }


        public bool this[string title]
        { 
            get
            {
                return Contains(new Books(title, 0));
            }
        }


        public bool Contains(Books book)
        {
            foreach(var b in this.book)
            {
                if(b == book)
                {
                    return true;
                }
            }
            return false;
        }


        public static ReadingBooks operator +(ReadingBooks list, Books book)
        {
            if (!list.Contains(book))
            {
                list.book.Add(book);
                Console.WriteLine($"+ додано: {book}");
            }
            else
            {
                Console.WriteLine($"Книга {book.Title} вже є у списку");
            }
            return list;
        }


        public static ReadingBooks operator -(ReadingBooks list, Books books)
        {
            for(int i = 0; i < list.book.Count; i++)
            {
                if (list.book[i] == books)
                {
                    Console.WriteLine($"- Видалено {list.book[i]}");
                    list.book.RemoveAt(i);
                    return list;
                }
            }
            Console.WriteLine($" Книгу {books.Title} не знайдено у списку");
            return list;
        }


        public void Print()
        {
            Console.WriteLine("Список ");
            if(book.Count == 0)
            {
                Console.WriteLine("Список порожній");
            }
            else
            {
                for (int i = 0; i < book.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {book[i]}");
                }
                Console.WriteLine($"Всього книг {Count}, Всього сторінок {TotalPages}");
            }
            Console.WriteLine("-----------------------------------------");
        }

    }

}
