using Tyuiu.TinkovSS.Sprint6.Task0.V5.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task1.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        DataService ds = new DataService();
        private object textBoxResult_TinkovSS;

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            textBoxResult_TinkovSS.Text = "";
            for (int i = 0; i < res.Length; i++)
            {
                int x = start + i;
                object value = textBoxResult_TinkovSS.AppendText(
                    "x = " + x.ToString().PadLeft(2) + "   F(x) = " + res[i].ToString("F2") + Environment.NewLine);
            }
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task1 | Вариант 2\nВыполнил: Тиньков С.С.\n" +
                "Табулирование F(x) = (5x + 2,5) / (sin(x) + 2) + 2x + 2\n" +
                "на диапазоне [-5; 5] с шагом 1", "О программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}