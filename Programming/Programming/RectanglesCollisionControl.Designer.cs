namespace Programming
{
    partial class RectanglesCollisionControl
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
            leftPanel = new Panel();
            LengthRectTextBox = new TextBox();
            WidthRectTextBox = new TextBox();
            CenterYRectTextBox = new TextBox();
            CenterXRectTextBox = new TextBox();
            IdRectTextBox = new TextBox();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            DeleteRectBtn = new Button();
            AddRectBtn = new Button();
            RectListBox = new ListBox();
            label14 = new Label();
            mainPanel = new Panel();
            canvasPanel = new Panel();
            leftPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.Controls.Add(LengthRectTextBox);
            leftPanel.Controls.Add(WidthRectTextBox);
            leftPanel.Controls.Add(CenterYRectTextBox);
            leftPanel.Controls.Add(CenterXRectTextBox);
            leftPanel.Controls.Add(IdRectTextBox);
            leftPanel.Controls.Add(label20);
            leftPanel.Controls.Add(label19);
            leftPanel.Controls.Add(label18);
            leftPanel.Controls.Add(label17);
            leftPanel.Controls.Add(label16);
            leftPanel.Controls.Add(label15);
            leftPanel.Controls.Add(DeleteRectBtn);
            leftPanel.Controls.Add(AddRectBtn);
            leftPanel.Controls.Add(RectListBox);
            leftPanel.Controls.Add(label14);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(292, 452);
            leftPanel.TabIndex = 16;
            // 
            // LengthRectTextBox
            // 
            LengthRectTextBox.Location = new Point(75, 381);
            LengthRectTextBox.Name = "LengthRectTextBox";
            LengthRectTextBox.Size = new Size(125, 27);
            LengthRectTextBox.TabIndex = 29;
            LengthRectTextBox.TextChanged += LengthRectTextBox_TextChanged;
            LengthRectTextBox.Leave += LengthRectTextBox_Leave;
            // 
            // WidthRectTextBox
            // 
            WidthRectTextBox.Location = new Point(75, 348);
            WidthRectTextBox.Name = "WidthRectTextBox";
            WidthRectTextBox.Size = new Size(125, 27);
            WidthRectTextBox.TabIndex = 28;
            WidthRectTextBox.TextChanged += WidthRectTextBox_TextChanged;
            WidthRectTextBox.Leave += WidthRectTextBox_Leave;
            // 
            // CenterYRectTextBox
            // 
            CenterYRectTextBox.Location = new Point(75, 321);
            CenterYRectTextBox.Name = "CenterYRectTextBox";
            CenterYRectTextBox.Size = new Size(125, 27);
            CenterYRectTextBox.TabIndex = 27;
            CenterYRectTextBox.TextChanged += CenterYRectTextBox_TextChanged;
            CenterYRectTextBox.Leave += CenterYRectTextBox_Leave;
            // 
            // CenterXRectTextBox
            // 
            CenterXRectTextBox.Location = new Point(75, 288);
            CenterXRectTextBox.Name = "CenterXRectTextBox";
            CenterXRectTextBox.Size = new Size(125, 27);
            CenterXRectTextBox.TabIndex = 26;
            CenterXRectTextBox.TextChanged += CenterXRectTextBox_TextChanged;
            CenterXRectTextBox.Leave += CenterXRectTextBox_Leave;
            // 
            // IdRectTextBox
            // 
            IdRectTextBox.Location = new Point(75, 258);
            IdRectTextBox.Name = "IdRectTextBox";
            IdRectTextBox.ReadOnly = true;
            IdRectTextBox.Size = new Size(125, 27);
            IdRectTextBox.TabIndex = 25;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(12, 381);
            label20.Name = "label20";
            label20.Size = new Size(57, 20);
            label20.TabIndex = 24;
            label20.Text = "Height:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(17, 351);
            label19.Name = "label19";
            label19.Size = new Size(52, 20);
            label19.TabIndex = 23;
            label19.Text = "Width:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(49, 321);
            label18.Name = "label18";
            label18.Size = new Size(20, 20);
            label18.TabIndex = 22;
            label18.Text = "Y:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(48, 291);
            label17.Name = "label17";
            label17.Size = new Size(21, 20);
            label17.TabIndex = 21;
            label17.Text = "X:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(44, 261);
            label16.Name = "label16";
            label16.Size = new Size(25, 20);
            label16.TabIndex = 20;
            label16.Text = "Id:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 228);
            label15.Name = "label15";
            label15.Size = new Size(139, 20);
            label15.TabIndex = 19;
            label15.Text = "Selected Rectangle:";
            // 
            // DeleteRectBtn
            // 
            DeleteRectBtn.FlatStyle = FlatStyle.Flat;
            DeleteRectBtn.Location = new Point(117, 183);
            DeleteRectBtn.Name = "DeleteRectBtn";
            DeleteRectBtn.Size = new Size(94, 29);
            DeleteRectBtn.TabIndex = 18;
            DeleteRectBtn.Text = "Delete";
            DeleteRectBtn.UseVisualStyleBackColor = true;
            DeleteRectBtn.Click += DeleteRectBtn_Click;
            // 
            // AddRectBtn
            // 
            AddRectBtn.FlatStyle = FlatStyle.Flat;
            AddRectBtn.Location = new Point(17, 183);
            AddRectBtn.Name = "AddRectBtn";
            AddRectBtn.Size = new Size(94, 29);
            AddRectBtn.TabIndex = 17;
            AddRectBtn.Text = "Add";
            AddRectBtn.UseVisualStyleBackColor = true;
            AddRectBtn.Click += AddRectBtn_Click;
            // 
            // RectListBox
            // 
            RectListBox.FormattingEnabled = true;
            RectListBox.Location = new Point(0, 20);
            RectListBox.Name = "RectListBox";
            RectListBox.Size = new Size(285, 144);
            RectListBox.TabIndex = 16;
            RectListBox.SelectedIndexChanged += RectListBox_SelectedIndexChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(0, 0);
            label14.Name = "label14";
            label14.Size = new Size(84, 20);
            label14.TabIndex = 15;
            label14.Text = "Rectangles:";
            // 
            // mainPanel
            // 
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(canvasPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(717, 452);
            mainPanel.TabIndex = 17;
            // 
            // canvasPanel
            // 
            canvasPanel.BorderStyle = BorderStyle.FixedSingle;
            canvasPanel.Location = new Point(290, 1);
            canvasPanel.Name = "canvasPanel";
            canvasPanel.Size = new Size(421, 448);
            canvasPanel.TabIndex = 0;
            // 
            // RectanglesCollisionControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(leftPanel);
            Controls.Add(mainPanel);
            Name = "RectanglesCollisionControl";
            Size = new Size(717, 452);
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel leftPanel;
        private TextBox LengthRectTextBox;
        private TextBox WidthRectTextBox;
        private TextBox CenterYRectTextBox;
        private TextBox CenterXRectTextBox;
        private TextBox IdRectTextBox;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Button DeleteRectBtn;
        private Button AddRectBtn;
        private ListBox RectListBox;
        private Label label14;
        private Panel mainPanel;
        private Panel canvasPanel;
    }
}
