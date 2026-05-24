using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming
{
    /// <summary>
    /// Элемент управления демонстрацией работы с перечислениями.
    /// </summary>
    public partial class EnumsEnumerationsControl : UserControl
    {
        /// <summary>
        /// Создает экземпляр класса <see cref="EnumsEnumerationsControl"/>.
        /// </summary>
        public EnumsEnumerationsControl()
        {
            InitializeComponent();

            Assembly currentAssembly = Assembly.GetExecutingAssembly();
            Type[] allTypes = currentAssembly.GetTypes();
            var enumTypes = allTypes.Where(t => t.IsEnum && t.IsPublic).ToList();
            EnumsListBox.DataSource = enumTypes;
            EnumsListBox.DisplayMember = "Name";
            EnumsListBox.ValueMember = "Name";
            if (enumTypes.Count > 0 )
                EnumsListBox.SelectedIndex = 0;
        }



        private void EnumsListBoxSelectedIndexChanged(object sender, EventArgs e)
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

        private void ValuesListBoxSelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem != null)
            {
                int intValue = (int)ValuesListBox.SelectedItem;
                IntTextBox.Text = intValue.ToString();
            }
        }
    }
}
