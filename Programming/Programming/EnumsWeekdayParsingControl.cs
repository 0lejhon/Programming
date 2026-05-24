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
    /// Элемент управления демонстрацией разбора дня недели.
    /// </summary>
    public partial class EnumsWeekdayParsingControl : UserControl
    {
        /// <summary>
        /// Создает экземпляр класса <see cref="EnumsWeekdayParsingControl"/>.
        /// </summary>
        public EnumsWeekdayParsingControl()
        {
            InitializeComponent();
        }


        private void ParseBtnClick(object sender, EventArgs e)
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
    }
}
