 using Programming.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming
{
    /// <summary>
    /// Элемент управления демонстрацией работы с прямоугольниками.
    /// </summary>
    public partial class ClassesRectanglesControl : UserControl
    {
        /// <summary>
        /// Создает экземпляр класса <see cref="ClassesRectanglesControl"/>.
        /// </summary>
        public ClassesRectanglesControl()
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
                double x = random.Next(0, Math.Max(1, 300 - (int)width));
                double y = random.Next(0, Math.Max(1, 450 - (int)length));

                _rectangles[i] = new Model.Rectangle(length, width, color, x, y);
            }
            RectanglesListBox.Items.AddRange(new object[] { "Rectangle 1", "Rectangle 2", "Rectangle 3", "Rectangle 4", "Rectangle 5" });
        }
        private Programming.Model.Rectangle[] _rectangles;
        private Programming.Model.Rectangle _currentRectangle;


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
                    LengthTextBox.BackColor = AppColors.Valid;
                }
                else
                {
                    throw new ArgumentException("Диапазон 1-1000");
                }
            }
            catch
            {
                LengthTextBox.BackColor = AppColors.Invalid;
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
                    WidthTextBox.BackColor = AppColors.Valid;
                }
                else
                {
                    throw new ArgumentException("Диапазон 1-1000");
                }
            }
            catch
            {
                WidthTextBox.BackColor = AppColors.Invalid;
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
    }
}
