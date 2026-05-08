namespace Programming
{
    partial class EnumsWeekdayParsingControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            ResultLabel = new Label();
            ParseBtn = new Button();
            ParseTextBox = new TextBox();
            label1 = new Label();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ResultLabel);
            groupBox2.Controls.Add(ParseBtn);
            groupBox2.Controls.Add(ParseTextBox);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(333, 140);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Weekday Parsing";
            // 
            // ResultLabel
            // 
            ResultLabel.AutoSize = true;
            ResultLabel.Location = new Point(17, 105);
            ResultLabel.Name = "ResultLabel";
            ResultLabel.Size = new Size(0, 20);
            ResultLabel.TabIndex = 3;
            // 
            // ParseBtn
            // 
            ParseBtn.Location = new Point(223, 63);
            ParseBtn.Name = "ParseBtn";
            ParseBtn.Size = new Size(94, 29);
            ParseBtn.TabIndex = 2;
            ParseBtn.Text = "Parse";
            ParseBtn.UseVisualStyleBackColor = true;
            ParseBtn.Click += ParseBtnClick;
            // 
            // ParseTextBox
            // 
            ParseTextBox.Location = new Point(17, 64);
            ParseTextBox.Name = "ParseTextBox";
            ParseTextBox.Size = new Size(200, 27);
            ParseTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 41);
            label1.Name = "label1";
            label1.Size = new Size(158, 20);
            label1.TabIndex = 0;
            label1.Text = "Type value for parsing:";
            // 
            // EnumsWeekdayParsingControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Name = "EnumsWeekdayParsingControl";
            Size = new Size(340, 148);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Label ResultLabel;
        private Button ParseBtn;
        private TextBox ParseTextBox;
        private Label label1;
    }
}
