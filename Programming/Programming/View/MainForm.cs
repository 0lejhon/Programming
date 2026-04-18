using Programming.Model;
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Programming
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();


            _rectangles = new Model.Rectangle[5];
            Random random = new Random();
            string[] colors = { "Red", "Orange", "Yellow", "Green", "LightBlue", "Blue", "Purple" };
            for (int i = 0; i < 5; i++)
            {
                double length = random.Next(10, 250);
                double width = random.Next(10, 150);
                string color = colors[random.Next(colors.Length)];
                double x = random.Next(0, Math.Max(1, canvasPanel.Width - (int)width));
                double y = random.Next(0, Math.Max(1, canvasPanel.Height - (int)length));

                _rectangles[i] = new Model.Rectangle(length, width, color, x, y);
            }

            RectanglesListBox.Items.AddRange(new object[] { "Rectangle 1", "Rectangle 2", "Rectangle 3", "Rectangle 4", "Rectangle 5" });

            _movies = new Movie[5];
            _movies[0] = new Movie { Title = "Dune: Part Two", DurationMinutes = 166, ReleaseYear = 2024, Genre = "Sci-Fi", Rating = 8.6 };
            _movies[1] = new Movie { Title = "Poor Things", DurationMinutes = 141, ReleaseYear = 2023, Genre = "Fantasy", Rating = 8.9 };
            _movies[2] = new Movie { Title = "Furiose: Mad Max Saga", DurationMinutes = 148, ReleaseYear = 2024, Genre = "Action", Rating = 8.0 };
            _movies[3] = new Movie { Title = "Wonka", DurationMinutes = 116, ReleaseYear = 2023, Genre = "Musical", Rating = 7.8 };
            _movies[4] = new Movie { Title = "The Holdovers", DurationMinutes = 133, ReleaseYear = 2023, Genre = "Drama", Rating = 8.5 };

            MoviesListBox.Items.AddRange(new object[] { "Movie 1", "Movie 2", "Movie 3", "Movie 4", "Movie 5" });


            _rect = new List<Model.Rectangle>();
            _rectPanels = new List<Panel>();
        }

        private Random _random = new Random();

        private TabControl tabControl1;
        private TabPage tabPage1;
        private ListBox ValuesListBox;
        private ListBox EnumsListBox;
        private TextBox IntTextBox;
        private Label ValueLabel;
        private Label EnumsLabel;
        private Label IntLabel;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private TextBox ParseTextBox;
        private Button ParseBtn;
        private GroupBox SeasonGroupBox;
        private Label label2;
        private ComboBox SeasonComboBox;
        private Button GoBTN;
        private TabPage tabPage2;
        private GroupBox groupBox3;
        private Button FindRectangleBtn;
        private TextBox ColorTextBox;
        private Label label5;
        private TextBox WidthTextBox;
        private Label label4;
        private TextBox LengthTextBox;
        private Label label3;
        private ListBox RectanglesListBox;
        private Label ResultLabel;

        private Programming.Model.Rectangle[] _rectangles;
        private Programming.Model.Rectangle _currentRectangle;
        private Movie[] _movies;
        private GroupBox groupBox4;
        private ListBox MoviesListBox;
        private Button FindMovieBtn;
        private Label label6;
        private TextBox DurationTextBox;
        private Label label7;
        private TextBox TitleTextBox;
        private Label label8;
        private TextBox RatingTextBox;
        private Label label10;
        private TextBox GenreTextBox;
        private Label label9;
        private TextBox CenterYTextBox;
        private Label label11;
        private TextBox CenterXTextBox;
        private Label label12;
        private TextBox YearTextBox;
        private TextBox IdTextBox;
        private Label label13;
        private TabPage tabPage3;
        private Panel mainPanel;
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
        private Panel canvasPanel;
        private Movie _currentMovie;

        private List<Model.Rectangle> _rect;
        private Model.Rectangle _currentRect;
        private List<Panel> _rectPanels;

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            SeasonGroupBox = new GroupBox();
            GoBTN = new Button();
            SeasonComboBox = new ComboBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            ResultLabel = new Label();
            ParseBtn = new Button();
            ParseTextBox = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            ValueLabel = new Label();
            IntLabel = new Label();
            EnumsListBox = new ListBox();
            ValuesListBox = new ListBox();
            EnumsLabel = new Label();
            IntTextBox = new TextBox();
            tabPage2 = new TabPage();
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
            groupBox3 = new GroupBox();
            IdTextBox = new TextBox();
            CenterYTextBox = new TextBox();
            label13 = new Label();
            RectanglesListBox = new ListBox();
            label11 = new Label();
            FindRectangleBtn = new Button();
            CenterXTextBox = new TextBox();
            ColorTextBox = new TextBox();
            label12 = new Label();
            label5 = new Label();
            WidthTextBox = new TextBox();
            label4 = new Label();
            LengthTextBox = new TextBox();
            label3 = new Label();
            tabPage3 = new TabPage();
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
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            SeasonGroupBox.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            tabPage2.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            tabPage3.SuspendLayout();
            leftPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(731, 489);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(SeasonGroupBox);
            tabPage1.Controls.Add(groupBox2);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(723, 456);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Enums";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // SeasonGroupBox
            // 
            SeasonGroupBox.Controls.Add(GoBTN);
            SeasonGroupBox.Controls.Add(SeasonComboBox);
            SeasonGroupBox.Controls.Add(label2);
            SeasonGroupBox.Location = new Point(345, 312);
            SeasonGroupBox.Name = "SeasonGroupBox";
            SeasonGroupBox.Size = new Size(279, 140);
            SeasonGroupBox.TabIndex = 8;
            SeasonGroupBox.TabStop = false;
            SeasonGroupBox.Text = "Season Handle";
            // 
            // GoBTN
            // 
            GoBTN.Location = new Point(180, 64);
            GoBTN.Name = "GoBTN";
            GoBTN.Size = new Size(94, 29);
            GoBTN.TabIndex = 2;
            GoBTN.Text = "Go!";
            GoBTN.UseVisualStyleBackColor = true;
            GoBTN.Click += GoBTN_Click;
            // 
            // SeasonComboBox
            // 
            SeasonComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SeasonComboBox.FormattingEnabled = true;
            SeasonComboBox.Items.AddRange(new object[] { "Winter", "Spring", "Summer", "Autumn" });
            SeasonComboBox.Location = new Point(17, 64);
            SeasonComboBox.Name = "SeasonComboBox";
            SeasonComboBox.Size = new Size(151, 28);
            SeasonComboBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 41);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 0;
            label2.Text = "Choose season:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ResultLabel);
            groupBox2.Controls.Add(ParseBtn);
            groupBox2.Controls.Add(ParseTextBox);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(6, 312);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(333, 140);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Weekday Parsing";
            // 
            // ResultLabel
            // 
            ResultLabel.AutoSize = true;
            ResultLabel.Location = new Point(17, 105);
            ResultLabel.Name = "ResultLabel";
            ResultLabel.Size = new Size(0, 20);
            ResultLabel.TabIndex = 3;
            // 
            // ParseBtn
            // 
            ParseBtn.Location = new Point(223, 63);
            ParseBtn.Name = "ParseBtn";
            ParseBtn.Size = new Size(94, 29);
            ParseBtn.TabIndex = 2;
            ParseBtn.Text = "Parse";
            ParseBtn.UseVisualStyleBackColor = true;
            ParseBtn.Click += ParseBtn_Click;
            // 
            // ParseTextBox
            // 
            ParseTextBox.Location = new Point(17, 64);
            ParseTextBox.Name = "ParseTextBox";
            ParseTextBox.Size = new Size(200, 27);
            ParseTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 41);
            label1.Name = "label1";
            label1.Size = new Size(158, 20);
            label1.TabIndex = 0;
            label1.Text = "Type value for parsing:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ValueLabel);
            groupBox1.Controls.Add(IntLabel);
            groupBox1.Controls.Add(EnumsListBox);
            groupBox1.Controls.Add(ValuesListBox);
            groupBox1.Controls.Add(EnumsLabel);
            groupBox1.Controls.Add(IntTextBox);
            groupBox1.Location = new Point(6, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(618, 300);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Enumerations";
            // 
            // ValueLabel
            // 
            ValueLabel.AutoSize = true;
            ValueLabel.Location = new Point(233, 32);
            ValueLabel.Name = "ValueLabel";
            ValueLabel.Size = new Size(100, 20);
            ValueLabel.TabIndex = 4;
            ValueLabel.Text = "Choose value:";
            // 
            // IntLabel
            // 
            IntLabel.AutoSize = true;
            IntLabel.Location = new Point(455, 32);
            IntLabel.Name = "IntLabel";
            IntLabel.Size = new Size(68, 20);
            IntLabel.TabIndex = 5;
            IntLabel.Text = "Int value:";
            // 
            // EnumsListBox
            // 
            EnumsListBox.FormattingEnabled = true;
            EnumsListBox.Location = new Point(17, 64);
            EnumsListBox.Name = "EnumsListBox";
            EnumsListBox.Size = new Size(200, 224);
            EnumsListBox.TabIndex = 0;
            EnumsListBox.SelectedIndexChanged += EnumsListBox_SelectedIndexChanged;
            // 
            // ValuesListBox
            // 
            ValuesListBox.FormattingEnabled = true;
            ValuesListBox.Location = new Point(233, 64);
            ValuesListBox.Name = "ValuesListBox";
            ValuesListBox.Size = new Size(200, 224);
            ValuesListBox.TabIndex = 1;
            ValuesListBox.SelectedIndexChanged += ValuesListBox_SelectedIndexChanged;
            // 
            // EnumsLabel
            // 
            EnumsLabel.AutoSize = true;
            EnumsLabel.Location = new Point(17, 32);
            EnumsLabel.Name = "EnumsLabel";
            EnumsLabel.Size = new Size(149, 20);
            EnumsLabel.TabIndex = 3;
            EnumsLabel.Text = "Choose enumaration:";
            // 
            // IntTextBox
            // 
            IntTextBox.Location = new Point(455, 64);
            IntTextBox.Name = "IntTextBox";
            IntTextBox.Size = new Size(125, 27);
            IntTextBox.TabIndex = 2;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox4);
            tabPage2.Controls.Add(groupBox3);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(723, 456);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Classes";
            tabPage2.UseVisualStyleBackColor = true;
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
            groupBox4.Location = new Point(311, 6);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(297, 446);
            groupBox4.TabIndex = 9;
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
            // groupBox3
            // 
            groupBox3.Controls.Add(IdTextBox);
            groupBox3.Controls.Add(CenterYTextBox);
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(RectanglesListBox);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(FindRectangleBtn);
            groupBox3.Controls.Add(CenterXTextBox);
            groupBox3.Controls.Add(ColorTextBox);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(WidthTextBox);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(LengthTextBox);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(8, 6);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(297, 448);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Rectangles";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(162, 316);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(125, 27);
            IdTextBox.TabIndex = 14;
            // 
            // CenterYTextBox
            // 
            CenterYTextBox.Location = new Point(162, 263);
            CenterYTextBox.Name = "CenterYTextBox";
            CenterYTextBox.ReadOnly = true;
            CenterYTextBox.Size = new Size(125, 27);
            CenterYTextBox.TabIndex = 16;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(162, 293);
            label13.Name = "label13";
            label13.Size = new Size(25, 20);
            label13.TabIndex = 13;
            label13.Text = "Id:";
            // 
            // RectanglesListBox
            // 
            RectanglesListBox.FormattingEnabled = true;
            RectanglesListBox.Location = new Point(6, 26);
            RectanglesListBox.Name = "RectanglesListBox";
            RectanglesListBox.Size = new Size(150, 404);
            RectanglesListBox.TabIndex = 8;
            RectanglesListBox.SelectedIndexChanged += RectanglesListBox_SelectedIndexChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(162, 240);
            label11.Name = "label11";
            label11.Size = new Size(67, 20);
            label11.TabIndex = 15;
            label11.Text = "Center Y:";
            // 
            // FindRectangleBtn
            // 
            FindRectangleBtn.BackColor = Color.Silver;
            FindRectangleBtn.Location = new Point(162, 401);
            FindRectangleBtn.Name = "FindRectangleBtn";
            FindRectangleBtn.Size = new Size(125, 29);
            FindRectangleBtn.TabIndex = 7;
            FindRectangleBtn.Text = "Find";
            FindRectangleBtn.UseVisualStyleBackColor = false;
            FindRectangleBtn.Click += FindRectangleBtn_Click;
            // 
            // CenterXTextBox
            // 
            CenterXTextBox.Location = new Point(162, 208);
            CenterXTextBox.Name = "CenterXTextBox";
            CenterXTextBox.ReadOnly = true;
            CenterXTextBox.Size = new Size(125, 27);
            CenterXTextBox.TabIndex = 14;
            // 
            // ColorTextBox
            // 
            ColorTextBox.Location = new Point(162, 155);
            ColorTextBox.Name = "ColorTextBox";
            ColorTextBox.Size = new Size(125, 27);
            ColorTextBox.TabIndex = 6;
            ColorTextBox.TextChanged += ColorTextBox_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(162, 185);
            label12.Name = "label12";
            label12.Size = new Size(68, 20);
            label12.TabIndex = 13;
            label12.Text = "Center X:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(162, 132);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 5;
            label5.Text = "Color:";
            // 
            // WidthTextBox
            // 
            WidthTextBox.Location = new Point(162, 102);
            WidthTextBox.Name = "WidthTextBox";
            WidthTextBox.Size = new Size(125, 27);
            WidthTextBox.TabIndex = 4;
            WidthTextBox.TextChanged += WidthTextBox_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(162, 79);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 3;
            label4.Text = "Width:";
            // 
            // LengthTextBox
            // 
            LengthTextBox.Location = new Point(162, 49);
            LengthTextBox.Name = "LengthTextBox";
            LengthTextBox.Size = new Size(125, 27);
            LengthTextBox.TabIndex = 2;
            LengthTextBox.TextChanged += LengthTextBox_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(162, 26);
            label3.Name = "label3";
            label3.Size = new Size(57, 20);
            label3.TabIndex = 1;
            label3.Text = "Length:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(leftPanel);
            tabPage3.Controls.Add(mainPanel);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(723, 456);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Rectangles";
            tabPage3.UseVisualStyleBackColor = true;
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
            leftPanel.Location = new Point(3, 3);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(292, 450);
            leftPanel.TabIndex = 0;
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
            mainPanel.Location = new Point(3, 3);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(717, 450);
            mainPanel.TabIndex = 15;
            // 
            // canvasPanel
            // 
            canvasPanel.BorderStyle = BorderStyle.FixedSingle;
            canvasPanel.Location = new Point(290, 1);
            canvasPanel.Name = "canvasPanel";
            canvasPanel.Size = new Size(421, 448);
            canvasPanel.TabIndex = 0;
            // 
            // MainForm
            // 
            ClientSize = new Size(731, 489);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            SeasonGroupBox.ResumeLayout(false);
            SeasonGroupBox.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPage2.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            tabPage3.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Assembly currentAssembly = Assembly.GetExecutingAssembly();
            Type[] allTypes = currentAssembly.GetTypes();
            var enumTypes = allTypes.Where(t => t.IsEnum && t.IsPublic).ToList();

            EnumsListBox.DataSource = enumTypes;
            EnumsListBox.DisplayMember = "Name";
            EnumsListBox.ValueMember = "Name";

            if (enumTypes.Count > 0)
                EnumsListBox.SelectedIndex = 0;
        }

        private void EnumsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Type selectedEnumType = EnumsListBox.SelectedItem as Type;
            if (selectedEnumType != null)
            {
                Array values = Enum.GetValues(selectedEnumType);
                ValuesListBox.DataSource = values.Cast<object>().ToList();
                ValuesListBox.DisplayMember = null;
                ValuesListBox.ValueMember = null;

                if (ValuesListBox.Items.Count > 0)
                    ValuesListBox.SelectedIndex = 0;
            }
        }

        private void ValuesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem != null)
            {
                int intValue = (int)ValuesListBox.SelectedItem;
                IntTextBox.Text = intValue.ToString();
            }
        }

        private void ParseBtn_Click(object sender, EventArgs e)
        {
            string input = ParseTextBox.Text.Trim();

            if (Enum.TryParse<Weekday>(input, true, out Weekday day))
            {
                int value = (int)day + 1;
                ResultLabel.Text = $"Это день недели ({day} = {value})";
            }
            else
            {
                ResultLabel.Text = "Нет такого дня недели";
            }
        }

        private void GoBTN_Click(object sender, EventArgs e)
        {
            string selectedSeason = SeasonComboBox.SelectedItem?.ToString();

            switch (selectedSeason)
            {
                case "Summer":
                    MessageBox.Show("Ура! Солнце!");
                    break;

                case "Autumn":
                    SeasonGroupBox.BackColor = ColorTranslator.FromHtml("#e29c45");
                    break;

                case "Winter":
                    MessageBox.Show("Брр! Холодно!");
                    break;

                case "Spring":
                    SeasonGroupBox.BackColor = ColorTranslator.FromHtml("#559c45");
                    break;

                default:
                    MessageBox.Show("Неизвестное время года!");
                    break;
            }
        }

        private void RectanglesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RectanglesListBox.SelectedIndex >= 0)
            {
                _currentRectangle = _rectangles[RectanglesListBox.SelectedIndex];
                UpdateRectangleFields();
            }
        }

        private void UpdateRectangleFields()
        {
            LengthTextBox.Text = _currentRectangle.Length.ToString();
            WidthTextBox.Text = _currentRectangle.Width.ToString();
            ColorTextBox.Text = _currentRectangle.Color.ToString();

            CenterXTextBox.Text = _currentRectangle.Center.X.ToString();
            CenterYTextBox.Text = _currentRectangle.Center.Y.ToString();

            IdTextBox.Text = _currentRectangle.Id.ToString();
        }


        private void LengthTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double length = double.Parse(LengthTextBox.Text);
                if (length >= 1 && length <= 1000)
                {
                    _currentRectangle.Length = length;
                    LengthTextBox.BackColor = Color.White;
                }
                else
                {
                    throw new ArgumentException("Диапазон 1-1000");
                }
            }
            catch
            {
                LengthTextBox.BackColor = Color.LightPink;
            }
        }

        private void WidthTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double width = double.Parse(WidthTextBox.Text);
                if (width >= 1 && width <= 1000)
                {
                    _currentRectangle.Width = width;
                    WidthTextBox.BackColor = Color.White;
                }
                else
                {
                    throw new ArgumentException("Диапазон 1-1000");
                }
            }
            catch
            {
                WidthTextBox.BackColor = Color.LightPink;
            }
        }

        private void ColorTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentRectangle.Color = ColorTextBox.Text;
        }

        private int FindRectangleWithMaxWidth()
        {
            int maxIndex = 0;
            for (int i = 1; i < _rectangles.Length; i++)
            {
                if (_rectangles[i].Width > _rectangles[maxIndex].Width)
                {
                    maxIndex = i;
                }
            }
            return maxIndex;

        }
        private void FindRectangleBtn_Click(object sender, EventArgs e)
        {
            int maxWidthIndex = FindRectangleWithMaxWidth();
            RectanglesListBox.SelectedIndex = maxWidthIndex;
        }

        private void MoviesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MoviesListBox.SelectedIndex >= 0)
            {
                _currentMovie = _movies[MoviesListBox.SelectedIndex];
                UpdateMovieFields();
            }
        }

        private void UpdateMovieFields()
        {
            TitleTextBox.Text = _currentMovie.Title;
            DurationTextBox.Text = _currentMovie.DurationMinutes.ToString();
            YearTextBox.Text = _currentMovie.ReleaseYear.ToString();
            GenreTextBox.Text = _currentMovie.Genre;
            RatingTextBox.Text = _currentMovie.Rating.ToString();
        }

        private void TitleTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentMovie.Title = TitleTextBox.Text;
        }

        private void DurationTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int duration = int.Parse(DurationTextBox.Text);
                if (duration > 0)
                {
                    _currentMovie.DurationMinutes = duration;
                    DurationTextBox.BackColor = Color.White;
                }
                else
                {
                    throw new Exception();
                }
            }
            catch
            {
                DurationTextBox.BackColor = Color.LightPink;
            }
        }

        private void YearTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int year = int.Parse(YearTextBox.Text);
                if (year >= 1900 && year <= 2026)
                {
                    _currentMovie.ReleaseYear = year;
                    YearTextBox.BackColor = Color.White;
                }
                else
                {
                    throw new Exception();
                }
            }
            catch
            {
                YearTextBox.BackColor = Color.LightPink;
            }
        }

        private void GenreTextBox_TextChanged(object sender, EventArgs e)
        {

            _currentMovie.Genre = GenreTextBox.Text;
        }

        private void RatingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double rating = double.Parse(RatingTextBox.Text);
                if (rating >= 0 && rating <= 10)
                {
                    _currentMovie.Rating = rating;
                    RatingTextBox.BackColor = Color.White;
                }
                else
                {
                    throw new ArgumentException("Рейтинг 0-10");
                }
            }
            catch
            {
                RatingTextBox.BackColor = Color.LightPink;
            }
        }

        private int FindMovieWithMaxRating()
        {
            int maxIndex = 0;
            for (int i = 1; i < _movies.Length; i++)
            {
                if (_movies[i].Rating > _movies[maxIndex].Rating)
                {
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
        private void FindMovieBtn_Click(object sender, EventArgs e)
        {
            int maxRatingIndex = FindMovieWithMaxRating();
            MoviesListBox.SelectedIndex = maxRatingIndex;
        }


        private void AddRectBtn_Click(object sender, EventArgs e)
        {
            var rect = RectangleFactory.Randomize(canvasPanel.Width, canvasPanel.Height);

            _rect.Add(rect);

            Panel rectPanel = new Panel();
            rectPanel.Width = (int)rect.Width;
            rectPanel.Height = (int)rect.Length;
            rectPanel.BackColor = Color.FromArgb(127, 127, 255, 127);
            rectPanel.Location = new Point((int)rect.X, (int)rect.Y);

            canvasPanel.Controls.Add(rectPanel);
            _rectPanels.Add(rectPanel);

            UpdateRectListBox();
            FindCollisions();
        }

        private void UpdateRectListBox()
        {
            int selectedIndex = RectListBox.SelectedIndex;

            RectListBox.Items.Clear();
            foreach (var rect in _rect)
            {
                RectListBox.Items.Add(rect);
            }

            if (selectedIndex >= 0 && selectedIndex < RectListBox.Items.Count)
                RectListBox.SelectedIndex = selectedIndex;
        }

        private void DeleteRectBtn_Click(object sender, EventArgs e)
        {
            if (RectListBox.SelectedIndex < 0)
                return;

            int index = RectListBox.SelectedIndex;

            _rect.RemoveAt(index);

            if (index >= 0 && index < _rectPanels.Count)
            {
                canvasPanel.Controls.Remove(_rectPanels[index]);
                _rectPanels.RemoveAt(index);
            }

            _currentRect = null;
            UpdateRectListBox();
            ClearRectangleInfo();
            FindCollisions();
        }

        private void RectListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RectListBox.SelectedIndex < 0)
            {
                _currentRect = null;
                ClearRectangleInfo();
                return;
            }

            int index = RectListBox.SelectedIndex;
            if (index < 0 || index >= _rect.Count) return;

            _currentRect = _rect[index];
            UpdateRectangleInfo(_currentRect);
        }

        private void ClearRectangleInfo()
        {
            IdRectTextBox.Clear();
            CenterXRectTextBox.Clear();
            CenterYRectTextBox.Clear();
            WidthRectTextBox.Clear();
            LengthRectTextBox.Clear();

            IdRectTextBox.BackColor = Color.White;
            CenterXRectTextBox.BackColor = Color.White;
            CenterYRectTextBox.BackColor = Color.White;
            WidthRectTextBox.BackColor = Color.White;
            LengthRectTextBox.BackColor = Color.White;
        }

        private void WidthRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRect == null)
                return;

            if (double.TryParse(WidthRectTextBox.Text, out double width) && width > 0 && width <= 1000)
            {
                WidthRectTextBox.BackColor = Color.White;
            }
            else
                WidthRectTextBox.BackColor = Color.LightPink;
        }

        private void LengthRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRect == null) return;

            if (double.TryParse(LengthRectTextBox.Text, out double length) && length > 0 && length <= 1000)
            {
                LengthRectTextBox.BackColor = Color.White;
            }
            else
                LengthRectTextBox.BackColor = Color.LightPink;
        }


        private void UpdateRectPanel()
        {
            if (_currentRect == null) return;

            int index = _rect.IndexOf(_currentRect);
            if (index < 0 || index >= _rectPanels.Count) return;

            _rectPanels[index].Width = (int)_currentRect.Width;
            _rectPanels[index].Height = (int)_currentRect.Length;
        }
        private void CenterXRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRect == null) return;

            if (double.TryParse(CenterXRectTextBox.Text, out double value) && value >= 0)
            {
                CenterXRectTextBox.BackColor = Color.White;
            }

            else
                CenterXRectTextBox.BackColor = Color.LightPink;
        }

        private void CenterYRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRect == null) return;

            if (double.TryParse(CenterYRectTextBox.Text, out double value) && value >= 0)
            {
                CenterYRectTextBox.BackColor = Color.White;
            }
            else
                CenterYRectTextBox.BackColor = Color.LightPink;
        }

        private void FindCollisions()
        {
            for (int i = 0; i < _rectPanels.Count; i++)
            {
                _rectPanels[i].BackColor = Color.FromArgb(127, 127, 255, 127);
            }
            for (int i = 0; i < _rect.Count; i++)
            {
                for (int j = i + 1; j < _rect.Count; j++)
                {
                    if (CollisionManager.IsCollision(_rect[i], _rect[j]))
                    {
                        _rectPanels[i].BackColor = Color.FromArgb(127, 255, 127, 127);
                        _rectPanels[j].BackColor = Color.FromArgb(127, 255, 127, 127);
                    }
                }
            }
            canvasPanel.Refresh();
        }

        private void UpdateRect(int index, double length, double width, double x, double y, string color)
        {
            if (index < 0 || index >= _rect.Count) return;
            if (length <= 0 || width <= 0) return;
            if (x < 0 || y < 0) return;
            if (x + width > canvasPanel.Width) return;
            if (y + length > canvasPanel.Height) return;

            _rect[index] = new Model.Rectangle(length, width, color, x, y);
            _currentRect = _rect[index];

            var panel = _rectPanels[index];
            panel.Left = (int)x;
            panel.Top = (int)y;
            panel.Width = (int)width;
            panel.Height = (int)length;

            FindCollisions();
            canvasPanel.Invalidate();
            canvasPanel.Update();
            canvasPanel.Refresh();
        }

        private void TryUpdateCurrentRect()
        {
            if (_currentRect == null) return;

            int index = _rect.IndexOf(_currentRect);
            if (index < 0) return;

            if (!double.TryParse(LengthRectTextBox.Text, out double length)) return;
            if (!double.TryParse(WidthRectTextBox.Text, out double width)) return;
            if (!double.TryParse(CenterXRectTextBox.Text, out double centerX)) return;
            if (!double.TryParse(CenterYRectTextBox.Text, out double centerY)) return;

            double x = centerX - width / 2;
            double y = centerY - length / 2;

            UpdateRect(index, length, width, x, y, "Green");
        }
        private void UpdateRectangleInfo(Model.Rectangle rectangle)
        {
            if (rectangle == null) return;

            IdRectTextBox.Text = rectangle.Id.ToString();
            CenterXRectTextBox.Text = rectangle.Center.X.ToString();
            CenterYRectTextBox.Text = rectangle.Center.Y.ToString();
            WidthRectTextBox.Text = rectangle.Width.ToString();
            LengthRectTextBox.Text = rectangle.Length.ToString();

            IdRectTextBox.BackColor = Color.White;
            CenterXRectTextBox.BackColor = Color.White;
            CenterYRectTextBox.BackColor = Color.White;
            WidthRectTextBox.BackColor = Color.White;
            LengthRectTextBox.BackColor = Color.White;
        }

        private void CenterXRectTextBox_Leave(object sender, EventArgs e)
        {
            TryUpdateCurrentRect();
        }

        private void CenterYRectTextBox_Leave(object sender, EventArgs e)
        {
            TryUpdateCurrentRect();
        }

        private void WidthRectTextBox_Leave(object sender, EventArgs e)
        {

            TryUpdateCurrentRect();
        }

        private void LengthRectTextBox_Leave(object sender, EventArgs e)
        {
            TryUpdateCurrentRect();
        }
    }
}

    