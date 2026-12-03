namespace ObjectOrientedPractics.View.Tabs
{
    partial class OrdersTab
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
            OrdersDataGridView = new DataGridView();
            label1 = new Label();
            groupBox1 = new GroupBox();
            OrdersStatusComboBox = new ComboBox();
            OrdersDateTextBox = new TextBox();
            OrdersIdTextBox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            addressControl1 = new AddressControl();
            groupBox2 = new GroupBox();
            OrderTotalLabel = new Label();
            label5 = new Label();
            OrdersItemsListBox = new ListBox();
            DeliveryPanel = new Panel();
            DeliveryTimeComboBox = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            OrderDiscountAmountLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            DeliveryPanel.SuspendLayout();
            SuspendLayout();
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Location = new Point(3, 39);
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.RowHeadersWidth = 51;
            OrdersDataGridView.Size = new Size(495, 702);
            OrdersDataGridView.TabIndex = 0;
            OrdersDataGridView.SelectionChanged += OrdersDataGridView_SelectionChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 13);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 1;
            label1.Text = "Orders";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(OrdersStatusComboBox);
            groupBox1.Controls.Add(OrdersDateTextBox);
            groupBox1.Controls.Add(OrdersIdTextBox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(504, 13);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(353, 147);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selected Order";
            // 
            // OrdersStatusComboBox
            // 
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
            // addressControl1
            // 
            addressControl1.Location = new Point(504, 166);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(724, 337);
            addressControl1.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(OrderDiscountAmountLabel);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(OrderTotalLabel);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(OrdersItemsListBox);
            groupBox2.Location = new Point(504, 509);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(724, 229);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Order Items";
            // 
            // OrderTotalLabel
            // 
            OrderTotalLabel.AutoSize = true;
            OrderTotalLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            OrderTotalLabel.Location = new Point(639, 164);
            OrderTotalLabel.Name = "OrderTotalLabel";
            OrderTotalLabel.Size = new Size(56, 37);
            OrderTotalLabel.TabIndex = 2;
            OrderTotalLabel.Text = "0.0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(650, 130);
            label5.Name = "label5";
            label5.Size = new Size(45, 20);
            label5.TabIndex = 1;
            label5.Text = "Total:";
            // 
            // OrdersItemsListBox
            // 
            OrdersItemsListBox.FormattingEnabled = true;
            OrdersItemsListBox.Location = new Point(6, 26);
            OrdersItemsListBox.Name = "OrdersItemsListBox";
            OrdersItemsListBox.Size = new Size(718, 84);
            OrdersItemsListBox.TabIndex = 0;
            // 
            // DeliveryPanel
            // 
            DeliveryPanel.Controls.Add(DeliveryTimeComboBox);
            DeliveryPanel.Controls.Add(label6);
            DeliveryPanel.Location = new Point(863, 25);
            DeliveryPanel.Name = "DeliveryPanel";
            DeliveryPanel.Size = new Size(365, 135);
            DeliveryPanel.TabIndex = 5;
            DeliveryPanel.Visible = false;
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(112, 17);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(241, 28);
            DeliveryTimeComboBox.TabIndex = 3;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 21);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 2;
            label6.Text = "Delivery Time:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 130);
            label7.Name = "label7";
            label7.Size = new Size(127, 20);
            label7.TabIndex = 3;
            label7.Text = "Discount Amount:";
            // 
            // OrderDiscountAmountLabel
            // 
            OrderDiscountAmountLabel.AutoSize = true;
            OrderDiscountAmountLabel.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OrderDiscountAmountLabel.Location = new Point(19, 170);
            OrderDiscountAmountLabel.Name = "OrderDiscountAmountLabel";
            OrderDiscountAmountLabel.Size = new Size(53, 31);
            OrderDiscountAmountLabel.TabIndex = 4;
            OrderDiscountAmountLabel.Text = "499";
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DeliveryPanel);
            Controls.Add(groupBox2);
            Controls.Add(addressControl1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(OrdersDataGridView);
            Name = "OrdersTab";
            Size = new Size(1231, 741);
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            DeliveryPanel.ResumeLayout(false);
            DeliveryPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView OrdersDataGridView;
        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox OrdersDateTextBox;
        private TextBox OrdersIdTextBox;
        private ComboBox OrdersStatusComboBox;
        private AddressControl addressControl1;
        private GroupBox groupBox2;
        private ListBox OrdersItemsListBox;
        private Label label5;
        private Label OrderTotalLabel;
        private Panel DeliveryPanel;
        private ComboBox DeliveryTimeComboBox;
        private Label label6;
        private Label label7;
        private Label OrderDiscountAmountLabel;
    }
}
