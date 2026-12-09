using Tyuiu.TinkovSS.Sprint6.Task4.V6.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task4.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string pathSave = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V6.txt");

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            textBoxResult_TinkovSS.Text = "";
            chartFunction_TinkovSS.Series[0].Points.Clear();

            for (int i = 0; i < res.Length; i++)
            {
                int x = start + i;
                textBoxResult_TinkovSS.AppendText(
                    "x = " + x.ToString().PadLeft(2) + "   F(x) = " + res[i].ToString("F2") + Environment.NewLine);
                chartFunction_TinkovSS.Series[0].Points.AddXY(x, res[i]);
            }

            buttonSave_TinkovSS.Enabled = true;
        }

        private void buttonSave_TinkovSS_Click(object sender, EventArgs e)
        {
            File.WriteAllText(pathSave, textBoxResult_TinkovSS.Text);
            MessageBox.Show("Файл сохранён:\n" + pathSave, "Сохранение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task4 | Вариант 6\nВыполнил: Тиньков С.С.\n" +
                "Табулирование F(x) = 3cos(x) / (4x - 0,5) + sin(x) - 5x - 2\n" +
                "на диапазоне [-5; 5] с шагом 1", "О программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}