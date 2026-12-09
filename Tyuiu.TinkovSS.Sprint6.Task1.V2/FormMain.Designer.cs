namespace Tyuiu.TinkovSS.Sprint6.Task1.V2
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
            buttonDone_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            SuspendLayout();
            // 
            // labelTask_TinkovSS
            // 
            labelTask_TinkovSS.AutoSize = true;
            labelTask_TinkovSS.Location = new Point(12, 15);
            labelTask_TinkovSS.Name = "labelTask_TinkovSS";
            labelTask_TinkovSS.Size = new Size(380, 20);
            labelTask_TinkovSS.Text = "F(x) = (5x + 2,5) / (sin(x) + 2) + 2x + 2,  x ∈ [-5; 5]";
            // 
            // labelResult_TinkovSS
            // 
            labelResult_TinkovSS.AutoSize = true;
            labelResult_TinkovSS.Location = new Point(12, 50);
            labelResult_TinkovSS.Name = "labelResult_TinkovSS";
            labelResult_TinkovSS.Size = new Size(120, 20);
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
            textBoxResult_TinkovSS.Size = new Size(370, 250);
            textBoxResult_TinkovSS.TabStop = false;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Location = new Point(12, 340);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(180, 35);
            buttonDone_TinkovSS.TabIndex = 0;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(202, 340);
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
            ClientSize = new Size(396, 392);
            Controls.Add(labelTask_TinkovSS);
            Controls.Add(labelResult_TinkovSS);
            Controls.Add(textBoxResult_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 1 | Вариант 2 | Тиньков С.С.";
            ResumeLayout(false);
            PerformLayout();
        }

        private void buttonDone_TinkovSS_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void buttonHelp_TinkovSS_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private Label labelTask_TinkovSS;
        private Label labelResult_TinkovSS;
        private TextBox textBoxResult_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonHelp_TinkovSS;
    }
}