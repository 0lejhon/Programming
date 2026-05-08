namespace Programming
{
    partial class ClassesMoviesControl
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
            groupBox4 = new GroupBox();
            RatingTextBox = new TextBox();
            label10 = new Label();
            GenreTextBox = new TextBox();
            label9 = new Label();
            MoviesListBox = new ListBox();
            FindMovieBtn = new Button();
            YearTextBox = new TextBox();
            label6 = new Label();
            DurationTextBox = new TextBox();
            label7 = new Label();
            TitleTextBox = new TextBox();
            label8 = new Label();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(RatingTextBox);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(GenreTextBox);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(MoviesListBox);
            groupBox4.Controls.Add(FindMovieBtn);
            groupBox4.Controls.Add(YearTextBox);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(DurationTextBox);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(TitleTextBox);
            groupBox4.Controls.Add(label8);
            groupBox4.Location = new Point(3, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(297, 446);
            groupBox4.TabIndex = 10;
            groupBox4.TabStop = false;
            groupBox4.Text = "Movies";
            // 
            // RatingTextBox
            // 
            RatingTextBox.Location = new Point(162, 263);
            RatingTextBox.Name = "RatingTextBox";
            RatingTextBox.Size = new Size(125, 27);
            RatingTextBox.TabIndex = 12;
            RatingTextBox.TextChanged += RatingTextBox_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(162, 240);
            label10.Name = "label10";
            label10.Size = new Size(55, 20);
            label10.TabIndex = 11;
            label10.Text = "Rating:";
            // 
            // GenreTextBox
            // 
            GenreTextBox.Location = new Point(162, 208);
            GenreTextBox.Name = "GenreTextBox";
            GenreTextBox.Size = new Size(125, 27);
            GenreTextBox.TabIndex = 10;
            GenreTextBox.TextChanged += GenreTextBox_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(162, 185);
            label9.Name = "label9";
            label9.Size = new Size(51, 20);
            label9.TabIndex = 9;
            label9.Text = "Genre:";
            // 
            // MoviesListBox
            // 
            MoviesListBox.FormattingEnabled = true;
            MoviesListBox.Location = new Point(6, 26);
            MoviesListBox.Name = "MoviesListBox";
            MoviesListBox.Size = new Size(150, 404);
            MoviesListBox.TabIndex = 8;
            MoviesListBox.SelectedIndexChanged += MoviesListBox_SelectedIndexChanged;
            // 
            // FindMovieBtn
            // 
            FindMovieBtn.BackColor = Color.Silver;
            FindMovieBtn.Location = new Point(162, 401);
            FindMovieBtn.Name = "FindMovieBtn";
            FindMovieBtn.Size = new Size(125, 29);
            FindMovieBtn.TabIndex = 7;
            FindMovieBtn.Text = "Find";
            FindMovieBtn.UseVisualStyleBackColor = false;
            FindMovieBtn.Click += FindMovieBtn_Click;
            // 
            // YearTextBox
            // 
            YearTextBox.Location = new Point(162, 155);
            YearTextBox.Name = "YearTextBox";
            YearTextBox.Size = new Size(125, 27);
            YearTextBox.TabIndex = 6;
            YearTextBox.TextChanged += YearTextBox_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(162, 132);
            label6.Name = "label6";
            label6.Size = new Size(95, 20);
            label6.TabIndex = 5;
            label6.Text = "Release year:";
            // 
            // DurationTextBox
            // 
            DurationTextBox.Location = new Point(162, 102);
            DurationTextBox.Name = "DurationTextBox";
            DurationTextBox.Size = new Size(125, 27);
            DurationTextBox.TabIndex = 4;
            DurationTextBox.TextChanged += DurationTextBox_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(162, 79);
            label7.Name = "label7";
            label7.Size = new Size(126, 20);
            label7.TabIndex = 3;
            label7.Text = "Duration minutes:";
            // 
            // TitleTextBox
            // 
            TitleTextBox.Location = new Point(162, 49);
            TitleTextBox.Name = "TitleTextBox";
            TitleTextBox.Size = new Size(125, 27);
            TitleTextBox.TabIndex = 2;
            TitleTextBox.TextChanged += TitleTextBox_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(162, 26);
            label8.Name = "label8";
            label8.Size = new Size(41, 20);
            label8.TabIndex = 1;
            label8.Text = "Title:";
            // 
            // ClassesMoviesControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox4);
            Name = "ClassesMoviesControl";
            Size = new Size(302, 453);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox4;
        private TextBox RatingTextBox;
        private Label label10;
        private TextBox GenreTextBox;
        private Label label9;
        private ListBox MoviesListBox;
        private Button FindMovieBtn;
        private TextBox YearTextBox;
        private Label label6;
        private TextBox DurationTextBox;
        private Label label7;
        private TextBox TitleTextBox;
        private Label label8;
    }
}
