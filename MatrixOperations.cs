using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1block_2lab_1sem_2year
{
    public partial class MyMatrix
    {
        public static MyMatrix operator +(MyMatrix A, MyMatrix B)
        {
            if (A.Height != B.Height || A.Width != B.Width)
                throw new ArgumentException("Матриці мають різний розмір");
            MyMatrix res = new MyMatrix(A);
            for (int i = 0; i < A.Height; i++)
                for (int j = 0; j < A.Width; j++)
                    res[i, j] += B[i, j];

            return res;
        }
        public static MyMatrix operator *(MyMatrix A, MyMatrix B)
        {
            if (A.Width != B.Height) 
                throw new ArgumentException("Кількість стовпчиків першої не дорівнює кількості рядків другої");
            double[,] res=new double[A.Height, B.Width];
            for (int i = 0; i < A.Height; i++)
            {
                for (int j = 0; j < B.Width; j++)
                {
                    double sum = 0;
                    for (int x = 0; x < A.Width; x++)
                    {
                        sum += A[i, x] * B[x, j];
                    }
                    res[i, j] = sum;
                }
            }
            return new MyMatrix (res);
        }

        private double[,] GetTransponedArray()
        {
            double[,] res = new double[Width, Height];
            for (int i = 0; i < Height; i++)
                for (int j = 0; j < Width; j++)
                    res[j, i] = this[i, j];
            return res;
        }
        public MyMatrix GetTransponedCopy()
        {
            return new MyMatrix(GetTransponedArray());
        }
        public void TransponeMe()
        {
            nums = GetTransponedArray();
        }
    }
}
