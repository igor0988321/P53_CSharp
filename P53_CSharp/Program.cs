using System.Text;
using System.Threading.Channels;
using System.Xml;

namespace P53_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "P53 C#";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();

            //25.12.2026

            WarOfWorlds game = new WarOfWorlds(5);
            game.StartGame();

            //22.12.2026


            //Group group = new Group();


            //foreach (Student item in group)
            //{
            //    Console.WriteLine(item);
            //}

            //group.Sort(new DateComparer());
            //group.Sort(new StudentCardComparer());

            //Console.WriteLine();
            //foreach (Student item in group)
            //{
            //    Console.WriteLine(item);
            //}

            //17.12.2026



            //Document[] documents = new Document[]
            //{
            //    new Report("Фінанси " , "Petrik"),
            //    new Invoice("idh", "Step", 1235m),
            //    new Invoice("idh", "", 8300m)
            //};

            //foreach(Document doc  in documents)
            //{
            //    try
            //    {
            //        doc.Print();
            //    }
            //    catch (InvalidData ex)
            //    {

            //        Console.WriteLine(ex.Message);
            //    }
            //}



            /////////////////////////////////////////////

            //List<Product> products = new List<Product>
            //{
            //    new Electronics("iphone", 2000m),
            //    new Electronics("samsung", 1000m),
            //    new Furniture("chair", 500),
            //    new Furniture("sofa", 5000)
            //};

            //foreach(var product in products)
            //{
            //    decimal discount = product.CalculateDiscount();
            //    decimal final = product.Price - discount;
            //    Console.WriteLine($"Товар {product.Name, -10} | Ціна {product.Price, 6} | Знижка {discount, 6} | До сплати {final, 6}");
            //}



            //////////////////////////////

            //Course c = new Course("C#", 40);
            //OnlineCourse oc = new OnlineCourse("C++", 60, "Step");

            //Console.WriteLine(c);
            //Console.WriteLine(oc);


            //15.12.2026



            //ReadingBooks List = new ReadingBooks();

            //List += new Books("jhfgf", 555);
            //List += new Books("lfmvnbvbbv", 32112555);
            //List += new Books("jmncbvcccvvcvcvccv", 098555);
            //List += new Books("aaaf", 55);


            //List.Print();

            //Console.WriteLine(List[0]);
            //Console.WriteLine(List["jhfgf"]);
            //Console.WriteLine(List["aa"]);


            //List -= new Books("jhfgf", 0);

            //List.Print();

            //10.11.2026


            //Console.WriteLine("Ведіть вираз ");
            //string input = Console.ReadLine();

            //try
            //{
            //    Expression exp = new Expression(input);
            //    bool res = exp.Eval();

            //    Console.WriteLine($"Результат {res.ToString().ToLower()}");
            //}
            //catch (FormatException ex)
            //{

            //    Console.WriteLine(ex.Message);
            //}
            //catch (Exception ex)
            //{

            //    Console.WriteLine(ex.Message);
            //}


            //08.12.2026

            //7

            //Matrix m = new Matrix(3, 4);

            //m.Input(1, 20);

            //m.Print();

            //Console.WriteLine(m.Max);

            //Console.WriteLine(m.Min);






            //03.12.2026

            //1

            //double[] A = new double[5];
            //double[,] B = new double[3, 4];
            //Random rand = new Random();

            //Console.WriteLine("Ведіть 5 елементів ");
            //for (int i = 0; i < A.Length; i++)
            //{
            //    A[i] = double.Parse(Console.ReadLine());
            //}

            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 4; j++)
            //    {
            //        B[i, j] = Math.Round(rand.NextDouble() * 20 - 10, 2);
            //    }
            //}

            //Console.WriteLine("Масив А" + string.Join(" ", A));

            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 4; j++)
            //    {
            //        Console.Write($"{B[i, j],8:F2}");
            //    }
            //    Console.WriteLine();
            //}


            //double max = A[0];
            //double min = A[0];
            //double sum = 0;
            //double prod = 0;
            //double sumEven = 0;
            //double sumOdd = 0;

            //foreach (double val in A)
            //{
            //    if (val > max)
            //    {
            //        max = val;
            //    }
            //    if (val < min)
            //    {
            //        min = val;
            //    }
            //    sum += val;
            //    prod *= val;
            //    if (val % 2 == 0)
            //    {
            //        sumEven += val;
            //    }
            //}

            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 4; j++)
            //    {
            //        double val = B[i, j];
            //        if (val > max)
            //        {
            //            max = val;
            //        }
            //        if (val < min)
            //        {
            //            min = val;
            //        }
            //        sum += val;
            //        prod += val;
            //        if (j % 2 == 0)
            //        {
            //            sumOdd += val;
            //        }
            //    }

            //    Console.WriteLine($"\nЗагальний максимум: {max}");
            //    Console.WriteLine($"Загальний мінімум: {min}");
            //    Console.WriteLine($"Загальна сума: {sum:F2}");
            //    Console.WriteLine($"Загальний добуток: {prod:F2}");
            //    Console.WriteLine($"Сума парних елементів A: {sumEven}");
            //    Console.WriteLine($"Сума елементів непарних стовпців B: {sumOdd:F2}");

            //3

            //Console.WriteLine("Ведіть рядок ");
            //string input = Console.ReadLine();

            //Console.WriteLine("Ведіть ключ зсуву ");
            //int key = int.Parse(Console.ReadLine());

            //char[] buff = input.ToCharArray();

            //for (int i = 0; i < buff.Length; i++)
            //{
            //    char let = buff[i];
            //    if (char.IsLetter(let))
            //    {
            //        char set = char.IsUpper(let) ? 'A' : 'a';
            //        buff[i] = (char)(((let - set + key) % 26 + 26) % 26 + set);
            //    }
            //}

            //string encrypt = new string(buff);

            //char[] debuff = encrypt.ToCharArray();

            //for(int i = 0;i < debuff.Length;i++)
            //{
            //    char let = debuff[i];
            //    if(char.IsLetter(let))
            //    {
            //        char set = char.IsUpper(let) ? 'A' : 'a';
            //        debuff[i] = (char)(((let - set - key) % 26 + 26) % 26 + set);
            //    }
            //}

            //string decrypt = new string(debuff);

            //Console.WriteLine($"Зашифрований текст: {encrypt}");
            //Console.WriteLine($"Розшифрований текст: {decrypt}");

            //5

            //Console.Write("Ведіть вираз ");
            //string text = Console.ReadLine().Replace(" ", "");

            //text = text.Replace("+", " + ").Replace("-", " - ");

            //string[] tok = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            //int res = 0;
            //int sign = 1;

            //foreach (string s in tok)
            //{
            //    if (s == "+")
            //    {
            //        sign = 1;
            //    }
            //    else if (s == "-")
            //    {
            //        sign = -1;
            //    }
            //    else
            //    {
            //        res += sign * int.Parse(s);
            //    }
            //}

            //Console.WriteLine($"Результат {res}");


            //6

            //Console.WriteLine("Веідть текст ");
            //string text = Console.ReadLine();

            //char[] chars = text.ToCharArray();
            //bool newSent = true;

            //for (int i = 0; i < chars.Length; i++)
            //{
            //    if (newSent && char.IsLetter(chars[i]))
            //    {
            //        chars[i] = char.ToUpper(chars[i]);
            //        newSent = false;
            //    }
            //    else if (chars[i] == '.' || chars[i] == '!' || chars[i] == '?')
            //    {
            //        newSent = true;
            //    }
            //}

            //Console.WriteLine("Результат");
            //Console.WriteLine(new string(chars));


            //7

            //            string text = @"To be, or not to be, that is the question,
            //Whether 'tis nobler in the mind to suffer
            //The slings and arrows of outrageous fortune,
            //Or to take arms against a sea of troubles,
            //And by opposing end them? To die: to sleep;
            //No more; and by a sleep to say we end
            //The heart-ache and the thousand natural shocks
            //That flesh is heir to, 'tis a consummation
            //Devoutly to be wish'd. To die, to sleep";
            //            string word = "die";
            //            int count = 0;

            //            char[] sep = { ' ', ',', '.', ':', ';', '!', '?', '\n', '\r' };
            //            string[] words = text.Split(sep, StringSplitOptions.RemoveEmptyEntries);

            //            string star = new string('*', word.Length);

            //            string res = text;

            //            foreach (string wor in words)
            //            {
            //                if(wor.Equals(word, StringComparison.OrdinalIgnoreCase))
            //                {
            //                    count++;
            //                    res = res.Replace(wor, star);
            //                }
            //            }

            //            Console.WriteLine("Результат:" + res);
            //            Console.WriteLine($"\nСтатистика:\n{count} заміни слова {word}.");


            //02.12.2026


            //int[] arr1 = new int[] { 1, 2, 3, 4, 5 };
            //int[] arr2 = { 1, 2, 3, 4, 5 };

            //Console.WriteLine(String.Join(", ", arr1));


            //arr1[2] = 99;
            //Console.WriteLine(arr1[2]);

            //object[] arr4 = { 12, 12.34, "mama", true };

            //for (int i = 0; i < arr1.Length; i++)
            //{
            //    arr1[i] *= 2;
            //    Console.Write(arr1[i] + " ");
            //}
            //Console.WriteLine();

            //foreach (int item in arr1)
            //{
            //    //item *= 2;
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();


            //int[,] arr4 = new int[,] { { 1, 2, 3 }, { 4, 5, 6 } };
            //Console.WriteLine(arr4.Rank);
            //Console.WriteLine(arr4.GetLength(0));
            //Console.WriteLine(arr4.GetLength(1));

            //for (int i = 0; i < arr4.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr4.GetLength(1); j++)
            //    {
            //        Console.Write(arr4[i,j] + " ");
            //    }
            //    Console.WriteLine();
            //}



            //int[][] arr5 = new int[3][];
            //arr5[0] = new int[] { 1, 2, 3 };
            //arr5[1] = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            //arr5[2] = new int[] { 1, 2 };

            //for (int i = 0; i < arr5.GetLength(0); i++)
            //{
            //    //foreach (var item in arr5[i])
            //    //{
            //    //    Console.Write(item + " ");
            //    //}

            //    for (int j = 0; j < arr5[i].GetLength(0); j++)
            //    {
            //        Console.Write(arr5[i][j] + " ");
            //    }


            //    Console.WriteLine();
            //}


            //Random rnd = new Random();
            //int[] arr = new int[10];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = rnd.Next(10);
            //}
            //foreach (var item in arr)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            //var s = arr.Distinct().ToArray().Length;
            //Console.WriteLine(s);


            //Розробіть додаток, який знаходитиме мінімальне та максимальне значення у двовимірному масиві.
            //int[,] arr = new int[,] { { 1, 2, 3 }, { 4, -10, 6 }, { 7, 8, 9 } };
            //int m = Int32.MaxValue;
            //foreach (var item in arr)
            //{
            //    m = item < m ? item : m;
            //}

            //Console.WriteLine(m);
            //Console.WriteLine(arr.Length);


            // string s = "mama . . . . papa baba";
            //Console.WriteLine(s.PadLeft(10, '.'));
            //Console.WriteLine(s.PadRight(10, '.'));
            //Console.WriteLine($"{s:10}");
            //Console.WriteLine($"{s:-10}");
            //var t = s.Split("!?,. ", StringSplitOptions.RemoveEmptyEntries);
            //foreach (var item in t)
            //{
            //    Console.WriteLine(item);
            //}

            //s += " mama";
            //Console.WriteLine(s);

            //01.12.2026

            //            Завдання 1
            //Користувач вводить із клавіатури число в діапазоні від 1 до 100.Якщо число кратне 3(ділиться на 3 без залишку)
            //потрібно вивести слово Fizz. Якщо число кратне 5 потрібно вивести слово Buzz. Якщо число кратне 3 і 5 потрібно
            //вивести Fizz Buzz. Якщо число не кратне не 3 і 5 потрібно вивести саме число.
            //Якщо користувач ввів значення не в діапазоні від 1 до 100 потрібно вивести повідомлення про помилку.

            //Console.Write("Ведіть число від 1до 100: ");
            //int num = int.Parse(Console.ReadLine());

            //if (num < 1 || num > 100)
            //{
            //    Console.WriteLine("Помилка число повинно бути в діапазоні ід 1 до 100 ");

            //}
            //else if (num % 3 == 0 && num % 5 == 0)
            //{
            //    Console.WriteLine("Fizz Buzz");
            //}
            //else if (num % 3 == 0)
            //{
            //    Console.WriteLine("Fizz");
            //}
            //else if (num % 5 == 0)
            //{
            //    Console.WriteLine("Buzz");
            //}
            //else
            //{
            //    Console.WriteLine(num);
            //}


            //Завдання 2
            //Користувач вводить із клавіатури два числа. 
            //    Перше число — це значення, друге число відсоток, який необхідно порахувати. 
            //    Наприклад, ми ввели з клавіатури 90 і 10.Потрібно вивести на екран 10 відсотків від 90.Результат: 9.

            //Console.Write("Ведіть значення ");
            //double val = double.Parse(Console.ReadLine());

            //Console.Write("Ведіть відсоток ");
            //double per = double.Parse(Console.ReadLine());

            //double res = (val * per) / 100;
            //Console.WriteLine($"Result {res}");

            //Завдання 3
            //Користувач вводить із клавіатури чотири цифри. 
            //    Необхідно створити число, що містить ці цифри. 
            //    Наприклад, якщо з клавіатури введено 1, 5, 7, 8, тоді потрібно сформувати число 1578.


            //Console.Write("Ведіть першу цифру: ");
            //int d1 = int.Parse(Console.ReadLine());

            //Console.Write("Ведіть другу цифру: ");
            //int d2 = int.Parse(Console.ReadLine());

            //Console.Write("Ведіть третю цифру: ");
            //int d3 = int.Parse(Console.ReadLine());

            //Console.Write("Ведіть четверту цифру: ");
            //int d4 = int.Parse(Console.ReadLine());

            //int num = d1 * 1000 + d2 * 100 + d3 * 10 + d4;
            //Console.WriteLine($"Число {num}");


            //Завдання 5
            //Користувач вводить із клавіатури дату.Додаток має відобразити назву сезону і дня тижня.
            //    Наприклад, якщо введено 22.12.2021, додаток має відобразити Winter Wednesday.

            //Console.Write("Ведіть дату ");
            //DateTime date = DateTime.Parse(Console.ReadLine());

            //string season;
            //int month = date.Month;

            //if (month == 12 || month == 1 || month == 2)
            //    season = "Winter";
            //else if (month >= 3 && month <= 5)
            //    season = "Spring";
            //else if (month >= 6 && month <= 8)
            //    season = "Summer";
            //else
            //    season = "Autumn";

            //Console.WriteLine($"{season} {date.DayOfWeek}");


            //Завдання 6
            //Користувач вводить із клавіатури показання температури. 
            //    Залежно від вибору користувача програма переводить температуру з Фаренгейта в Цельсій або навпаки.


            //Console.WriteLine("ВЕдіть температуру ");
            //double temp = double.Parse(Console.ReadLine());

            //Console.WriteLine("1 - З Фаренгейта в Цельсій");
            //Console.WriteLine("2 - З Цельсія у Фаренгейт");

            //int choice = int.Parse(Console.ReadLine());

            //if (choice == 1)
            //{
            //    double cel = (temp - 32) * 5.0 / 9.0;
            //    Console.WriteLine($"В Цельсіях {cel}");
            //}
            //else if (choice == 2)
            //{
            //    double far = (temp * 9.0 / 5.0) + 32;
            //    Console.WriteLine($"в Френгейтах {far}");
            //}
            //else { Console.WriteLine("Невірний вибір"); }

            //Завдання 7
            //Користувач вводить з клавіатури два числа.
            //    Потрібно показати всі парні числа у вказаному діапазоні. Якщо межі діапазону вказані 
            //    неправильно, потрібно провести нормалізацію меж. Наприклад, користувач ввів 20 і 11, потрібна 
            //    нормалізація, після якої початок діапазону стане дорівнювати 11, а кінець 20.


            //Console.Write("Ведіть перше число: ");
            //int start = int.Parse(Console.ReadLine());

            //Console.Write("Ведіть друге число : ");
            //int end = int.Parse(Console.ReadLine());

            //if(start > end)
            //{
            //    int temp = start;
            //    start = end;
            //    end = temp;
            //}

            //Console.WriteLine($"");
            //Console.WriteLine($"Парні числа від {start} до {end} ");
            //for ( int i = start; i <= end; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i + " ");
            //    }
            //    Console.WriteLine();
            //}

            //Завдання 8
            //Користувач вводить число.Програма повинна визначити, чи є це число числом Армстронга
            //    (число Армстронга — це таке число, що дорівнює сумі своїх цифр, піднесених до степеня, що дорівнює кількості цих цифр).
            //    Наприклад, число 153 є числом Армстронга, оскільки 1 ^ 3 + 5 ^ 3 + 3 ^ 3 = 153.\

            //Console.Write("Ведіть число ");
            //int num = int.Parse(Console.ReadLine());

            //int org = num;
            //int count = num.ToString().Length;
            //int sum = 0;

            //while (num > 0)
            //{
            //    int digit = num % 10;
            //    sum += (int)Math.Pow(digit, count);
            //    num /= 10;
            //}

            //if (sum == org)
            //{
            //    Console.WriteLine($"{org} є числом Армстронга");
            //}
            //else
            //{
            //    Console.WriteLine($"{org} не є числом Армстронга");
            //}


            //    Завдання 9
            //Користувач вводить число.Програма повинна визначити, чи є це число досконалим. 
            //        Досконале число — це число, яке дорівнює сумі всіх своїх дільників, крім самого себе(наприклад, 28 = 1 + 2 + 4 + 7 + 14).


            //Console.Write("Ведіть число ");
            //int num = int.Parse(Console.ReadLine());

            //if(num <= 1)
            //{
            //    Console.WriteLine($"{num} не є досконалим числом");
            //    return;
            //}

            //int sum = 0;

            //for( int i = 1; i <= num / 2; i++)
            //{
            //    if(num % i == 0)
            //    {
            //        sum += i;
            //    }
            //}

            //if(sum == num)
            //{
            //    Console.WriteLine($"{num}  є досконалим числом");
            //}
            //else
            //{
            //    Console.WriteLine($"{num} не є досконалим числом");
            //}

            ////////////////////////////////////////////////////////////////////////////////////
            ///01.12.2026
            ///
            //int a = 2;
            //Int32 b = 3;

            //Console.WriteLine(DateTime.IsLeapYear(2024));
            //DateTime t = DateTime.Now;
            //Console.WriteLine(t.ToLocalTime());
            //Console.WriteLine(t.ToLongDateString());
            //Console.WriteLine(t.ToLongTimeString());
            //Console.WriteLine(t.ToShortDateString());
            //Console.WriteLine(t.ToShortTimeString());
            //Console.WriteLine(t.ToUniversalTime());

            //Guid guid = Guid.NewGuid();
            //Console.WriteLine(guid);

            //var a = Convert.ToInt32(Console.ReadLine());
            //var b = Int32.Parse(Console.ReadLine());
            //Console.WriteLine(a + b);

            //int? c = null;
            //string? s = null;

            //int a = 10;
            //string s = "mama";
            //Console.WriteLine($"w eiwoei {a} lk;slfkds {s} opoi");

            //Console.WriteLine(@"lorem werqerwewer 
            //erg ewrg werg ewrg
            //werg ewrg ewrg ewrg
            //wer gewrg ewrg ewrg wer g
            //werg ewr gewrg ewrg
            //wer gwerg wer g
            //e gerg ewrgergge rgwrgerg");

            //float t = 1.25f;
            //double d = t;

            //int @int = 8;

            //float f = 1.34f;
            //f++;

            //int a = 5;
            //if(a == 5 && a == 3 || 4 == 9)
            //{
            //    Console.WriteLine(a);
            //}
            //else
            //{
            //    Console.WriteLine(0);
            //}

            //switch (f)
            //{
            //    case 2.34f:
            //        Console.WriteLine("1.34444");
            //        break;
            //    default:
            //        break;
            //}


            //string s = a switch
            //{
            //    1 => "lalala",
            //    2 => "blalbla",
            //    3 => "lolollo",
            //    _ => "default"
            //};


            //int b = a > 0 ? 22 : 55;


            //for (int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine("mama");
            //}


            //int a = 9;
            //while(a == 0)
            //{

            //}

            //do
            //{

            //} while (a == 9);


            //int t = 5;
            //double[] nums = new double[t];
            //for (int i = 0; i < t; i++)
            //{
            //    nums[i] = double.Parse(Console.ReadLine());
            //}
            //double sum = nums[0], prod = nums[0], min = nums[0], max = nums[0];

            //var s = nums.Sum();
            //var mi = nums.Min();
            //var ma = nums.Max();



            //for (int i = 1; i < t; i++)
            //{
            //    sum += nums[i];
            //    prod *= nums[i];
            //    if (nums[i] > max)
            //    {
            //        max = nums[i];
            //    }
            //    else if (nums[i] < min)
            //    {
            //        min = nums[i];
            //    }
            //}
            //Console.WriteLine($"Sum: {sum}\nProd: {prod}\nMin: {min}\nMax: {max}");


            //int a = int.Parse(Console.ReadLine());
            //int b = int.Parse(Console.ReadLine());
            //for (int i = a; i <= b; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //    Console.Write("\n");
            //}


            Console.Read();
            }
        }
    }

