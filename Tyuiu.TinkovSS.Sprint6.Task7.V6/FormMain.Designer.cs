using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.TinkovSS.Sprint6.Task7.V6
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelIn_TinkovSS = new Label();
            labelOut_TinkovSS = new Label();
            dataGridViewIn_TinkovSS = new DataGridView();
            dataGridViewOut_TinkovSS = new DataGridView();
            buttonOpen_TinkovSS = new Button();
            buttonDone_TinkovSS = new Button();
            buttonSave_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            openFileDialog_TinkovSS = new OpenFileDialog();
            saveFileDialog_TinkovSS = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_TinkovSS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_TinkovSS).BeginInit();
            SuspendLayout();
            // 
            // labelIn_TinkovSS
            // 
            labelIn_TinkovSS.AutoSize = true;
            labelIn_TinkovSS.Location = new Point(12, 12);
            labelIn_TinkovSS.Name = "labelIn_TinkovSS";
            labelIn_TinkovSS.Size = new Size(150, 20);
            labelIn_TinkovSS.Text = "Исходная матрица:";
            // 
            // dataGridViewIn_TinkovSS
            // 
            dataGridViewIn_TinkovSS.AllowUserToAddRows = false;
            dataGridViewIn_TinkovSS.AllowUserToDeleteRows = false;
            dataGridViewIn_TinkovSS.AllowUserToResizeColumns = false;
            dataGridViewIn_TinkovSS.AllowUserToResizeRows = false;
            dataGridViewIn_TinkovSS.ColumnHeadersVisible = false;
            dataGridViewIn_TinkovSS.Location = new Point(12, 38);
            dataGridViewIn_TinkovSS.Name = "dataGridViewIn_TinkovSS";
            dataGridViewIn_TinkovSS.ReadOnly = true;
            dataGridViewIn_TinkovSS.RowHeadersVisible = false;
            dataGridViewIn_TinkovSS.RowHeadersWidth = 51;
            dataGridViewIn_TinkovSS.Size = new Size(380, 300);
            dataGridViewIn_TinkovSS.TabStop = false;
            // 
            // labelOut_TinkovSS
            // 
            labelOut_TinkovSS.AutoSize = true;
            labelOut_TinkovSS.Location = new Point(405, 12);
            labelOut_TinkovSS.Name = "labelOut_TinkovSS";
            labelOut_TinkovSS.Size = new Size(90, 20);
            labelOut_TinkovSS.Text = "Результат:";
            // 
            // dataGridViewOut_TinkovSS
            // 
            dataGridViewOut_TinkovSS.AllowUserToAddRows = false;
            dataGridViewOut_TinkovSS.AllowUserToDeleteRows = false;
            dataGridViewOut_TinkovSS.AllowUserToResizeColumns = false;
            dataGridViewOut_TinkovSS.AllowUserToResizeRows = false;
            dataGridViewOut_TinkovSS.ColumnHeadersVisible = false;
            dataGridViewOut_TinkovSS.Location = new Point(405, 38);
            dataGridViewOut_TinkovSS.Name = "dataGridViewOut_TinkovSS";
            dataGridViewOut_TinkovSS.ReadOnly = true;
            dataGridViewOut_TinkovSS.RowHeadersVisible = false;
            dataGridViewOut_TinkovSS.RowHeadersWidth = 51;
            dataGridViewOut_TinkovSS.Size = new Size(380, 300);
            dataGridViewOut_TinkovSS.TabStop = false;
            // 
            // buttonOpen_TinkovSS
            // 
            buttonOpen_TinkovSS.Location = new Point(12, 355);
            buttonOpen_TinkovSS.Name = "buttonOpen_TinkovSS";
            buttonOpen_TinkovSS.Size = new Size(190, 35);
            buttonOpen_TinkovSS.TabIndex = 0;
            buttonOpen_TinkovSS.Text = "Открыть файл";
            buttonOpen_TinkovSS.UseVisualStyleBackColor = true;
            buttonOpen_TinkovSS.Click += buttonOpen_TinkovSS_Click;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Enabled = false;
            buttonDone_TinkovSS.Location = new Point(212, 355);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(190, 35);
            buttonDone_TinkovSS.TabIndex = 1;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonSave_TinkovSS
            // 
            buttonSave_TinkovSS.Enabled = false;
            buttonSave_TinkovSS.Location = new Point(412, 355);
            buttonSave_TinkovSS.Name = "buttonSave_TinkovSS";
            buttonSave_TinkovSS.Size = new Size(190, 35);
            buttonSave_TinkovSS.TabIndex = 2;
            buttonSave_TinkovSS.Text = "Сохранить";
            buttonSave_TinkovSS.UseVisualStyleBackColor = true;
            buttonSave_TinkovSS.Click += buttonSave_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(612, 355);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(173, 35);
            buttonHelp_TinkovSS.TabIndex = 3;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 405);
            Controls.Add(labelIn_TinkovSS);
            Controls.Add(dataGridViewIn_TinkovSS);
            Controls.Add(labelOut_TinkovSS);
            Controls.Add(dataGridViewOut_TinkovSS);
            Controls.Add(buttonOpen_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonSave_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 7 | Вариант 6 | Тиньков С.С.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_TinkovSS).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_TinkovSS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelIn_TinkovSS;
        private Label labelOut_TinkovSS;
        private DataGridView dataGridViewIn_TinkovSS;
        private DataGridView dataGridViewOut_TinkovSS;
        private Button buttonOpen_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonSave_TinkovSS;
        private Button buttonHelp_TinkovSS;
        private OpenFileDialog openFileDialog_TinkovSS;
        private SaveFileDialog saveFileDialog_TinkovSS;
    }
}