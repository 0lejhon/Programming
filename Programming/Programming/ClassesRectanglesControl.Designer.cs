namespace Programming
{
    partial class ClassesRectanglesControl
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
            groupBox3 = new GroupBox();
            IdTextBox = new TextBox();
            CenterYTextBox = new TextBox();
            label13 = new Label();
            RectanglesListBox = new ListBox();
            label11 = new Label();
            FindRectangleBtn = new Button();
            CenterXTextBox = new TextBox();
            ColorTextBox = new TextBox();
            label12 = new Label();
            label5 = new Label();
            WidthTextBox = new TextBox();
            label4 = new Label();
            LengthTextBox = new TextBox();
            label3 = new Label();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(IdTextBox);
            groupBox3.Controls.Add(CenterYTextBox);
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(RectanglesListBox);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(FindRectangleBtn);
            groupBox3.Controls.Add(CenterXTextBox);
            groupBox3.Controls.Add(ColorTextBox);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(WidthTextBox);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(LengthTextBox);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(3, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(297, 448);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Rectangles";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(162, 316);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(125, 27);
            IdTextBox.TabIndex = 14;
            // 
            // CenterYTextBox
            // 
            CenterYTextBox.Location = new Point(162, 263);
            CenterYTextBox.Name = "CenterYTextBox";
            CenterYTextBox.ReadOnly = true;
            CenterYTextBox.Size = new Size(125, 27);
            CenterYTextBox.TabIndex = 16;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(162, 293);
            label13.Name = "label13";
            label13.Size = new Size(25, 20);
            label13.TabIndex = 13;
            label13.Text = "Id:";
            // 
            // RectanglesListBox
            // 
            RectanglesListBox.FormattingEnabled = true;
            RectanglesListBox.Location = new Point(6, 26);
            RectanglesListBox.Name = "RectanglesListBox";
            RectanglesListBox.Size = new Size(150, 404);
            RectanglesListBox.TabIndex = 8;
            RectanglesListBox.SelectedIndexChanged += RectanglesListBox_SelectedIndexChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(162, 240);
            label11.Name = "label11";
            label11.Size = new Size(67, 20);
            label11.TabIndex = 15;
            label11.Text = "Center Y:";
            // 
            // FindRectangleBtn
            // 
            FindRectangleBtn.BackColor = Color.Silver;
            FindRectangleBtn.Location = new Point(162, 401);
            FindRectangleBtn.Name = "FindRectangleBtn";
            FindRectangleBtn.Size = new Size(125, 29);
            FindRectangleBtn.TabIndex = 7;
            FindRectangleBtn.Text = "Find";
            FindRectangleBtn.UseVisualStyleBackColor = false;
            FindRectangleBtn.Click += FindRectangleBtn_Click;
            // 
            // CenterXTextBox
            // 
            CenterXTextBox.Location = new Point(162, 208);
            CenterXTextBox.Name = "CenterXTextBox";
            CenterXTextBox.ReadOnly = true;
            CenterXTextBox.Size = new Size(125, 27);
            CenterXTextBox.TabIndex = 14;
            // 
            // ColorTextBox
            // 
            ColorTextBox.Location = new Point(162, 155);
            ColorTextBox.Name = "ColorTextBox";
            ColorTextBox.Size = new Size(125, 27);
            ColorTextBox.TabIndex = 6;
            ColorTextBox.TextChanged += ColorTextBox_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(162, 185);
            label12.Name = "label12";
            label12.Size = new Size(68, 20);
            label12.TabIndex = 13;
            label12.Text = "Center X:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(162, 132);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 5;
            label5.Text = "Color:";
            // 
            // WidthTextBox
            // 
            WidthTextBox.Location = new Point(162, 102);
            WidthTextBox.Name = "WidthTextBox";
            WidthTextBox.Size = new Size(125, 27);
            WidthTextBox.TabIndex = 4;
            WidthTextBox.TextChanged += WidthTextBox_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(162, 79);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 3;
            label4.Text = "Width:";
            // 
            // LengthTextBox
            // 
            LengthTextBox.Location = new Point(162, 49);
            LengthTextBox.Name = "LengthTextBox";
            LengthTextBox.Size = new Size(125, 27);
            LengthTextBox.TabIndex = 2;
            LengthTextBox.TextChanged += LengthTextBox_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(162, 26);
            label3.Name = "label3";
            label3.Size = new Size(57, 20);
            label3.TabIndex = 1;
            label3.Text = "Length:";
            // 
            // ClassesRectanglesControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox3);
            Name = "ClassesRectanglesControl";
            Size = new Size(301, 453);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox3;
        private TextBox IdTextBox;
        private TextBox CenterYTextBox;
        private Label label13;
        private ListBox RectanglesListBox;
        private Label label11;
        private Button FindRectangleBtn;
        private TextBox CenterXTextBox;
        private TextBox ColorTextBox;
        private Label label12;
        private Label label5;
        private TextBox WidthTextBox;
        private Label label4;
        private TextBox LengthTextBox;
        private Label label3;
    }
}
