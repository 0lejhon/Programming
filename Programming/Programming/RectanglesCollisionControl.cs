using Programming.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming
{
    /// <summary>
    /// Элемент управления демонстрацией пересечений прямоугольников.
    /// </summary>
    public partial class RectanglesCollisionControl : UserControl
    {
        /// <summary>
        /// Создает экземпляр класса <see cref="RectanglesCollisionControl"/>.
        /// </summary>
        public RectanglesCollisionControl()
        {
            InitializeComponent();

            rect = new List<Model.Rectangle>();
            rectPanels = new List<Panel>();
            random = new Random();
        }

        private List<Model.Rectangle> rect;
        private List<Panel> rectPanels;
        private Model.Rectangle currentRect;
        private Random random;



        private void AddRectBtn_Click(object sender, EventArgs e)
        {
            var newRect = RectangleFactory.Randomize(canvasPanel.Width, canvasPanel.Height);

            rect.Add(newRect);

            Panel rectPanel = new Panel();
            rectPanel.Width = (int)newRect.Width;
            rectPanel.Height = (int)newRect.Length;
            rectPanel.BackColor = AppColors.DefaultRect;
            rectPanel.Location = new Point((int)newRect.X, (int)newRect.Y);

            canvasPanel.Controls.Add(rectPanel);
            rectPanels.Add(rectPanel);

            UpdateRectListBox();
            FindCollisions();
        }

        private void UpdateRectListBox()
        {
            int selectedIndex = RectListBox.SelectedIndex;

            RectListBox.Items.Clear();
            foreach (var rectangle in rect)
            {
                RectListBox.Items.Add(rectangle);
            }

            if (selectedIndex >= 0 && selectedIndex < RectListBox.Items.Count)
                RectListBox.SelectedIndex = selectedIndex;
        }

        private void DeleteRectBtn_Click(object sender, EventArgs e)
        {
            if (RectListBox.SelectedIndex < 0)
                return;

            int index = RectListBox.SelectedIndex;

            rect.RemoveAt(index);

            if (index >= 0 && index < rectPanels.Count)
            {
                canvasPanel.Controls.Remove(rectPanels[index]);
                rectPanels.RemoveAt(index);
            }

            currentRect = null;
            UpdateRectListBox();
            ClearRectangleInfo();
            FindCollisions();
        }

        private void RectListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RectListBox.SelectedIndex < 0)
            {
                currentRect = null;
                ClearRectangleInfo();
                return;
            }

            int index = RectListBox.SelectedIndex;
            if (index < 0 || index >= rect.Count) return;

            currentRect = rect[index];
            UpdateRectangleInfo(currentRect);
        }

        private void ClearRectangleInfo()
        {
            IdRectTextBox.Clear();
            CenterXRectTextBox.Clear();
            CenterYRectTextBox.Clear();
            WidthRectTextBox.Clear();
            LengthRectTextBox.Clear();

            IdRectTextBox.BackColor = AppColors.Valid;
            CenterXRectTextBox.BackColor = AppColors.Valid;
            CenterYRectTextBox.BackColor = AppColors.Valid;
            WidthRectTextBox.BackColor = AppColors.Valid;
            LengthRectTextBox.BackColor = AppColors.Valid;
        }

        private void WidthRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (currentRect == null)
                return;

            if (double.TryParse(WidthRectTextBox.Text, out double width) && width > 0 && width <= 1000)
            {
                WidthRectTextBox.BackColor = AppColors.Valid;
            }
            else
                WidthRectTextBox.BackColor = AppColors.Invalid;
        }

        private void LengthRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (currentRect == null) return;

            if (double.TryParse(LengthRectTextBox.Text, out double length) && length > 0 && length <= 1000)
            {
                LengthRectTextBox.BackColor = AppColors.Valid;
            }
            else
                LengthRectTextBox.BackColor = AppColors.Invalid;
        }

        private void CenterXRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (currentRect == null) return;

            if (double.TryParse(CenterXRectTextBox.Text, out double value) && value >= 0)
            {
                CenterXRectTextBox.BackColor = AppColors.Valid;
            }

            else
                CenterXRectTextBox.BackColor = AppColors.Invalid;
        }

        private void CenterYRectTextBox_TextChanged(object sender, EventArgs e)
        {
            if (currentRect == null) return;

            if (double.TryParse(CenterYRectTextBox.Text, out double value) && value >= 0)
            {
                CenterYRectTextBox.BackColor = AppColors.Valid;
            }
            else
                CenterYRectTextBox.BackColor = AppColors.Invalid;
        }

        private void FindCollisions()
        {
            for (int i = 0; i < rectPanels.Count; i++)
            {
                rectPanels[i].BackColor = AppColors.DefaultRect;
            }
            for (int i = 0; i < rect.Count; i++)
            {
                for (int j = i + 1; j < rect.Count; j++)
                {
                    if (CollisionManager.IsCollision(rect[i], rect[j]))
                    {
                        rectPanels[i].BackColor = AppColors.Collision;
                        rectPanels[j].BackColor = AppColors.Collision;
                    }
                }
            }
            canvasPanel.Refresh();
        }

        private void UpdateRect(int index, double length, double width, double x, double y, string color)
        {
            if (index < 0 || index >= rect.Count) return;
            if (length <= 0 || width <= 0) return;
            if (x < 0 || y < 0) return;
            if (x + width > canvasPanel.Width) return;
            if (y + length > canvasPanel.Height) return;

            rect[index] = new Model.Rectangle(length, width, color, x, y);
            currentRect = rect[index];

            var panel = rectPanels[index];
            panel.Left = (int)x;
            panel.Top = (int)y;
            panel.Width = (int)width;
            panel.Height = (int)length;

            FindCollisions();
            canvasPanel.Refresh();
        }

        private void TryUpdateCurrentRect()
        {
            if (currentRect == null) return;

            int index = rect.IndexOf(currentRect);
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

            IdRectTextBox.BackColor = AppColors.Valid;
            CenterXRectTextBox.BackColor = AppColors.Valid;
            CenterYRectTextBox.BackColor = AppColors.Valid;
            WidthRectTextBox.BackColor = AppColors.Valid;
            LengthRectTextBox.BackColor = AppColors.Valid;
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
