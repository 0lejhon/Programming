using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class ItemsTab : UserControl
    {

        public event EventHandler<EventArgs> ItemsChanged;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();

            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));

            SearchTextBox.TextChanged += new EventHandler(SearchTextBox_TextChanged);

            SortComboBox.Items.AddRange(new object[]
            {
                "По имени (А-Я)",
                "По цене (возр.)",
                "По цене (убыв.)"
            });
            SortComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndexChanged += new EventHandler(SortComboBox_SelectedIndexChanged);
        }

        /// <summary>
        /// Хранит список товаров.
        /// </summary>
        private List<Item> _items = new List<Item>();
        private List<Item> _displayedItems = new List<Item>();
        private Func<List<Item>, List<Item>> _currentSorter = DataTools.SortByNameAsc;

        public List<Item> Items
        {
            get { return _items; }
            set
            {
                if (value == null)
                {
                    _items = new List<Item>();
                }
                else
                {
                    _items = value;
                }

                SearchTextBox.Text = "";
                ApplyFilterAndSort(null);
            }
        }

        /// <summary>
        /// Создает новый товар, добавляет его в список и выделяет его в списке товаров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ItemsAddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Item item = new Item("Новый товар", "Описание товара", 0, Category.Electronics);

                _items.Add(item);

                SearchTextBox.Text = "";
                ApplyFilterAndSort(item);

                ItemsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (FormatException)
            {
                MessageBox.Show("Стоимость должна быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Отображает данные выбранного товара в полях редактирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is not Item item)
                return;

            IDTextBox.Text = item.Id.ToString();
            NameTextBox.Text = item.Name;
            InfoTextBox.Text = item.Info;
            CostTextBox.Text = item.Cost.ToString();
            CategoryComboBox.SelectedItem = item.Category;
        }

        /// <summary>
        /// Сохраняет новое название выбранного товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void NameTextBox_Leave(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is not Item item)
                return;

            try
            {
                item.Name = NameTextBox.Text;

                ApplyFilterAndSort(item);

                ItemsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                NameTextBox.Text = item.Name;
            }
        }

        /// <summary>
        /// Сохраняет новое описание выбранного товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void InfoTextBox_Leave(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is not Item item)
                return;

            try
            {
                item.Info = InfoTextBox.Text;

                ApplyFilterAndSort(item);

                ItemsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                InfoTextBox.Text = item.Info;
            }
        }

        /// <summary>
        /// Сохраняет новую стоимость выбранного товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void CostTextBox_Leave(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is not Item item)
                return;
            try
            {
                double cost = double.Parse(CostTextBox.Text);

                item.Cost = cost;

                ApplyFilterAndSort(item);

                ItemsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (FormatException)
            {
                MessageBox.Show("Стоимость должна быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                CostTextBox.Text = item.Cost.ToString();
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                CostTextBox.Text = item.Cost.ToString();
            }
        }

        /// <summary>
        /// Удаляет выбранный товар из списка товаров и очищает поля редактирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ItemsRemoveBtn_Click(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is not Item item)
            {
                MessageBox.Show("Выберите товар для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _items.Remove(item);
            ApplyFilterAndSort(null);

            IDTextBox.Clear();
            NameTextBox.Clear();
            InfoTextBox.Clear();
            CostTextBox.Clear();

            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Проверяет корректность названия товара и подсвечивает поле при некорректном значении.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(NameTextBox.Text) || (NameTextBox.Text.Length > 200))
            {
                NameTextBox.BackColor = Color.LightPink;
            }
            else
            {
                NameTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Проверяет корректность описания товара и подсвечивает поле при некорректном значении.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void InfoTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(InfoTextBox.Text) || (InfoTextBox.Text.Length > 1000))
            {
                InfoTextBox.BackColor = Color.LightPink;
            }
            else
            {
                InfoTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Проверяет корректность стоимости товара и подсвечивает поле при некорректном значении.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(CostTextBox.Text, out double cost) || cost < 0 || cost > 100000)
            {
                CostTextBox.BackColor = Color.LightPink;
            }
            else
            {
                CostTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Обрабатывает выбор новой категории товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is Item item && CategoryComboBox.SelectedItem is Category category)
            {
                if (item.Category != category)
                {
                    item.Category = category;

                    ItemsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            Item selected = ItemsListBox.SelectedItem as Item;
            ApplyFilterAndSort(selected);
        }

        private bool MatchesSearch(Item item)
        {
            string searchText = SearchTextBox.Text.Trim();
            return DataTools.NameContains(item, searchText);
        }

        private void SortComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = SortComboBox.SelectedIndex;
            if (index == 1)
            {
                _currentSorter = DataTools.SortByCostAsc;
            }
            else if (index == 2)
            {
                _currentSorter = DataTools.SortByCostDesc;
            }
            else
            {
                _currentSorter = DataTools.SortByNameAsc;
            }

            Item selected = ItemsListBox.SelectedItem as Item;
            ApplyFilterAndSort(selected);
        }

        private void ApplyFilterAndSort(Item selected)
        {
            List<Item> filtered = DataTools.Filter(_items, MatchesSearch);
            _displayedItems = DataTools.Sort(filtered, _currentSorter);
            RefreshItemsListBox(selected);
        }

        private void RefreshItemsListBox(Item selected)
        {
            ItemsListBox.Items.Clear();
            int count = _displayedItems.Count;
            for (int i = 0; i < count; i++)
            {
                ItemsListBox.Items.Add(_displayedItems[i]);
            }

            if (selected != null)
            {
                int newIndex = _displayedItems.IndexOf(selected);
                if (newIndex >= 0)
                {
                    ItemsListBox.SelectedIndex = newIndex;
                }
            }
        }
    }
}