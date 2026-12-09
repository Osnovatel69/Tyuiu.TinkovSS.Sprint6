using Tyuiu.TinkovSS.Sprint6.Task2.V14.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task2.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            dataGridViewResult_TinkovSS.Rows.Clear();
            for (int i = 0; i < res.Length; i++)
            {
                int x = start + i;
                dataGridViewResult_TinkovSS.Rows.Add(x, res[i].ToString("F2"));
            }
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task2 | Вариант 14\nВыполнил: Тиньков С.С.\n" +
                "Табулирование F(x) = 5 - 3x + (1 + sin(x)) / (2x - 0,5)\n" +
                "на диапазоне [-5; 5] с шагом 1", "О программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}