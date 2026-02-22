using System.Reflection;
using System.Linq;

namespace Programming
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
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
        private Label ResultLabel;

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
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            SeasonGroupBox.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(635, 493);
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
            tabPage1.Size = new Size(627, 460);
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
            // MainForm
            // 
            ClientSize = new Size(635, 493);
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
    }
}
