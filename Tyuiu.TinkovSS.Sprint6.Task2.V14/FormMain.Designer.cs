namespace Tyuiu.TinkovSS.Sprint6.Task2.V14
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
            labelTask_TinkovSS = new Label();
            dataGridViewResult_TinkovSS = new DataGridView();
            columnX_TinkovSS = new DataGridViewTextBoxColumn();
            columnF_TinkovSS = new DataGridViewTextBoxColumn();
            buttonDone_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_TinkovSS).BeginInit();
            SuspendLayout();
            // 
            // labelTask_TinkovSS
            // 
            labelTask_TinkovSS.AutoSize = true;
            labelTask_TinkovSS.Location = new Point(12, 15);
            labelTask_TinkovSS.Name = "labelTask_TinkovSS";
            labelTask_TinkovSS.Size = new Size(380, 20);
            labelTask_TinkovSS.Text = "F(x) = 5 - 3x + (1 + sin(x)) / (2x - 0,5),  x ∈ [-5; 5]";
            // 
            // dataGridViewResult_TinkovSS
            // 
            dataGridViewResult_TinkovSS.AllowUserToAddRows = false;
            dataGridViewResult_TinkovSS.AllowUserToDeleteRows = false;
            dataGridViewResult_TinkovSS.AllowUserToResizeRows = false;
            dataGridViewResult_TinkovSS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_TinkovSS.Columns.AddRange(new DataGridViewColumn[] { columnX_TinkovSS, columnF_TinkovSS });
            dataGridViewResult_TinkovSS.Location = new Point(12, 50);
            dataGridViewResult_TinkovSS.Name = "dataGridViewResult_TinkovSS";
            dataGridViewResult_TinkovSS.ReadOnly = true;
            dataGridViewResult_TinkovSS.RowHeadersVisible = false;
            dataGridViewResult_TinkovSS.RowHeadersWidth = 51;
            dataGridViewResult_TinkovSS.Size = new Size(370, 290);
            dataGridViewResult_TinkovSS.TabStop = false;
            // 
            // columnX_TinkovSS
            // 
            columnX_TinkovSS.HeaderText = "x";
            columnX_TinkovSS.MinimumWidth = 6;
            columnX_TinkovSS.Name = "columnX_TinkovSS";
            columnX_TinkovSS.ReadOnly = true;
            columnX_TinkovSS.Width = 150;
            // 
            // columnF_TinkovSS
            // 
            columnF_TinkovSS.HeaderText = "F(x)";
            columnF_TinkovSS.MinimumWidth = 6;
            columnF_TinkovSS.Name = "columnF_TinkovSS";
            columnF_TinkovSS.ReadOnly = true;
            columnF_TinkovSS.Width = 190;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Location = new Point(12, 355);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(180, 35);
            buttonDone_TinkovSS.TabIndex = 0;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(202, 355);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(180, 35);
            buttonHelp_TinkovSS.TabIndex = 1;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(396, 405);
            Controls.Add(labelTask_TinkovSS);
            Controls.Add(dataGridViewResult_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 2 | Вариант 14 | Тиньков С.С.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_TinkovSS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTask_TinkovSS;
        private DataGridView dataGridViewResult_TinkovSS;
        private DataGridViewTextBoxColumn columnX_TinkovSS;
        private DataGridViewTextBoxColumn columnF_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonHelp_TinkovSS;
    }
}