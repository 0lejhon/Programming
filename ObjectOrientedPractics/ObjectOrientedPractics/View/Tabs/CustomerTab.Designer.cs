namespace ObjectOrientedPractics.View.Tabs
{
    partial class CustomerTab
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
            CustomersGroupBox = new GroupBox();
            CustomersRemoveBtn = new Button();
            CustomersAddBtn = new Button();
            CustomersListBox = new ListBox();
            SelectedCustomerGroupBox = new GroupBox();
            button1 = new Button();
            groupBox1 = new GroupBox();
            RemoveDiscountsBtn = new Button();
            AddDiscountsBtn = new Button();
            DiscountsListBox = new ListBox();
            IsPriorityCheckBox = new CheckBox();
            addressControl1 = new AddressControl();
            NameCustomerTextBox = new TextBox();
            label3 = new Label();
            IDCustomerTextBox = new TextBox();
            label1 = new Label();
            CustomersGroupBox.SuspendLayout();
            SelectedCustomerGroupBox.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // CustomersGroupBox
            // 
            CustomersGroupBox.Controls.Add(CustomersRemoveBtn);
            CustomersGroupBox.Controls.Add(CustomersAddBtn);
            CustomersGroupBox.Controls.Add(CustomersListBox);
            CustomersGroupBox.Dock = DockStyle.Left;
            CustomersGroupBox.Location = new Point(0, 0);
            CustomersGroupBox.Name = "CustomersGroupBox";
            CustomersGroupBox.Size = new Size(450, 814);
            CustomersGroupBox.TabIndex = 2;
            CustomersGroupBox.TabStop = false;
            CustomersGroupBox.Text = "Customers";
            // 
            // CustomersRemoveBtn
            // 
            CustomersRemoveBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersRemoveBtn.Location = new Point(289, 645);
            CustomersRemoveBtn.Name = "CustomersRemoveBtn";
            CustomersRemoveBtn.Size = new Size(155, 140);
            CustomersRemoveBtn.TabIndex = 2;
            CustomersRemoveBtn.Text = "Remove";
            CustomersRemoveBtn.UseVisualStyleBackColor = true;
            CustomersRemoveBtn.Click += CustomersRemoveBtn_Click;
            // 
            // CustomersAddBtn
            // 
            CustomersAddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersAddBtn.Location = new Point(6, 645);
            CustomersAddBtn.Name = "CustomersAddBtn";
            CustomersAddBtn.Size = new Size(155, 140);
            CustomersAddBtn.TabIndex = 1;
            CustomersAddBtn.Text = "Add";
            CustomersAddBtn.UseVisualStyleBackColor = true;
            CustomersAddBtn.Click += CustomersAddBtn_Click;
            // 
            // CustomersListBox
            // 
            CustomersListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.Location = new Point(6, 26);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(438, 684);
            CustomersListBox.TabIndex = 0;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // SelectedCustomerGroupBox
            // 
            SelectedCustomerGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SelectedCustomerGroupBox.Controls.Add(button1);
            SelectedCustomerGroupBox.Controls.Add(groupBox1);
            SelectedCustomerGroupBox.Controls.Add(IsPriorityCheckBox);
            SelectedCustomerGroupBox.Controls.Add(addressControl1);
            SelectedCustomerGroupBox.Controls.Add(NameCustomerTextBox);
            SelectedCustomerGroupBox.Controls.Add(label3);
            SelectedCustomerGroupBox.Controls.Add(IDCustomerTextBox);
            SelectedCustomerGroupBox.Controls.Add(label1);
            SelectedCustomerGroupBox.Location = new Point(459, 3);
            SelectedCustomerGroupBox.Name = "SelectedCustomerGroupBox";
            SelectedCustomerGroupBox.Size = new Size(761, 807);
            SelectedCustomerGroupBox.TabIndex = 3;
            SelectedCustomerGroupBox.TabStop = false;
            SelectedCustomerGroupBox.Text = "Selected Item";
            // 
            // button1
            // 
            button1.Location = new Point(391, 764);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 10;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(RemoveDiscountsBtn);
            groupBox1.Controls.Add(AddDiscountsBtn);
            groupBox1.Controls.Add(DiscountsListBox);
            groupBox1.Location = new Point(0, 502);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(755, 205);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Discounts";
            // 
            // RemoveDiscountsBtn
            // 
            RemoveDiscountsBtn.Location = new Point(539, 108);
            RemoveDiscountsBtn.Name = "RemoveDiscountsBtn";
            RemoveDiscountsBtn.Size = new Size(134, 65);
            RemoveDiscountsBtn.TabIndex = 11;
            RemoveDiscountsBtn.Text = "Remove";
            RemoveDiscountsBtn.UseVisualStyleBackColor = true;
            RemoveDiscountsBtn.Click += RemoveDiscountsBtn_Click;
            // 
            // AddDiscountsBtn
            // 
            AddDiscountsBtn.Location = new Point(539, 26);
            AddDiscountsBtn.Name = "AddDiscountsBtn";
            AddDiscountsBtn.Size = new Size(134, 65);
            AddDiscountsBtn.TabIndex = 10;
            AddDiscountsBtn.Text = "Add";
            AddDiscountsBtn.UseVisualStyleBackColor = true;
            AddDiscountsBtn.Click += AddDiscountsBtn_Click;
            // 
            // DiscountsListBox
            // 
            DiscountsListBox.FormattingEnabled = true;
            DiscountsListBox.Location = new Point(17, 26);
            DiscountsListBox.Name = "DiscountsListBox";
            DiscountsListBox.Size = new Size(507, 164);
            DiscountsListBox.TabIndex = 0;
            // 
            // IsPriorityCheckBox
            // 
            IsPriorityCheckBox.AutoSize = true;
            IsPriorityCheckBox.Location = new Point(17, 119);
            IsPriorityCheckBox.Name = "IsPriorityCheckBox";
            IsPriorityCheckBox.Size = new Size(92, 24);
            IsPriorityCheckBox.TabIndex = 8;
            IsPriorityCheckBox.Text = "Is Priority";
            IsPriorityCheckBox.UseVisualStyleBackColor = true;
            IsPriorityCheckBox.CheckedChanged += IsPriorityCheckBox_CheckedChanged;
            // 
            // addressControl1
            // 
            addressControl1.Location = new Point(0, 157);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(766, 339);
            addressControl1.TabIndex = 6;
            // 
            // NameCustomerTextBox
            // 
            NameCustomerTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            NameCustomerTextBox.Location = new Point(111, 86);
            NameCustomerTextBox.Name = "NameCustomerTextBox";
            NameCustomerTextBox.Size = new Size(531, 27);
            NameCustomerTextBox.TabIndex = 5;
            NameCustomerTextBox.TextChanged += NameCustomerTextBox_TextChanged;
            NameCustomerTextBox.Leave += NameCustomerTextBox_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 86);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 4;
            label3.Text = "Full Name:";
            // 
            // IDCustomerTextBox
            // 
            IDCustomerTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IDCustomerTextBox.Location = new Point(111, 46);
            IDCustomerTextBox.Name = "IDCustomerTextBox";
            IDCustomerTextBox.ReadOnly = true;
            IDCustomerTextBox.Size = new Size(280, 27);
            IDCustomerTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 46);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // CustomerTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(CustomersGroupBox);
            Controls.Add(SelectedCustomerGroupBox);
            Name = "CustomerTab";
            Size = new Size(1225, 814);
            CustomersGroupBox.ResumeLayout(false);
            SelectedCustomerGroupBox.ResumeLayout(false);
            SelectedCustomerGroupBox.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox CostTextBox;
        private GroupBox CustomersGroupBox;
        private Button CustomersRemoveBtn;
        private Button CustomersAddBtn;
        private ListBox CustomersListBox;
        private GroupBox SelectedCustomerGroupBox;
        private TextBox NameCustomerTextBox;
        private Label label3;
        private Label label2;
        private TextBox IDCustomerTextBox;
        private Label label1;
        private AddressControl addressControl1;
        private CheckBox IsPriorityCheckBox;
        private GroupBox groupBox1;
        private ListBox DiscountsListBox;
        private Button RemoveDiscountsBtn;
        private Button AddDiscountsBtn;
        private Button button1;
    }
}
