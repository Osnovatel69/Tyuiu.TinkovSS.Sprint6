using Tyuiu.TinkovSS.Sprint6.Task5.V7.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task5.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openFilePath = "";

        private void buttonOpen_TinkovSS_Click(object sender, EventArgs e)
        {
            openFileDialog_TinkovSS.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog_TinkovSS.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialog_TinkovSS.FileName;
                labelFile_TinkovSS.Text = "Файл: " + openFilePath;
                buttonDone_TinkovSS.Enabled = true;
            }
        }

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            try
            {
                double[] res = ds.LoadFromDataFile(openFilePath);

                dataGridViewResult_TinkovSS.Rows.Clear();
                chartResult_TinkovSS.Series[0].Points.Clear();

                for (int i = 0; i < res.Length; i++)
                {
                    dataGridViewResult_TinkovSS.Rows.Add(res[i].ToString("F3"));
                    chartResult_TinkovSS.Series[0].Points.AddXY(i + 1, res[i]);
                }
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл. Проверьте, что в нём только числа.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task5 | Вариант 7\nВыполнил: Тиньков С.С.\n" +
                "Прочитать данные из файла InPutFileTask5V7.txt, вывести числа больше 5 " +
                "в DataGridView и построить диаграмму.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}