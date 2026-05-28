namespace ContactApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            ContactsListBox = new ListBox();
            groupBox1 = new GroupBox();
            VKTextBox = new TextBox();
            label4 = new Label();
            PhoneTextBox = new TextBox();
            label3 = new Label();
            BirthDTP = new DateTimePicker();
            label2 = new Label();
            NameTextBox = new TextBox();
            label1 = new Label();
            AddBtn = new Button();
            EditBtn = new Button();
            DeleteBtn = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // ContactsListBox
            // 
            ContactsListBox.FormattingEnabled = true;
            ContactsListBox.Location = new Point(3, 3);
            ContactsListBox.Name = "ContactsListBox";
            ContactsListBox.Size = new Size(282, 404);
            ContactsListBox.TabIndex = 0;
            ContactsListBox.SelectedIndexChanged += ContactsListBox_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(VKTextBox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(PhoneTextBox);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(BirthDTP);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(NameTextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(308, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(487, 205);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selected Contact";
            // 
            // VKTextBox
            // 
            VKTextBox.Location = new Point(120, 150);
            VKTextBox.Name = "VKTextBox";
            VKTextBox.Size = new Size(199, 27);
            VKTextBox.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 153);
            label4.Name = "label4";
            label4.Size = new Size(30, 20);
            label4.TabIndex = 6;
            label4.Text = "VK:";
            // 
            // PhoneTextBox
            // 
            PhoneTextBox.Location = new Point(120, 111);
            PhoneTextBox.Name = "PhoneTextBox";
            PhoneTextBox.Size = new Size(199, 27);
            PhoneTextBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 114);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 4;
            label3.Text = "Phone:";
            // 
            // BirthDTP
            // 
            BirthDTP.Location = new Point(120, 67);
            BirthDTP.Name = "BirthDTP";
            BirthDTP.Size = new Size(199, 27);
            BirthDTP.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 72);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 2;
            label2.Text = "Date of Birth:";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(120, 29);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(347, 27);
            NameTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 32);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Full Name:";
            // 
            // AddBtn
            // 
            AddBtn.Location = new Point(12, 413);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(76, 29);
            AddBtn.TabIndex = 2;
            AddBtn.Text = "Add";
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            // 
            // EditBtn
            // 
            EditBtn.Location = new Point(103, 413);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(83, 29);
            EditBtn.TabIndex = 3;
            EditBtn.Text = "Edit";
            EditBtn.UseVisualStyleBackColor = true;
            EditBtn.Click += EditBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Location = new Point(198, 413);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(78, 29);
            DeleteBtn.TabIndex = 4;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DeleteBtn);
            Controls.Add(EditBtn);
            Controls.Add(AddBtn);
            Controls.Add(groupBox1);
            Controls.Add(ContactsListBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "ContactApp";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListBox ContactsListBox;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox NameTextBox;
        private Label label2;
        private DateTimePicker BirthDTP;
        private Label label3;
        private TextBox PhoneTextBox;
        private Label label4;
        private TextBox VKTextBox;
        private Button AddBtn;
        private Button EditBtn;
        private Button DeleteBtn;
    }
}
