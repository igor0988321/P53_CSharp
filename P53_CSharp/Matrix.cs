using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public class Matrix
    {

        private double[,] data;

        public int Rows
        { 
            get {  return data.GetLength(0); }
        }

        public int Cols
        { 
            get { return data.GetLength(1); }
        }

        public double Max
        {
            get { return GetMax(); }
        }

        public double Min
        { 
            get { return GetMin(); }
        }

        public double this[int row, int col]
        {
            get { return data[row, col]; }
            set {  data[row, col] = value; }
        }

        public Matrix(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                rows = 1;
                cols = 1;
            }
            data = new double[rows, cols];
        }

        public Matrix(double[,] arr)
        {
            int r = arr.GetLength(0);
            int s = arr.GetLength(1);
            data = new double[r, s];

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < s; j++)
                {
                    data[i,j] = arr[i,j];
                }
            }

        }

        public void Input()
        {
            Console.WriteLine($"Ведіть елменти ({Rows}x{Cols})");
            for (int i = 0; i < Rows; i++)
            {
                for(int j = 0;j < Cols; j++)
                {
                    Console.WriteLine($"Елементи [{i}, {j}] ");
                    double.TryParse(Console.ReadLine(), out data[i,j]);
                }
            }
        }

        public void Input(int min, int max)
        {
            Random rnd = new Random();
            for (int i = 0; i < Rows; i++)
            {
                for(int j = 0; j < Cols; j++)
                {
                    data[i, j] = rnd.Next(min, max + 1);
                }
            }
        }

        public void Print()
        {
            Print(2);
        }

        public void Print(int d)
        {
            string m = "F" + d;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    Console.Write($"{data[i,j].ToString(m), 8}");
                }
                Console.WriteLine();
            }
        }

        


        public double GetMax()
        {
            double max = data[0, 0];
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    if (data[i, j] > max)
                    {
                        max = data[i, j];
                    }
                }
            }
            return max;
        }

        public double GetMin()
        {
            double min = data[0, 0];
            for(int i = 0;i < Rows; i++)
            {
                for(int j = 0; j < Cols; j++)
                {
                    if (data[i, j] < min)
                    {
                        min = data[i, j];
                    }
                }
            }
            return min;
        }
    }
}
