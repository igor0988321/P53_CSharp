using System.Text;

namespace P53_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "P53 C#";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Blue;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();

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


            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            for (int i = a; i <= b; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("\n");
            }


            Console.Read();
        }
    }
}
