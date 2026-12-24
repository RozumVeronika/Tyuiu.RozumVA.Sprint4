using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.RozumVA.Sprint4.Task3.V24.Lib
{
    public class DataService : ISprint4Task3V24
    {
        public int Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int col = 1; // второй столбец
            int min = matrix[0, col];

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, col] < min)
                {
                    min = matrix[i, col];
                }
            }

            return min;
        }
    }
}