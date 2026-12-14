using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1block_2lab_1sem_2year
{
    public partial class MyMatrix
    {
        private double[,] nums;
        
        public MyMatrix(double[,] arr)
        {
            if (arr == null || arr.GetLength(0) == 0 || arr.GetLength(1) == 0)
                throw new ArgumentException("Порожній масив");
            nums = (double[,])arr.Clone();
        }

        public MyMatrix(double[][] arr)
        {
            if (arr == null || arr.Length == 0 || arr[0] == null || arr[0].Length == 0)
                throw new ArgumentException("Порожній масив");

            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == null || arr[i].Length != arr[0].Length)
                    throw new ArgumentException("Переданий масив не є фактично прямокутним");

            double[,] twodim =new double[arr.Length, arr[0].Length];
            for (int i = 0;i < twodim.GetLength(0); i++)
                for (int j = 0; j < twodim.GetLength(1); j++)
                    twodim[i,j] = arr[i][j];

            nums = twodim;
        }
        public MyMatrix(string[] arr)
        {
            if (arr == null || arr.Length == 0)
                throw new ArgumentException("Порожній масив рядків");

            string[][] parts = new string[arr.Length][];
            for (int i = 0; i < arr.Length; i++)
                parts[i] = arr[i].Replace('\t', ' ').Replace('\r', ' ')
                                 .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int n = parts[0].Length;
            if (n == 0)
                throw new ArgumentException("Порожній рядок матриці");
            for (int i = 0; i < parts.Length; i++)
                if (parts[i].Length != n)
                    throw new ArgumentException("Переданий масив не є фактично прямокутним");

            double[,] twodim = new double[arr.Length, n];
            for (int i = 0; i < arr.Length; i++)
                for (int j = 0; j < n; j++)
                    twodim[i, j] = double.Parse(parts[i][j], CultureInfo.InvariantCulture);

            nums = twodim;
        }

        public MyMatrix(string arr):this (arr.Split("\n", StringSplitOptions.RemoveEmptyEntries))
        {
        }
        public MyMatrix(MyMatrix copy) 
        {
            nums = (double[,])copy.nums.Clone();
        }
        public int Height { get { return this.nums.GetLength(0); } }
        public int Width { get { return this.nums.GetLength(1); } }
        public int getHeight()
        {
            return Height;
        }

        public int getWidth()
        {
            return Width;
        }
        public double this[int i, int j]
        {
            get { return nums[i,j]; }
            set { nums[i,j] = value; }
        }
        public double getElement(int i, int j)
        {
            if (i < 0 || i >= Height || j < 0 || j >= Width)
                throw new IndexOutOfRangeException($"Елемента [{i},{j}] немає в матриці {Height}x{Width}");
            return nums[i, j];
        }

        public void setElement(int i, int j,double num)
        {
            if (i < 0 || i >= Height || j < 0 || j >= Width)
                throw new IndexOutOfRangeException($"Елемента [{i},{j}] немає в матриці {Height}x{Width}");
            this[i, j] = num;
        }
        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    sb.Append(nums[i, j]);
                    if (j < Width - 1) sb.Append("\t");
                }
                if (i < Height - 1) sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
