using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Services
{
    public static class DataTools
    {
        // ==================== ДЕЛЕГАТЫ (явное объявление) ====================

        public delegate bool ItemFilterPredicate(Item item);
        public delegate bool ItemSortComparison(Item first, Item second);

        // ==================== КРИТЕРИИ ФИЛЬТРАЦИИ ====================

        public static bool IsCostAbove5000(Item item)
        {
            bool result = false;
            if (item.Cost > 5000)
            {
                result = true;
            }
            return result;
        }

        public static bool IsCategory(Item item, Category category)
        {
            bool result = false;
            if (item.Category == category)
            {
                result = true;
            }
            return result;
        }

        public static bool NameContains(Item item, string substring)
        {
            bool result = true;
            if (string.IsNullOrWhiteSpace(substring) == false)
            {
                int index = item.Name.IndexOf(substring, StringComparison.OrdinalIgnoreCase);
                if (index < 0)
                {
                    result = false;
                }
            }
            return result;
        }

        // ==================== МЕТОД ФИЛЬТРАЦИИ ====================

        public static List<Item> Filter(List<Item> items, ItemFilterPredicate predicate)
        {
            List<Item> result = new List<Item>();
            int count = items.Count;
            for (int i = 0; i < count; i++)
            {
                Item currentItem = items[i];
                bool passes = predicate(currentItem);
                if (passes == true)
                {
                    result.Add(currentItem);
                }
            }
            return result;
        }

        // Устаревшие методы для совместимости
        [System.Obsolete("Используйте Filter(items, IsCostAbove5000)")]
        public static List<Item> FilterByCostAbove5000(List<Item> items)
        {
            return Filter(items, IsCostAbove5000);
        }

        [System.Obsolete("Используйте Filter с анонимным методом")]
        public static List<Item> FilterByCategory(List<Item> items, Category category)
        {
            return Filter(items, delegate (Item item) { return IsCategory(item, category); });
        }

        // ==================== КРИТЕРИИ СОРТИРОВКИ ====================

        public static bool CompareByNameAsc(Item first, Item second)
        {
            int comparison = string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase);
            bool result = false;
            if (comparison < 0)
            {
                result = true;
            }
            return result;
        }

        public static bool CompareByCostAsc(Item first, Item second)
        {
            bool result = false;
            if (first.Cost < second.Cost)
            {
                result = true;
            }
            return result;
        }

        public static bool CompareByCostDesc(Item first, Item second)
        {
            bool result = false;
            if (first.Cost > second.Cost)
            {
                result = true;
            }
            return result;
        }

        // ==================== МЕТОД СОРТИРОВКИ ====================

        public static void Sort(List<Item> items, ItemSortComparison comparison)
        {
            int n = items.Count;
            for (int i = 0; i < n; i++)
            {
                for (int j = 1; j < n; j++)
                {
                    bool shouldSwap = comparison(items[j], items[j - 1]);
                    if (shouldSwap == true)
                    {
                        Item temp = items[j];
                        items[j] = items[j - 1];
                        items[j - 1] = temp;
                    }
                }
            }
        }
    }
}