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
        double[] values = new double[0];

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
                values = ds.LoadFromDataFile(openFilePath);

                dataGridViewResult_TinkovSS.Rows.Clear();
                for (int i = 0; i < values.Length; i++)
                {
                    dataGridViewResult_TinkovSS.Rows.Add(values[i].ToString("F3"));
                }

                panelChart_TinkovSS.Invalidate();
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл. Проверьте, что в нём только числа.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelChart_TinkovSS_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            if (values.Length == 0)
            {
                g.DrawString("Диаграмма появится после нажатия «Выполнить»", Font, Brushes.Gray, 10, 10);
                return;
            }

            int left = 50, right = 15, top = 20, bottom = 30;
            int width = panelChart_TinkovSS.Width - left - right;
            int height = panelChart_TinkovSS.Height - top - bottom;

            double max = values.Max();
            float slot = (float)width / values.Length;
            float barWidth = slot * 0.7f;

            g.DrawLine(Pens.Black, left, top, left, top + height);
            g.DrawLine(Pens.Black, left, top + height, left + width, top + height);

            using (Font small = new Font("Segoe UI", 8F))
            {
                g.DrawString(max.ToString("F3"), small, Brushes.Black, 2, top - 6);
                g.DrawString("0", small, Brushes.Black, 30, top + height - 8);

                for (int i = 0; i < values.Length; i++)
                {
                    float barHeight = (float)(values[i] / max * height);
                    float x = left + i * slot + (slot - barWidth) / 2;
                    float y = top + height - barHeight;

                    g.FillRectangle(Brushes.SteelBlue, x, y, barWidth, barHeight);
                    g.DrawString((i + 1).ToString(), small, Brushes.Black, x - 1, top + height + 3);
                }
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