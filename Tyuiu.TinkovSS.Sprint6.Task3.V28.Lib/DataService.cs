using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task3.V28.Lib
{
    public class DataService : ISprint6Task3V28
    {
        public int[,] Calculate(int[,] matrix)
        {
            throw new NotImplementedException();
        }

        public int[,] GetMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] res = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    res[i, j] = matrix[i, j];
                    if (i == 3 && res[i, j] % 2 == 0)
                    {
                        res[i, j] = 0;
                    }
                }
            }
            return res;
        }
    }
}