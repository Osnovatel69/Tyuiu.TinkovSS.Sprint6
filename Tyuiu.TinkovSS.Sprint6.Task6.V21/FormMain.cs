using Tyuiu.TinkovSS.Sprint6.Task6.V21.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task6.V21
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
                textBoxIn_TinkovSS.Text = File.ReadAllText(openFilePath);
                textBoxOut_TinkovSS.Text = "";
                buttonDone_TinkovSS.Enabled = true;
            }
        }

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxOut_TinkovSS.Text = ds.CollectTextFromFile(openFilePath);
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sprint6 | Task6 | Вариант 21\nВыполнил: Тиньков С.С.\n" +
                "Загрузить файл InPutFileTask6V21.txt через openFileDialog в textBoxIn, " +
                "вывести слова, в которых встречается g, в textBoxOut.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}