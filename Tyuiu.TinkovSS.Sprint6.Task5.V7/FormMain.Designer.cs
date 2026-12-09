namespace Tyuiu.TinkovSS.Sprint6.Task5.V7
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
            labelFile_TinkovSS = new Label();
            dataGridViewResult_TinkovSS = new DataGridView();
            columnValue_TinkovSS = new DataGridViewTextBoxColumn();
            chartResult_TinkovSS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonOpen_TinkovSS = new Button();
            buttonDone_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            openFileDialog_TinkovSS = new OpenFileDialog();
            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var series = new System.Windows.Forms.DataVisualization.Charting.Series();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_TinkovSS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_TinkovSS).BeginInit();
            SuspendLayout();
            // 
            // labelFile_TinkovSS
            // 
            labelFile_TinkovSS.AutoSize = true;
            labelFile_TinkovSS.Location = new Point(12, 15);
            labelFile_TinkovSS.Name = "labelFile_TinkovSS";
            labelFile_TinkovSS.Size = new Size(200, 20);
            labelFile_TinkovSS.Text = "Файл не выбран";
            // 
            // dataGridViewResult_TinkovSS
            // 
            dataGridViewResult_TinkovSS.AllowUserToAddRows = false;
            dataGridViewResult_TinkovSS.AllowUserToDeleteRows = false;
            dataGridViewResult_TinkovSS.AllowUserToResizeRows = false;
            dataGridViewResult_TinkovSS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_TinkovSS.Columns.AddRange(new DataGridViewColumn[] { columnValue_TinkovSS });
            dataGridViewResult_TinkovSS.Location = new Point(12, 50);
            dataGridViewResult_TinkovSS.Name = "dataGridViewResult_TinkovSS";
            dataGridViewResult_TinkovSS.ReadOnly = true;
            dataGridViewResult_TinkovSS.RowHeadersVisible = false;
            dataGridViewResult_TinkovSS.RowHeadersWidth = 51;
            dataGridViewResult_TinkovSS.Size = new Size(200, 330);
            dataGridViewResult_TinkovSS.TabStop = false;
            // 
            // columnValue_TinkovSS
            // 
            columnValue_TinkovSS.HeaderText = "Числа больше 5";
            columnValue_TinkovSS.MinimumWidth = 6;
            columnValue_TinkovSS.Name = "columnValue_TinkovSS";
            columnValue_TinkovSS.ReadOnly = true;
            columnValue_TinkovSS.Width = 175;
            // 
            // chartResult_TinkovSS
            // 
            chartArea.Name = "ChartArea1";
            chartResult_TinkovSS.ChartAreas.Add(chartArea);
            chartResult_TinkovSS.Location = new Point(225, 50);
            chartResult_TinkovSS.Name = "chartResult_TinkovSS";
            series.ChartArea = "ChartArea1";
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series.Name = "Значения";
            chartResult_TinkovSS.Series.Add(series);
            chartResult_TinkovSS.Size = new Size(480, 330);
            chartResult_TinkovSS.TabStop = false;
            // 
            // buttonOpen_TinkovSS
            // 
            buttonOpen_TinkovSS.Location = new Point(12, 395);
            buttonOpen_TinkovSS.Name = "buttonOpen_TinkovSS";
            buttonOpen_TinkovSS.Size = new Size(160, 35);
            buttonOpen_TinkovSS.TabIndex = 0;
            buttonOpen_TinkovSS.Text = "Открыть файл";
            buttonOpen_TinkovSS.UseVisualStyleBackColor = true;
            buttonOpen_TinkovSS.Click += buttonOpen_TinkovSS_Click;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Enabled = false;
            buttonDone_TinkovSS.Location = new Point(182, 395);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(160, 35);
            buttonDone_TinkovSS.TabIndex = 1;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(352, 395);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(160, 35);
            buttonHelp_TinkovSS.TabIndex = 2;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 445);
            Controls.Add(labelFile_TinkovSS);
            Controls.Add(dataGridViewResult_TinkovSS);
            Controls.Add(chartResult_TinkovSS);
            Controls.Add(buttonOpen_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 5 | Вариант 7 | Тиньков С.С.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_TinkovSS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_TinkovSS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelFile_TinkovSS;
        private DataGridView dataGridViewResult_TinkovSS;
        private DataGridViewTextBoxColumn columnValue_TinkovSS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_TinkovSS;
        private Button buttonOpen_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonHelp_TinkovSS;
        private OpenFileDialog openFileDialog_TinkovSS;
    }
}