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
    /// Элемент управления демонстрацией работы с сезонами.
    /// </summary>
    public partial class EnumsSeasonsHandleControl : UserControl
    {
        /// <summary>
        /// Создает экземпляр класса <see cref="EnumsSeasonsHandleControl"/>.
        /// </summary>
        public EnumsSeasonsHandleControl()
        {
            InitializeComponent();
        }

        private void GoBTNClick(object sender, EventArgs e)
        {
            string selectedSeason = SeasonComboBox.SelectedItem?.ToString();

            switch (selectedSeason)
            {
                case "Summer":
                    MessageBox.Show("Ура! Солнце!");
                    break;

                case "Autumn":
                    this.BackColor = AppColors.Autumn;
                    break;

                case "Winter":
                    MessageBox.Show("Брр! Холодно!");
                    break;

                case "Spring":
                    this.BackColor = AppColors.Spring;
                    break;

                default:
                    MessageBox.Show("Неизвестное время года!");
                    break;
            }
        }
    }
}
