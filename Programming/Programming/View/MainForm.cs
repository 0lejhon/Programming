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
    /// <summary>
    /// √лавна€ форма программы.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// —оздает экземпл€р класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
        }

        private TabControl tabControl1;
        private TabPage tabPage2;

        private TabPage tabPage3;

        private TabPage tabPage1;
        private EnumsWeekdayParsingControl enumsWeekdayParsingControl1;
        private EnumsSeasonsHandleControl enumsSeasonsHandleControl1;
        private EnumsEnumerationsControl enumsEnumerationsControl1;
        private ClassesMoviesControl classesMoviesControl1;
        private RectanglesCollisionControl rectanglesCollisionControl1;
        private ClassesRectanglesControl classesRectanglesControl1;

        /// <summary>
        /// »нициализирует все элементы формы.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            enumsWeekdayParsingControl1 = new EnumsWeekdayParsingControl();
            enumsSeasonsHandleControl1 = new EnumsSeasonsHandleControl();
            enumsEnumerationsControl1 = new EnumsEnumerationsControl();
            tabPage2 = new TabPage();
            classesMoviesControl1 = new ClassesMoviesControl();
            classesRectanglesControl1 = new ClassesRectanglesControl();
            tabPage3 = new TabPage();
            rectanglesCollisionControl1 = new RectanglesCollisionControl();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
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
            tabPage1.Controls.Add(enumsWeekdayParsingControl1);
            tabPage1.Controls.Add(enumsSeasonsHandleControl1);
            tabPage1.Controls.Add(enumsEnumerationsControl1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(723, 456);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Enums";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // enumsWeekdayParsingControl1
            // 
            enumsWeekdayParsingControl1.Location = new Point(0, 302);
            enumsWeekdayParsingControl1.Name = "enumsWeekdayParsingControl1";
            enumsWeekdayParsingControl1.Size = new Size(339, 158);
            enumsWeekdayParsingControl1.TabIndex = 2;
            // 
            // enumsSeasonsHandleControl1
            // 
            enumsSeasonsHandleControl1.Location = new Point(345, 302);
            enumsSeasonsHandleControl1.Name = "enumsSeasonsHandleControl1";
            enumsSeasonsHandleControl1.Size = new Size(382, 154);
            enumsSeasonsHandleControl1.TabIndex = 1;
            // 
            // enumsEnumerationsControl1
            // 
            enumsEnumerationsControl1.Location = new Point(0, 0);
            enumsEnumerationsControl1.Name = "enumsEnumerationsControl1";
            enumsEnumerationsControl1.Size = new Size(727, 315);
            enumsEnumerationsControl1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(classesMoviesControl1);
            tabPage2.Controls.Add(classesRectanglesControl1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(723, 456);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Classes";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // classesMoviesControl1
            // 
            classesMoviesControl1.Location = new Point(303, 0);
            classesMoviesControl1.Name = "classesMoviesControl1";
            classesMoviesControl1.Size = new Size(300, 456);
            classesMoviesControl1.TabIndex = 1;
            // 
            // classesRectanglesControl1
            // 
            classesRectanglesControl1.Location = new Point(0, 0);
            classesRectanglesControl1.Name = "classesRectanglesControl1";
            classesRectanglesControl1.Size = new Size(297, 453);
            classesRectanglesControl1.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(rectanglesCollisionControl1);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(723, 456);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Rectangles";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // rectanglesCollisionControl1
            // 
            rectanglesCollisionControl1.Location = new Point(0, 0);
            rectanglesCollisionControl1.Name = "rectanglesCollisionControl1";
            rectanglesCollisionControl1.Size = new Size(727, 460);
            rectanglesCollisionControl1.TabIndex = 0;
            // 
            // MainForm
            // 
            ClientSize = new Size(731, 489);
            Controls.Add(tabControl1);
            Name = "MainForm";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);

        }

    }
}

    