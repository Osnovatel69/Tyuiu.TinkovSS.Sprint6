using Tyuiu.TinkovSS.Sprint6.Task0.V5.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task0.V5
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
            try
            {
                double x = Convert.ToDouble(textBoxX_TinkovSS.Text);
                double res = ds.GetFunction(x);
                textBoxResult_TinkovSS.Text = res.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Введите корректное число", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task0 | Вариант 5\nВыполнил: Тиньков С.С.\n" +
                "F(x) = -1.4x³ + 2.3x² + 0.6x", "О программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}