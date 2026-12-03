namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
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
            label1 = new Label();
            CartItemsListBox = new ListBox();
            CartAddBtn = new Button();
            label2 = new Label();
            CartCustomerComboBox = new ComboBox();
            label3 = new Label();
            CartListBox = new ListBox();
            label4 = new Label();
            AmountLabel = new Label();
            CreateOrderBtn = new Button();
            RemoveItemBtn = new Button();
            ClearBtn = new Button();
            groupBox1 = new GroupBox();
            DiscountAmountLabel = new Label();
            label5 = new Label();
            DiscountsCheckedListBox = new CheckedListBox();
            label6 = new Label();
            TotalLabel = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 16);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Items";
            // 
            // CartItemsListBox
            // 
            CartItemsListBox.FormattingEnabled = true;
            CartItemsListBox.Location = new Point(3, 39);
            CartItemsListBox.Name = "CartItemsListBox";
            CartItemsListBox.Size = new Size(355, 644);
            CartItemsListBox.TabIndex = 1;
            // 
            // CartAddBtn
            // 
            CartAddBtn.Location = new Point(3, 689);
            CartAddBtn.Name = "CartAddBtn";
            CartAddBtn.Size = new Size(107, 49);
            CartAddBtn.TabIndex = 2;
            CartAddBtn.Text = "Add to Cart";
            CartAddBtn.UseVisualStyleBackColor = true;
            CartAddBtn.Click += CartAddBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(383, 39);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 3;
            label2.Text = "Customer:";
            // 
            // CartCustomerComboBox
            // 
            CartCustomerComboBox.FormattingEnabled = true;
            CartCustomerComboBox.Location = new Point(464, 39);
            CartCustomerComboBox.Name = "CartCustomerComboBox";
            CartCustomerComboBox.Size = new Size(382, 28);
            CartCustomerComboBox.TabIndex = 4;
            CartCustomerComboBox.SelectedIndexChanged += CartCustomerComboBox_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(383, 91);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 5;
            label3.Text = "Cart:";
            // 
            // CartListBox
            // 
            CartListBox.FormattingEnabled = true;
            CartListBox.Location = new Point(383, 114);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(463, 244);
            CartListBox.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(781, 374);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 7;
            label4.Text = "Amount:";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Arial", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(767, 403);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(44, 27);
            AmountLabel.TabIndex = 8;
            AmountLabel.Text = "0.0";
            // 
            // CreateOrderBtn
            // 
            CreateOrderBtn.Location = new Point(383, 451);
            CreateOrderBtn.Name = "CreateOrderBtn";
            CreateOrderBtn.Size = new Size(135, 53);
            CreateOrderBtn.TabIndex = 9;
            CreateOrderBtn.Text = "Create Order";
            CreateOrderBtn.UseVisualStyleBackColor = true;
            CreateOrderBtn.Click += CreateOrderBtn_Click;
            // 
            // RemoveItemBtn
            // 
            RemoveItemBtn.Location = new Point(570, 451);
            RemoveItemBtn.Name = "RemoveItemBtn";
            RemoveItemBtn.Size = new Size(135, 53);
            RemoveItemBtn.TabIndex = 10;
            RemoveItemBtn.Text = "Remove Item";
            RemoveItemBtn.UseVisualStyleBackColor = true;
            RemoveItemBtn.Click += RemoveItemBtn_Click;
            // 
            // ClearBtn
            // 
            ClearBtn.Location = new Point(711, 451);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(135, 53);
            ClearBtn.TabIndex = 11;
            ClearBtn.Text = "Clear Cart";
            ClearBtn.UseVisualStyleBackColor = true;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(DiscountAmountLabel);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(DiscountsCheckedListBox);
            groupBox1.Location = new Point(383, 510);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(463, 173);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Discounts:";
            // 
            // DiscountAmountLabel
            // 
            DiscountAmountLabel.AutoSize = true;
            DiscountAmountLabel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            DiscountAmountLabel.Location = new Point(398, 55);
            DiscountAmountLabel.Name = "DiscountAmountLabel";
            DiscountAmountLabel.Size = new Size(54, 32);
            DiscountAmountLabel.TabIndex = 2;
            DiscountAmountLabel.Text = "499";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(328, 26);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 1;
            label5.Text = "Discount Amount:";
            // 
            // DiscountsCheckedListBox
            // 
            DiscountsCheckedListBox.CheckOnClick = true;
            DiscountsCheckedListBox.FormattingEnabled = true;
            DiscountsCheckedListBox.Location = new Point(6, 26);
            DiscountsCheckedListBox.Name = "DiscountsCheckedListBox";
            DiscountsCheckedListBox.Size = new Size(242, 136);
            DiscountsCheckedListBox.TabIndex = 0;
            DiscountsCheckedListBox.ItemCheck += DiscountsCheckedListBox_ItemCheck;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(785, 686);
            label6.Name = "label6";
            label6.Size = new Size(53, 20);
            label6.TabIndex = 13;
            label6.Text = "TOTAL:";
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalLabel.Location = new Point(725, 703);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(121, 38);
            TotalLabel.TabIndex = 14;
            TotalLabel.Text = "4500,90";
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TotalLabel);
            Controls.Add(label6);
            Controls.Add(groupBox1);
            Controls.Add(ClearBtn);
            Controls.Add(RemoveItemBtn);
            Controls.Add(CreateOrderBtn);
            Controls.Add(AmountLabel);
            Controls.Add(label4);
            Controls.Add(CartListBox);
            Controls.Add(label3);
            Controls.Add(CartCustomerComboBox);
            Controls.Add(label2);
            Controls.Add(CartAddBtn);
            Controls.Add(CartItemsListBox);
            Controls.Add(label1);
            Name = "CartsTab";
            Size = new Size(860, 741);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox CartItemsListBox;
        private Button CartAddBtn;
        private Label label2;
        private ComboBox CartCustomerComboBox;
        private Label label3;
        private ListBox CartListBox;
        private Label label4;
        private Label AmountLabel;
        private Button CreateOrderBtn;
        private Button RemoveItemBtn;
        private Button ClearBtn;
        private GroupBox groupBox1;
        private CheckedListBox DiscountsCheckedListBox;
        private Label label5;
        private Label DiscountAmountLabel;
        private Label label6;
        private Label TotalLabel;
    }
}
