using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task7.V6.Lib
{
    public class DataService : ISprint6Task7V6
    {
        // Метод интерфейса: загружает матрицу и меняет седьмую строку
        public int[,] GetMatrix(string path)
        {
            int[,] matrix = LoadMatrix(path);
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            if (rows >= 7)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[6, j] != 6)
                    {
                        matrix[6, j] = 0;
                    }
                }
            }
            return matrix;
        }

        public int[,] LoadFromDataFile(string openFilePath)
        {
            throw new NotImplementedException();
        }

        // Обычная загрузка без изменений (для dataGridViewIn)
        public int[,] LoadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path)
                .Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

            int rows = lines.Length;
            int columns = lines[0].Split(new char[] { ';', ',' },
                StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] matrix = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(new char[] { ';', ',' },
                    StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(parts[j].Trim());
                }
            }
            return matrix;
        }
    }
}