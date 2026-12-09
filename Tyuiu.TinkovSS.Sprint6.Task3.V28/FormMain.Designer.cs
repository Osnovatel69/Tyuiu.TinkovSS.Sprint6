namespace Tyuiu.TinkovSS.Sprint6.Task3.V28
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
            buttonDone_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_TinkovSS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_TinkovSS).BeginInit();
            SuspendLayout();
            // 
            // labelIn_TinkovSS
            // 
            labelIn_TinkovSS.AutoSize = true;
            labelIn_TinkovSS.Location = new Point(12, 12);
            labelIn_TinkovSS.Name = "labelIn_TinkovSS";
            labelIn_TinkovSS.Size = new Size(120, 20);
            labelIn_TinkovSS.Text = "Исходный массив:";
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
            dataGridViewIn_TinkovSS.Size = new Size(240, 160);
            dataGridViewIn_TinkovSS.TabStop = false;
            // 
            // labelOut_TinkovSS
            // 
            labelOut_TinkovSS.AutoSize = true;
            labelOut_TinkovSS.Location = new Point(12, 210);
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
            dataGridViewOut_TinkovSS.Location = new Point(12, 236);
            dataGridViewOut_TinkovSS.Name = "dataGridViewOut_TinkovSS";
            dataGridViewOut_TinkovSS.ReadOnly = true;
            dataGridViewOut_TinkovSS.RowHeadersVisible = false;
            dataGridViewOut_TinkovSS.RowHeadersWidth = 51;
            dataGridViewOut_TinkovSS.Size = new Size(240, 160);
            dataGridViewOut_TinkovSS.TabStop = false;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Location = new Point(12, 410);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(115, 35);
            buttonDone_TinkovSS.TabIndex = 0;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(137, 410);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(115, 35);
            buttonHelp_TinkovSS.TabIndex = 1;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(264, 460);
            Controls.Add(labelIn_TinkovSS);
            Controls.Add(dataGridViewIn_TinkovSS);
            Controls.Add(labelOut_TinkovSS);
            Controls.Add(dataGridViewOut_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 3 | Вариант 28 | Тиньков С.С.";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_TinkovSS).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_TinkovSS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelIn_TinkovSS;
        private Label labelOut_TinkovSS;
        private DataGridView dataGridViewIn_TinkovSS;
        private DataGridView dataGridViewOut_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonHelp_TinkovSS;
    }
}