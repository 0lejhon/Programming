namespace ObjectOrientedPractics.View.Tabs
{
    partial class PercentDiscountTab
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
            DiscountAmountLabel = new Label();
            label2 = new Label();
            ProductsAmountLabel = new Label();
            label1 = new Label();
            UpdateBtn = new Button();
            ApplyBtn = new Button();
            CalculateBtn = new Button();
            InfoLabel = new Label();
            SuspendLayout();
            // 
            // DiscountAmountLabel
            // 
            DiscountAmountLabel.AutoSize = true;
            DiscountAmountLabel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            DiscountAmountLabel.Location = new Point(595, 130);
            DiscountAmountLabel.Name = "DiscountAmountLabel";
            DiscountAmountLabel.Size = new Size(54, 32);
            DiscountAmountLabel.TabIndex = 15;
            DiscountAmountLabel.Text = "499";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(503, 95);
            label2.Name = "label2";
            label2.Size = new Size(148, 23);
            label2.TabIndex = 14;
            label2.Text = "Discount Amount:";
            // 
            // ProductsAmountLabel
            // 
            ProductsAmountLabel.AutoSize = true;
            ProductsAmountLabel.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            ProductsAmountLabel.Location = new Point(507, 49);
            ProductsAmountLabel.Name = "ProductsAmountLabel";
            ProductsAmountLabel.Size = new Size(115, 37);
            ProductsAmountLabel.TabIndex = 13;
            ProductsAmountLabel.Text = "4999,90";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(503, 16);
            label1.Name = "label1";
            label1.Size = new Size(148, 23);
            label1.TabIndex = 12;
            label1.Text = "Products Amount:";
            // 
            // UpdateBtn
            // 
            UpdateBtn.Location = new Point(291, 51);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.Size = new Size(128, 51);
            UpdateBtn.TabIndex = 11;
            UpdateBtn.Text = "Update";
            UpdateBtn.UseVisualStyleBackColor = true;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // ApplyBtn
            // 
            ApplyBtn.Location = new Point(157, 51);
            ApplyBtn.Name = "ApplyBtn";
            ApplyBtn.Size = new Size(128, 51);
            ApplyBtn.TabIndex = 10;
            ApplyBtn.Text = "Apply";
            ApplyBtn.UseVisualStyleBackColor = true;
            ApplyBtn.Click += ApplyBtn_Click;
            // 
            // CalculateBtn
            // 
            CalculateBtn.Location = new Point(23, 51);
            CalculateBtn.Name = "CalculateBtn";
            CalculateBtn.Size = new Size(128, 51);
            CalculateBtn.TabIndex = 9;
            CalculateBtn.Text = "Calculate";
            CalculateBtn.UseVisualStyleBackColor = true;
            CalculateBtn.Click += CalculateBtn_Click;
            // 
            // InfoLabel
            // 
            InfoLabel.AutoSize = true;
            InfoLabel.Location = new Point(13, 16);
            InfoLabel.Name = "InfoLabel";
            InfoLabel.Size = new Size(226, 20);
            InfoLabel.TabIndex = 8;
            InfoLabel.Text = "Info: Накопительная - 0 баллов";
            // 
            // PercentDiscountTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DiscountAmountLabel);
            Controls.Add(label2);
            Controls.Add(ProductsAmountLabel);
            Controls.Add(label1);
            Controls.Add(UpdateBtn);
            Controls.Add(ApplyBtn);
            Controls.Add(CalculateBtn);
            Controls.Add(InfoLabel);
            Name = "PercentDiscountTab";
            Size = new Size(665, 178);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label DiscountAmountLabel;
        private Label label2;
        private Label ProductsAmountLabel;
        private Label label1;
        private Button UpdateBtn;
        private Button ApplyBtn;
        private Button CalculateBtn;
        private Label InfoLabel;
    }
}
