namespace Tyuiu.TinkovSS.Sprint6.Task4.V6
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
            labelResult_TinkovSS = new Label();
            textBoxResult_TinkovSS = new TextBox();
            chartFunction_TinkovSS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_TinkovSS = new Button();
            buttonSave_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var series = new System.Windows.Forms.DataVisualization.Charting.Series();
            ((System.ComponentModel.ISupportInitialize)chartFunction_TinkovSS).BeginInit();
            SuspendLayout();
            // 
            // labelTask_TinkovSS
            // 
            labelTask_TinkovSS.AutoSize = true;
            labelTask_TinkovSS.Location = new Point(12, 15);
            labelTask_TinkovSS.Name = "labelTask_TinkovSS";
            labelTask_TinkovSS.Size = new Size(450, 20);
            labelTask_TinkovSS.Text = "F(x) = 3cos(x) / (4x - 0,5) + sin(x) - 5x - 2,  x ∈ [-5; 5]";
            // 
            // labelResult_TinkovSS
            // 
            labelResult_TinkovSS.AutoSize = true;
            labelResult_TinkovSS.Location = new Point(12, 50);
            labelResult_TinkovSS.Name = "labelResult_TinkovSS";
            labelResult_TinkovSS.Size = new Size(130, 20);
            labelResult_TinkovSS.Text = "Таблица значений:";
            // 
            // textBoxResult_TinkovSS
            // 
            textBoxResult_TinkovSS.Font = new Font("Consolas", 10F);
            textBoxResult_TinkovSS.Location = new Point(12, 75);
            textBoxResult_TinkovSS.Multiline = true;
            textBoxResult_TinkovSS.Name = "textBoxResult_TinkovSS";
            textBoxResult_TinkovSS.ReadOnly = true;
            textBoxResult_TinkovSS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_TinkovSS.Size = new Size(280, 300);
            textBoxResult_TinkovSS.TabStop = false;
            // 
            // chartFunction_TinkovSS
            // 
            chartArea.Name = "ChartArea1";
            chartFunction_TinkovSS.ChartAreas.Add(chartArea);
            chartFunction_TinkovSS.Location = new Point(305, 50);
            chartFunction_TinkovSS.Name = "chartFunction_TinkovSS";
            series.ChartArea = "ChartArea1";
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series.Name = "F(x)";
            series.BorderWidth = 2;
            series.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            chartFunction_TinkovSS.Series.Add(series);
            chartFunction_TinkovSS.Size = new Size(470, 325);
            chartFunction_TinkovSS.TabStop = false;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Location = new Point(12, 395);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(150, 35);
            buttonDone_TinkovSS.TabIndex = 0;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonSave_TinkovSS
            // 
            buttonSave_TinkovSS.Enabled = false;
            buttonSave_TinkovSS.Location = new Point(172, 395);
            buttonSave_TinkovSS.Name = "buttonSave_TinkovSS";
            buttonSave_TinkovSS.Size = new Size(150, 35);
            buttonSave_TinkovSS.TabIndex = 1;
            buttonSave_TinkovSS.Text = "Сохранить";
            buttonSave_TinkovSS.UseVisualStyleBackColor = true;
            buttonSave_TinkovSS.Click += buttonSave_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(332, 395);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(150, 35);
            buttonHelp_TinkovSS.TabIndex = 2;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormaMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 445);
            Controls.Add(labelTask_TinkovSS);
            Controls.Add(labelResult_TinkovSS);
            Controls.Add(textBoxResult_TinkovSS);
            Controls.Add(chartFunction_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonSave_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormaMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 4 | Вариант 6 | Тиньков С.С.";
            ((System.ComponentModel.ISupportInitialize)chartFunction_TinkovSS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTask_TinkovSS;
        private Label labelResult_TinkovSS;
        private TextBox textBoxResult_TinkovSS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonSave_TinkovSS;
        private Button buttonHelp_TinkovSS;
    }
}