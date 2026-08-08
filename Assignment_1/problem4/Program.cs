using System;

namespace problem4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Matrix");
            Console.Write("Enter the number of rows for Matrix A: ");
            int rowsA = int.Parse(Console.ReadLine());
            Console.Write("Enter the number of columns for Matrix A: ");
            int colsA = int.Parse(Console.ReadLine());
            Console.Write("Enter the number of rows for Matrix B: ");
            int rowsB = int.Parse(Console.ReadLine());
            Console.Write("Enter the number of columns for Matrix B: ");
            int colsB = int.Parse(Console.ReadLine());

            Console.WriteLine(" Input Data for Matrix A");
            int[,] array1 = ReadMatrixInput(rowsA, colsA);

            Console.WriteLine("\n--- Input Data for Matrix B ---");
            int[,] array2 = ReadMatrixInput(rowsB, colsB);

            // Initialize matrices
            Matrix<int> matrixA = new Matrix<int>(array1);
            Matrix<int> matrixB = new Matrix<int>(array2);

            Console.WriteLine("\nMatrix A:");
            matrixA.Display();
            Console.WriteLine("Matrix B:");
            matrixB.Display();

           
                Console.WriteLine("Addition:");
                Matrix<int> additionResult = matrixA.Add(matrixB);
                additionResult.Display();

                Console.WriteLine("Subtraction");
                Matrix<int> subtractionResult = matrixA.Subtract(matrixB);
                subtractionResult.Display();

                Console.WriteLine("Element-wise Division");
                Matrix<int> divisionResult = matrixA.Divide(matrixB);
                divisionResult.Display();
          
                Console.WriteLine("Multiplication:");
                Matrix<int> multiplicationResult = matrixA.Multiply(matrixB);
              multiplicationResult.Display();
                Console.WriteLine("[Error]\n");
            

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

      
        static int[,] ReadMatrixInput(int rows, int cols)
        {
            int[,] matrixData = new int[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Console.Write($"Enter element [{r},{c}]: ");
                    matrixData[r, c] = int.Parse(Console.ReadLine());
                }
            }
            return matrixData;
        }
    }


    public class Matrix<T> where T : struct
    {
        public int Rows { get; }
        public int Columns { get; }
        private T[,] data;

        public Matrix(T[,] initialData)
        {
            Rows = initialData.GetLength(0);
            Columns = initialData.GetLength(1);
            data = (T[,])initialData.Clone();
        }

        public Matrix<T> Add(Matrix<T> other)
        {
            Matrix<T> result = new Matrix<T>(new T[Rows, Columns]);
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    dynamic val1 = this.data[r, c];
                    dynamic val2 = other.data[r, c];
                    result.data[r, c] = val1 + val2;
                }
            }
            return result;
        }

        public Matrix<T> Subtract(Matrix<T> other)
        {
            Matrix<T> result = new Matrix<T>(new T[Rows, Columns]);

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    dynamic val1 = this.data[r, c];
                    dynamic val2 = other.data[r, c];
                    result.data[r, c] = val1 - val2;
                }
            }
            return result;
        }

        public Matrix<T> Multiply(Matrix<T> other)
        {
            Matrix<T> result = new Matrix<T>(new T[this.Rows, other.Columns]);

            for (int i = 0; i < this.Rows; i++)
            {
                for (int j = 0; j < other.Columns; j++)
                {
                    dynamic sum = default(T);
                    for (int k = 0; k < this.Columns; k++)
                    {
                        dynamic val1 = this.data[i, k];
                        dynamic val2 = other.data[k, j];
                        sum += val1 * val2;
                    }
                    result.data[i, j] = sum;
                }
            }
            return result;
        }

        public Matrix<T> Divide(Matrix<T> other)
        {
            Matrix<T> result = new Matrix<T>(new T[Rows, Columns]);

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    dynamic val1 = this.data[r, c];
                    dynamic val2 = other.data[r, c];

                    if (val2 == 0)
                    {
                        Console.WriteLine($"[Warning] Cannot divide by zero at index [{r},{c}]!");
                        result.data[r, c] = default(T);
                    }
                    else
                    {
                        result.data[r, c] = val1 / val2;
                    }
                }
            }
            return result;
        }

        public void Display()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    Console.Write(data[r, c] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}