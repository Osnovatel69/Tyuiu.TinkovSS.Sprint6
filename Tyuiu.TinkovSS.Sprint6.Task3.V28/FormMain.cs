using Tyuiu.TinkovSS.Sprint6.Task3.V28.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task3.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] matrix = {
            { -9,   8,   9,  16, -18 },
            { -13, -11, -20, -15,   9 },
            { 18,  13, -12, -15, -11 },
            { 10,  -2,  19,  -4, -10 },
            { 6,  -20,  -4,  13, -14 }
        };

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
                grid.Columns[j].Width = 45;
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            FillGrid(dataGridViewIn_TinkovSS, matrix);
        }

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            int[,] res = ds.GetMatrix(matrix);
            FillGrid(dataGridViewOut_TinkovSS, res);
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task3 | Вариант 28\nВыполнил: Тиньков С.С.\n" +
                "Дан массив 5 на 5. Чётные значения в четвёртой строке заменить на 0.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}