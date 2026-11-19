namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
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
            ClearOrderBtn = new Button();
            RemoveOrderBtn = new Button();
            AddOrderBtn = new Button();
            OrderAmountLabel = new Label();
            label5 = new Label();
            OrdersItemsListBox = new ListBox();
            addressControl1 = new AddressControl();
            groupBox1 = new GroupBox();
            OrdersStatusComboBox = new ComboBox();
            OrdersDateTextBox = new TextBox();
            OrdersIdTextBox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            DeliveryTimeComboBox = new ComboBox();
            label1 = new Label();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ClearOrderBtn);
            groupBox2.Controls.Add(RemoveOrderBtn);
            groupBox2.Controls.Add(AddOrderBtn);
            groupBox2.Controls.Add(OrderAmountLabel);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(OrdersItemsListBox);
            groupBox2.Location = new Point(20, 510);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(724, 229);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Order Items";
            // 
            // ClearOrderBtn
            // 
            ClearOrderBtn.Location = new Point(435, 168);
            ClearOrderBtn.Name = "ClearOrderBtn";
            ClearOrderBtn.Size = new Size(133, 55);
            ClearOrderBtn.TabIndex = 5;
            ClearOrderBtn.Text = "Clear Order";
            ClearOrderBtn.UseVisualStyleBackColor = true;
            ClearOrderBtn.Click += ClearOrderBtn_Click;
            // 
            // RemoveOrderBtn
            // 
            RemoveOrderBtn.Location = new Point(156, 168);
            RemoveOrderBtn.Name = "RemoveOrderBtn";
            RemoveOrderBtn.Size = new Size(133, 55);
            RemoveOrderBtn.TabIndex = 4;
            RemoveOrderBtn.Text = "Remove Item";
            RemoveOrderBtn.UseVisualStyleBackColor = true;
            RemoveOrderBtn.Click += RemoveOrderBtn_Click;
            // 
            // AddOrderBtn
            // 
            AddOrderBtn.Location = new Point(17, 168);
            AddOrderBtn.Name = "AddOrderBtn";
            AddOrderBtn.Size = new Size(133, 55);
            AddOrderBtn.TabIndex = 3;
            AddOrderBtn.Text = "Add Item";
            AddOrderBtn.UseVisualStyleBackColor = true;
            AddOrderBtn.Click += AddOrderBtn_Click;
            // 
            // OrderAmountLabel
            // 
            OrderAmountLabel.AutoSize = true;
            OrderAmountLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OrderAmountLabel.Location = new Point(639, 186);
            OrderAmountLabel.Name = "OrderAmountLabel";
            OrderAmountLabel.Size = new Size(46, 31);
            OrderAmountLabel.TabIndex = 2;
            OrderAmountLabel.Text = "0.0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(659, 157);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 1;
            label5.Text = "Amount:";
            // 
            // OrdersItemsListBox
            // 
            OrdersItemsListBox.FormattingEnabled = true;
            OrdersItemsListBox.Location = new Point(6, 26);
            OrdersItemsListBox.Name = "OrdersItemsListBox";
            OrdersItemsListBox.Size = new Size(718, 124);
            OrdersItemsListBox.TabIndex = 0;
            // 
            // addressControl1
            // 
            addressControl1.Location = new Point(20, 167);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(724, 337);
            addressControl1.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(OrdersStatusComboBox);
            groupBox1.Controls.Add(OrdersDateTextBox);
            groupBox1.Controls.Add(OrdersIdTextBox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(20, 14);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(356, 147);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selected Order";
            // 
            // OrdersStatusComboBox
            // 
            OrdersStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            OrdersStatusComboBox.FormattingEnabled = true;
            OrdersStatusComboBox.Location = new Point(91, 100);
            OrdersStatusComboBox.Name = "OrdersStatusComboBox";
            OrdersStatusComboBox.Size = new Size(256, 28);
            OrdersStatusComboBox.TabIndex = 5;
            OrdersStatusComboBox.SelectedIndexChanged += OrdersStatusComboBox_SelectedIndexChanged;
            // 
            // OrdersDateTextBox
            // 
            OrdersDateTextBox.Location = new Point(91, 63);
            OrdersDateTextBox.Name = "OrdersDateTextBox";
            OrdersDateTextBox.ReadOnly = true;
            OrdersDateTextBox.Size = new Size(256, 27);
            OrdersDateTextBox.TabIndex = 4;
            // 
            // OrdersIdTextBox
            // 
            OrdersIdTextBox.Location = new Point(91, 26);
            OrdersIdTextBox.Name = "OrdersIdTextBox";
            OrdersIdTextBox.ReadOnly = true;
            OrdersIdTextBox.Size = new Size(256, 27);
            OrdersIdTextBox.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 108);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 2;
            label4.Text = "Status:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 63);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 1;
            label3.Text = "Created:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 26);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 0;
            label2.Text = "ID:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(DeliveryTimeComboBox);
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(382, 17);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(362, 144);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Priority Options";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(115, 26);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(241, 28);
            DeliveryTimeComboBox.TabIndex = 1;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 30);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 0;
            label1.Text = "Delivery Time:";
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(addressControl1);
            Controls.Add(groupBox1);
            Name = "PriorityOrdersTab";
            Size = new Size(1231, 741);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Label OrderAmountLabel;
        private Label label5;
        private ListBox OrdersItemsListBox;
        private AddressControl addressControl1;
        private GroupBox groupBox1;
        private ComboBox OrdersStatusComboBox;
        private TextBox OrdersDateTextBox;
        private TextBox OrdersIdTextBox;
        private Label label4;
        private Label label3;
        private Label label2;
        private GroupBox groupBox3;
        private Label label1;
        private ComboBox DeliveryTimeComboBox;
        private Button AddOrderBtn;
        private Button RemoveOrderBtn;
        private Button ClearOrderBtn;
    }
}
