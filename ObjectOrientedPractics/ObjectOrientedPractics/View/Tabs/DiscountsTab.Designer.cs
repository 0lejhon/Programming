namespace ObjectOrientedPractics.View.Tabs
{
    partial class DiscountsTab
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
            InfoLabel = new Label();
            CalculateBtn = new Button();
            ApplyBtn = new Button();
            UpdateBtn = new Button();
            label1 = new Label();
            ProductsAmountLabel = new Label();
            label2 = new Label();
            DiscountAmountLabel = new Label();
            SuspendLayout();
            // 
            // InfoLabel
            // 
            InfoLabel.AutoSize = true;
            InfoLabel.Location = new Point(13, 14);
            InfoLabel.Name = "InfoLabel";
            InfoLabel.Size = new Size(226, 20);
            InfoLabel.TabIndex = 0;
            InfoLabel.Text = "Info: Накопительная - 0 баллов";
            // 
            // CalculateBtn
            // 
            CalculateBtn.Location = new Point(23, 49);
            CalculateBtn.Name = "CalculateBtn";
            CalculateBtn.Size = new Size(128, 51);
            CalculateBtn.TabIndex = 1;
            CalculateBtn.Text = "Calculate";
            CalculateBtn.UseVisualStyleBackColor = true;
            CalculateBtn.Click += CalculateBtn_Click;
            // 
            // ApplyBtn
            // 
            ApplyBtn.Location = new Point(157, 49);
            ApplyBtn.Name = "ApplyBtn";
            ApplyBtn.Size = new Size(128, 51);
            ApplyBtn.TabIndex = 2;
            ApplyBtn.Text = "Apply";
            ApplyBtn.UseVisualStyleBackColor = true;
            ApplyBtn.Click += ApplyBtn_Click;
            // 
            // UpdateBtn
            // 
            UpdateBtn.Location = new Point(291, 49);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.Size = new Size(128, 51);
            UpdateBtn.TabIndex = 3;
            UpdateBtn.Text = "Update";
            UpdateBtn.UseVisualStyleBackColor = true;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(503, 14);
            label1.Name = "label1";
            label1.Size = new Size(148, 23);
            label1.TabIndex = 4;
            label1.Text = "Products Amount:";
            // 
            // ProductsAmountLabel
            // 
            ProductsAmountLabel.AutoSize = true;
            ProductsAmountLabel.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            ProductsAmountLabel.Location = new Point(507, 47);
            ProductsAmountLabel.Name = "ProductsAmountLabel";
            ProductsAmountLabel.Size = new Size(115, 37);
            ProductsAmountLabel.TabIndex = 5;
            ProductsAmountLabel.Text = "4999,90";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(503, 93);
            label2.Name = "label2";
            label2.Size = new Size(148, 23);
            label2.TabIndex = 6;
            label2.Text = "Discount Amount:";
            // 
            // DiscountAmountLabel
            // 
            DiscountAmountLabel.AutoSize = true;
            DiscountAmountLabel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            DiscountAmountLabel.Location = new Point(595, 128);
            DiscountAmountLabel.Name = "DiscountAmountLabel";
            DiscountAmountLabel.Size = new Size(54, 32);
            DiscountAmountLabel.TabIndex = 7;
            DiscountAmountLabel.Text = "499";
            // 
            // DiscountsTab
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
            Name = "DiscountsTab";
            Size = new Size(665, 178);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label InfoLabel;
        private Button CalculateBtn;
        private Button ApplyBtn;
        private Button UpdateBtn;
        private Label label1;
        private Label ProductsAmountLabel;
        private Label label2;
        private Label DiscountAmountLabel;
    }
}
