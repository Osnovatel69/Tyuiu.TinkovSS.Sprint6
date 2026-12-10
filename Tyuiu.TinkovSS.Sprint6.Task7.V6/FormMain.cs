using Tyuiu.TinkovSS.Sprint6.Task7.V6.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task7.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openFilePath = "";

        private void FillGrid(DataGridView grid, int[,] data)
        {
            int rows = data.GetLength(0);
            int columns = data.GetLength(1);

            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.ColumnCount = columns;
            grid.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    grid.Rows[i].Cells[j].Value = data[i, j];
                }
            }

            for (int j = 0; j < columns; j++)
            {
                grid.Columns[j].Width = 40;
            }
        }

        private void buttonOpen_TinkovSS_Click(object sender, EventArgs e)
        {
            openFileDialog_TinkovSS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (openFileDialog_TinkovSS.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    openFilePath = openFileDialog_TinkovSS.FileName;
                    FillGrid(dataGridViewIn_TinkovSS, ds.LoadMatrix(openFilePath));
                    dataGridViewOut_TinkovSS.Rows.Clear();
                    dataGridViewOut_TinkovSS.Columns.Clear();
                    buttonDone_TinkovSS.Enabled = true;
                    buttonSave_TinkovSS.Enabled = false;
                }
                catch
                {
                    MessageBox.Show("Не удалось прочитать файл. Проверьте, что в нём целые числа.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            FillGrid(dataGridViewOut_TinkovSS, ds.LoadFromDataFile(openFilePath));
            buttonSave_TinkovSS.Enabled = true;
        }

        private void buttonSave_TinkovSS_Click(object sender, EventArgs e)
        {
            saveFileDialog_TinkovSS.FileName = "OutPutFileTask7.csv";
            saveFileDialog_TinkovSS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (saveFileDialog_TinkovSS.ShowDialog() == DialogResult.OK)
            {
                int rows = dataGridViewOut_TinkovSS.RowCount;
                int columns = dataGridViewOut_TinkovSS.ColumnCount;
                string str = "";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        str += dataGridViewOut_TinkovSS.Rows[i].Cells[j].Value;
                        if (j != columns - 1)
                        {
                            str += ";";
                        }
                    }
                    str += Environment.NewLine;
                }

                File.WriteAllText(saveFileDialog_TinkovSS.FileName, str);
                MessageBox.Show("Файл сохранён:\n" + saveFileDialog_TinkovSS.FileName, "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task7 | Вариант 6\nВыполнил: Тиньков С.С.\n" +
                "Загрузить матрицу из InPutFileTask7V6.csv, в седьмой строке заменить " +
                "числа, не равные 6, на 0 и сохранить результат в OutPutFileTask7.csv.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}