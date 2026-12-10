namespace Tyuiu.TinkovSS.Sprint6.Task6.V21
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
            textBoxIn_TinkovSS = new TextBox();
            labelOut_TinkovSS = new Label();
            textBoxOut_TinkovSS = new TextBox();
            buttonOpen_TinkovSS = new Button();
            buttonDone_TinkovSS = new Button();
            buttonHelp_TinkovSS = new Button();
            openFileDialog_TinkovSS = new OpenFileDialog();
            SuspendLayout();
            // 
            // labelIn_TinkovSS
            // 
            labelIn_TinkovSS.AutoSize = true;
            labelIn_TinkovSS.Location = new Point(12, 12);
            labelIn_TinkovSS.Name = "labelIn_TinkovSS";
            labelIn_TinkovSS.Size = new Size(150, 20);
            labelIn_TinkovSS.Text = "Исходные данные:";
            // 
            // textBoxIn_TinkovSS
            // 
            textBoxIn_TinkovSS.Location = new Point(12, 38);
            textBoxIn_TinkovSS.Multiline = true;
            textBoxIn_TinkovSS.Name = "textBoxIn_TinkovSS";
            textBoxIn_TinkovSS.ReadOnly = true;
            textBoxIn_TinkovSS.ScrollBars = ScrollBars.Vertical;
            textBoxIn_TinkovSS.Size = new Size(560, 150);
            textBoxIn_TinkovSS.TabStop = false;
            // 
            // labelOut_TinkovSS
            // 
            labelOut_TinkovSS.AutoSize = true;
            labelOut_TinkovSS.Location = new Point(12, 200);
            labelOut_TinkovSS.Name = "labelOut_TinkovSS";
            labelOut_TinkovSS.Size = new Size(200, 20);
            labelOut_TinkovSS.Text = "Слова, в которых есть g:";
            // 
            // textBoxOut_TinkovSS
            // 
            textBoxOut_TinkovSS.Location = new Point(12, 226);
            textBoxOut_TinkovSS.Multiline = true;
            textBoxOut_TinkovSS.Name = "textBoxOut_TinkovSS";
            textBoxOut_TinkovSS.ReadOnly = true;
            textBoxOut_TinkovSS.ScrollBars = ScrollBars.Vertical;
            textBoxOut_TinkovSS.Size = new Size(560, 110);
            textBoxOut_TinkovSS.TabStop = false;
            // 
            // buttonOpen_TinkovSS
            // 
            buttonOpen_TinkovSS.Location = new Point(12, 350);
            buttonOpen_TinkovSS.Name = "buttonOpen_TinkovSS";
            buttonOpen_TinkovSS.Size = new Size(180, 35);
            buttonOpen_TinkovSS.TabIndex = 0;
            buttonOpen_TinkovSS.Text = "Открыть файл";
            buttonOpen_TinkovSS.UseVisualStyleBackColor = true;
            buttonOpen_TinkovSS.Click += buttonOpen_TinkovSS_Click;
            // 
            // buttonDone_TinkovSS
            // 
            buttonDone_TinkovSS.Enabled = false;
            buttonDone_TinkovSS.Location = new Point(202, 350);
            buttonDone_TinkovSS.Name = "buttonDone_TinkovSS";
            buttonDone_TinkovSS.Size = new Size(180, 35);
            buttonDone_TinkovSS.TabIndex = 1;
            buttonDone_TinkovSS.Text = "Выполнить";
            buttonDone_TinkovSS.UseVisualStyleBackColor = true;
            buttonDone_TinkovSS.Click += buttonDone_TinkovSS_Click;
            // 
            // buttonHelp_TinkovSS
            // 
            buttonHelp_TinkovSS.Location = new Point(392, 350);
            buttonHelp_TinkovSS.Name = "buttonHelp_TinkovSS";
            buttonHelp_TinkovSS.Size = new Size(180, 35);
            buttonHelp_TinkovSS.TabIndex = 2;
            buttonHelp_TinkovSS.Text = "Помощь";
            buttonHelp_TinkovSS.UseVisualStyleBackColor = true;
            buttonHelp_TinkovSS.Click += buttonHelp_TinkovSS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(586, 400);
            Controls.Add(labelIn_TinkovSS);
            Controls.Add(textBoxIn_TinkovSS);
            Controls.Add(labelOut_TinkovSS);
            Controls.Add(textBoxOut_TinkovSS);
            Controls.Add(buttonOpen_TinkovSS);
            Controls.Add(buttonDone_TinkovSS);
            Controls.Add(buttonHelp_TinkovSS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task 6 | Вариант 21 | Тиньков С.С.";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelIn_TinkovSS;
        private TextBox textBoxIn_TinkovSS;
        private Label labelOut_TinkovSS;
        private TextBox textBoxOut_TinkovSS;
        private Button buttonOpen_TinkovSS;
        private Button buttonDone_TinkovSS;
        private Button buttonHelp_TinkovSS;
        private OpenFileDialog openFileDialog_TinkovSS;
    }
}