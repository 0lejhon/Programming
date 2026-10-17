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
            CustomerPanel = new Panel();
            AddressCustomerTextBox = new TextBox();
            label4 = new Label();
            NameCustomerTextBox = new TextBox();
            label3 = new Label();
            IDCustomerTextBox = new TextBox();
            label1 = new Label();
            CustomersGroupBox.SuspendLayout();
            SelectedCustomerGroupBox.SuspendLayout();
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
            CustomersGroupBox.Size = new Size(450, 742);
            CustomersGroupBox.TabIndex = 2;
            CustomersGroupBox.TabStop = false;
            CustomersGroupBox.Text = "Customers";
            // 
            // CustomersRemoveBtn
            // 
            CustomersRemoveBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersRemoveBtn.Location = new Point(295, 656);
            CustomersRemoveBtn.Name = "CustomersRemoveBtn";
            CustomersRemoveBtn.Size = new Size(155, 73);
            CustomersRemoveBtn.TabIndex = 2;
            CustomersRemoveBtn.Text = "Remove";
            CustomersRemoveBtn.UseVisualStyleBackColor = true;
            CustomersRemoveBtn.Click += CustomersRemoveBtn_Click;
            // 
            // CustomersAddBtn
            // 
            CustomersAddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersAddBtn.Location = new Point(6, 656);
            CustomersAddBtn.Name = "CustomersAddBtn";
            CustomersAddBtn.Size = new Size(155, 73);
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
            CustomersListBox.Size = new Size(438, 624);
            CustomersListBox.TabIndex = 0;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // SelectedCustomerGroupBox
            // 
            SelectedCustomerGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SelectedCustomerGroupBox.Controls.Add(CustomerPanel);
            SelectedCustomerGroupBox.Controls.Add(AddressCustomerTextBox);
            SelectedCustomerGroupBox.Controls.Add(label4);
            SelectedCustomerGroupBox.Controls.Add(NameCustomerTextBox);
            SelectedCustomerGroupBox.Controls.Add(label3);
            SelectedCustomerGroupBox.Controls.Add(IDCustomerTextBox);
            SelectedCustomerGroupBox.Controls.Add(label1);
            SelectedCustomerGroupBox.Location = new Point(459, 3);
            SelectedCustomerGroupBox.Name = "SelectedCustomerGroupBox";
            SelectedCustomerGroupBox.Size = new Size(400, 735);
            SelectedCustomerGroupBox.TabIndex = 3;
            SelectedCustomerGroupBox.TabStop = false;
            SelectedCustomerGroupBox.Text = "Selected Item";
            // 
            // CustomerPanel
            // 
            CustomerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomerPanel.Location = new Point(0, 286);
            CustomerPanel.Name = "CustomerPanel";
            CustomerPanel.Size = new Size(394, 443);
            CustomerPanel.TabIndex = 8;
            // 
            // AddressCustomerTextBox
            // 
            AddressCustomerTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AddressCustomerTextBox.Location = new Point(17, 175);
            AddressCustomerTextBox.Multiline = true;
            AddressCustomerTextBox.Name = "AddressCustomerTextBox";
            AddressCustomerTextBox.Size = new Size(377, 105);
            AddressCustomerTextBox.TabIndex = 7;
            AddressCustomerTextBox.TextChanged += AddressCustomerTextBox_TextChanged;
            AddressCustomerTextBox.Leave += AddressCustomerTextBox_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 152);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 6;
            label4.Text = "Address:";
            // 
            // NameCustomerTextBox
            // 
            NameCustomerTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            NameCustomerTextBox.Location = new Point(17, 109);
            NameCustomerTextBox.Name = "NameCustomerTextBox";
            NameCustomerTextBox.Size = new Size(377, 27);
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
            IDCustomerTextBox.Location = new Point(77, 46);
            IDCustomerTextBox.Name = "IDCustomerTextBox";
            IDCustomerTextBox.ReadOnly = true;
            IDCustomerTextBox.Size = new Size(160, 27);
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
            Size = new Size(864, 742);
            CustomersGroupBox.ResumeLayout(false);
            SelectedCustomerGroupBox.ResumeLayout(false);
            SelectedCustomerGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox CostTextBox;
        private GroupBox CustomersGroupBox;
        private Button CustomersRemoveBtn;
        private Button CustomersAddBtn;
        private ListBox CustomersListBox;
        private GroupBox SelectedCustomerGroupBox;
        private TextBox AddressCustomerTextBox;
        private Label label4;
        private TextBox NameCustomerTextBox;
        private Label label3;
        private Label label2;
        private TextBox IDCustomerTextBox;
        private Label label1;
        private Panel CustomerPanel;
    }
}
