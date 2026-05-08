namespace Programming
{
    partial class EnumsEnumerationsControl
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
            groupBox1 = new GroupBox();
            ValueLabel = new Label();
            IntLabel = new Label();
            EnumsListBox = new ListBox();
            ValuesListBox = new ListBox();
            EnumsLabel = new Label();
            IntTextBox = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ValueLabel);
            groupBox1.Controls.Add(IntLabel);
            groupBox1.Controls.Add(EnumsListBox);
            groupBox1.Controls.Add(ValuesListBox);
            groupBox1.Controls.Add(EnumsLabel);
            groupBox1.Controls.Add(IntTextBox);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(618, 300);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Enumerations";
            // 
            // ValueLabel
            // 
            ValueLabel.AutoSize = true;
            ValueLabel.Location = new Point(233, 32);
            ValueLabel.Name = "ValueLabel";
            ValueLabel.Size = new Size(100, 20);
            ValueLabel.TabIndex = 4;
            ValueLabel.Text = "Choose value:";
            // 
            // IntLabel
            // 
            IntLabel.AutoSize = true;
            IntLabel.Location = new Point(455, 32);
            IntLabel.Name = "IntLabel";
            IntLabel.Size = new Size(68, 20);
            IntLabel.TabIndex = 5;
            IntLabel.Text = "Int value:";
            // 
            // EnumsListBox
            // 
            EnumsListBox.FormattingEnabled = true;
            EnumsListBox.Location = new Point(17, 64);
            EnumsListBox.Name = "EnumsListBox";
            EnumsListBox.Size = new Size(200, 224);
            EnumsListBox.TabIndex = 0;
            EnumsListBox.SelectedIndexChanged += EnumsListBoxSelectedIndexChanged;
            // 
            // ValuesListBox
            // 
            ValuesListBox.FormattingEnabled = true;
            ValuesListBox.Location = new Point(233, 64);
            ValuesListBox.Name = "ValuesListBox";
            ValuesListBox.Size = new Size(200, 224);
            ValuesListBox.TabIndex = 1;
            ValuesListBox.SelectedIndexChanged += ValuesListBoxSelectedIndexChanged;
            // 
            // EnumsLabel
            // 
            EnumsLabel.AutoSize = true;
            EnumsLabel.Location = new Point(17, 32);
            EnumsLabel.Name = "EnumsLabel";
            EnumsLabel.Size = new Size(149, 20);
            EnumsLabel.TabIndex = 3;
            EnumsLabel.Text = "Choose enumaration:";
            // 
            // IntTextBox
            // 
            IntTextBox.Location = new Point(455, 64);
            IntTextBox.Name = "IntTextBox";
            IntTextBox.Size = new Size(125, 27);
            IntTextBox.TabIndex = 2;
            // 
            // EnumsEnumerationsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Name = "EnumsEnumerationsControl";
            Size = new Size(625, 311);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label ValueLabel;
        private Label IntLabel;
        private ListBox EnumsListBox;
        private ListBox ValuesListBox;
        private Label EnumsLabel;
        private TextBox IntTextBox;
    }
}
