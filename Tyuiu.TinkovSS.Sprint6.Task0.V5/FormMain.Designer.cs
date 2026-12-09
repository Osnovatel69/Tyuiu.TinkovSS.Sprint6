namespace Tyuiu.TinkovSS.Sprint6.Task0.V5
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
            labelX_TinkovSS = new Label();
            textBoxX_TinkovSS = new TextBox();
            labelResult_TinkovSS = new Label();
            textBoxResult_TinkovSS = new TextBox();
            buttonDone_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            SuspendLayout();
            // 
            // labelTask_TinkovSS
            // 
            labelTask_TinkovSS.AutoSize = true;
            labelTask_TinkovSS.Location = new Point(12, 15);
            labelTask_TinkovSS.Name = "labelTask_TinkovSS";
            labelTask_TinkovSS.Size = new Size(300, 20);
            labelTask_TinkovSS.Text = "F(x) = -1.4x³ + 2.3x² + 0.6x";
            // 
            // labelX_TinkovSS
            // 
            labelX_TinkovSS.AutoSize = true;
            labelX_TinkovSS.Location = new Point(12, 55);
            labelX_TinkovSS.Name = "labelX_TinkovSS";
            labelX_TinkovSS.Size = new Size(30, 20);
            labelX_TinkovSS.Text = "x =";
            // 
            // textBoxX_TinkovSS
            // 
            textBoxX_TinkovSS.Location = new Point(150, 52);
            textBoxX_TinkovSS.Name = "textBoxX_TinkovSS";
            textBoxX_TinkovSS.Size = new Size(150, 27);
            textBoxX_TinkovSS.Text = "5";
            textBoxX_TinkovSS.TabIndex = 0;
            // 
            // labelResult_TinkovSS
            // 
            labelResult_TinkovSS.AutoSize = true;
            labelResult_TinkovSS.Location = new Point(12, 95);
            labelResult_TinkovSS.Name = "labelResult_TinkovSS";
            labelResult_TinkovSS.Size = new Size(80, 20);
            labelResult_TinkovSS.Text = "Результат:";
            // 
            // textBoxResult_TinkovSS
            // 
            textBoxResult_TinkovSS.Location = new Point(150, 92);
            textBoxResult_TinkovSS.Name = "textBoxResult_TinkovSS";
            textBoxResult_TinkovSS.ReadOnly = true;
            textBoxResult_TinkovSS.Size = new Size(150, 27);
            textBoxResult_TinkovSS.TabStop = false;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Location = new Point(12, 140);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(140, 35);
            buttonDone_TinkovSS.TabIndex = 1;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(160, 140);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(140, 35);
            buttonHelp_TinkovSS.TabIndex = 2;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 195);
            Controls.Add(labelTask_TinkovSS);
            Controls.Add(labelX_TinkovSS);
            Controls.Add(textBoxX_TinkovSS);
            Controls.Add(labelResult_TinkovSS);
            Controls.Add(textBoxResult_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 0 | Вариант 5 | Тиньков С.С.";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTask_TinkovSS;
        private Label labelX_TinkovSS;
        private TextBox textBoxX_TinkovSS;
        private Label labelResult_TinkovSS;
        private TextBox textBoxResult_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonHelp_TinkovSS;
    }
}