namespace ObjectOrientedPractics.View.Tabs
{
    partial class ItemsTab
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
            ItemsGroupBox = new GroupBox();
            SortComboBox = new ComboBox();
            label7 = new Label();
            SearchTextBox = new TextBox();
            label6 = new Label();
            ItemsRemoveBtn = new Button();
            ItemsAddBtn = new Button();
            ItemsListBox = new ListBox();
            SelectedItemGroupBox = new GroupBox();
            CategoryComboBox = new ComboBox();
            label5 = new Label();
            InfoTextBox = new TextBox();
            label4 = new Label();
            NameTextBox = new TextBox();
            label3 = new Label();
            CostTextBox = new TextBox();
            label2 = new Label();
            IDTextBox = new TextBox();
            label1 = new Label();
            ItemsGroupBox.SuspendLayout();
            SelectedItemGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // ItemsGroupBox
            // 
            ItemsGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ItemsGroupBox.Controls.Add(SortComboBox);
            ItemsGroupBox.Controls.Add(label7);
            ItemsGroupBox.Controls.Add(SearchTextBox);
            ItemsGroupBox.Controls.Add(label6);
            ItemsGroupBox.Controls.Add(ItemsRemoveBtn);
            ItemsGroupBox.Controls.Add(ItemsAddBtn);
            ItemsGroupBox.Controls.Add(ItemsListBox);
            ItemsGroupBox.Location = new Point(0, 0);
            ItemsGroupBox.Name = "ItemsGroupBox";
            ItemsGroupBox.Size = new Size(860, 741);
            ItemsGroupBox.TabIndex = 0;
            ItemsGroupBox.TabStop = false;
            ItemsGroupBox.Text = "Items";
            // 
            // SortComboBox
            // 
            SortComboBox.FormattingEnabled = true;
            SortComboBox.Location = new Point(111, 612);
            SortComboBox.Name = "SortComboBox";
            SortComboBox.Size = new Size(333, 28);
            SortComboBox.TabIndex = 6;
            SortComboBox.SelectedIndexChanged += SortComboBox_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(33, 615);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 5;
            label7.Text = "Order by:";
            // 
            // SearchTextBox
            // 
            SearchTextBox.Location = new Point(79, 42);
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.Size = new Size(365, 27);
            SearchTextBox.TabIndex = 4;
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 45);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 3;
            label6.Text = "Find:";
            // 
            // ItemsRemoveBtn
            // 
            ItemsRemoveBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ItemsRemoveBtn.Location = new Point(295, 656);
            ItemsRemoveBtn.Name = "ItemsRemoveBtn";
            ItemsRemoveBtn.Size = new Size(155, 73);
            ItemsRemoveBtn.TabIndex = 2;
            ItemsRemoveBtn.Text = "Remove";
            ItemsRemoveBtn.UseVisualStyleBackColor = true;
            ItemsRemoveBtn.Click += ItemsRemoveBtn_Click;
            // 
            // ItemsAddBtn
            // 
            ItemsAddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ItemsAddBtn.Location = new Point(6, 656);
            ItemsAddBtn.Name = "ItemsAddBtn";
            ItemsAddBtn.Size = new Size(155, 73);
            ItemsAddBtn.TabIndex = 1;
            ItemsAddBtn.Text = "Add";
            ItemsAddBtn.UseVisualStyleBackColor = true;
            ItemsAddBtn.Click += ItemsAddBtn_Click;
            // 
            // ItemsListBox
            // 
            ItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.Location = new Point(6, 86);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(438, 504);
            ItemsListBox.TabIndex = 0;
            ItemsListBox.SelectedIndexChanged += ItemsListBox_SelectedIndexChanged;
            // 
            // SelectedItemGroupBox
            // 
            SelectedItemGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SelectedItemGroupBox.Controls.Add(CategoryComboBox);
            SelectedItemGroupBox.Controls.Add(label5);
            SelectedItemGroupBox.Controls.Add(InfoTextBox);
            SelectedItemGroupBox.Controls.Add(label4);
            SelectedItemGroupBox.Controls.Add(NameTextBox);
            SelectedItemGroupBox.Controls.Add(label3);
            SelectedItemGroupBox.Controls.Add(CostTextBox);
            SelectedItemGroupBox.Controls.Add(label2);
            SelectedItemGroupBox.Controls.Add(IDTextBox);
            SelectedItemGroupBox.Controls.Add(label1);
            SelectedItemGroupBox.Location = new Point(459, 3);
            SelectedItemGroupBox.Name = "SelectedItemGroupBox";
            SelectedItemGroupBox.Size = new Size(400, 735);
            SelectedItemGroupBox.TabIndex = 1;
            SelectedItemGroupBox.TabStop = false;
            SelectedItemGroupBox.Text = "Selected Item";
            // 
            // CategoryComboBox
            // 
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Location = new Point(104, 144);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(160, 28);
            CategoryComboBox.TabIndex = 9;
            CategoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 152);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 8;
            label5.Text = "Category:";
            // 
            // InfoTextBox
            // 
            InfoTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            InfoTextBox.Location = new Point(17, 407);
            InfoTextBox.Multiline = true;
            InfoTextBox.Name = "InfoTextBox";
            InfoTextBox.Size = new Size(364, 194);
            InfoTextBox.TabIndex = 7;
            InfoTextBox.TextChanged += InfoTextBox_TextChanged;
            InfoTextBox.Leave += InfoTextBox_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 375);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 6;
            label4.Text = "Description:";
            // 
            // NameTextBox
            // 
            NameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            NameTextBox.Location = new Point(17, 243);
            NameTextBox.Multiline = true;
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(364, 98);
            NameTextBox.TabIndex = 5;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            NameTextBox.Leave += NameTextBox_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 211);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 4;
            label3.Text = "Name:";
            // 
            // CostTextBox
            // 
            CostTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CostTextBox.Location = new Point(104, 95);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(160, 27);
            CostTextBox.TabIndex = 3;
            CostTextBox.TextChanged += CostTextBox_TextChanged;
            CostTextBox.Leave += CostTextBox_Leave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 95);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 2;
            label2.Text = "Cost:";
            // 
            // IDTextBox
            // 
            IDTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IDTextBox.Location = new Point(104, 46);
            IDTextBox.Name = "IDTextBox";
            IDTextBox.ReadOnly = true;
            IDTextBox.Size = new Size(160, 27);
            IDTextBox.TabIndex = 1;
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
            // ItemsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SelectedItemGroupBox);
            Controls.Add(ItemsGroupBox);
            Name = "ItemsTab";
            Size = new Size(860, 741);
            ItemsGroupBox.ResumeLayout(false);
            ItemsGroupBox.PerformLayout();
            SelectedItemGroupBox.ResumeLayout(false);
            SelectedItemGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox ItemsGroupBox;
        private Button ItemsAddBtn;
        private ListBox ItemsListBox;
        private Button ItemsRemoveBtn;
        private GroupBox SelectedItemGroupBox;
        private Label label1;
        private TextBox IDTextBox;
        private TextBox CostTextBox;
        private Label label2;
        private Label label3;
        private TextBox InfoTextBox;
        private Label label4;
        private TextBox NameTextBox;
        private Label label5;
        private ComboBox CategoryComboBox;
        private Label label6;
        private TextBox SearchTextBox;
        private Label label7;
        private ComboBox SortComboBox;
    }
}
