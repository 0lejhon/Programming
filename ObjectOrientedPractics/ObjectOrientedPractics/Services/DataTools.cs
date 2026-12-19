using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Services
{
    public static class DataTools
    {

        public static List<Item> Filter(List<Item> items, Func<Item, bool> predicate)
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

        public static List<Item> Sort(List<Item> items, Func<List<Item>, List<Item>> sorter)
        {
            List<Item> result = sorter(items);
            return result;
        }

        public static List<Item> SortByNameAsc(List<Item> items)
        {
            return BubbleSort(items, CompareByNameAsc);
        }

        public static List<Item> SortByCostAsc(List<Item> items)
        {
            return BubbleSort(items, CompareByCostAsc);
        }

        public static List<Item> SortByCostDesc(List<Item> items)
        {
            return BubbleSort(items, CompareByCostDesc);
        }

        private static List<Item> BubbleSort(List<Item> items, Func<Item, Item, bool> comparison)
        {
            List<Item> result = new List<Item>(items);
            int n = result.Count;
            for (int i = 0; i < n; i++)
            {
                for (int j = 1; j < n; j++)
                {
                    bool shouldSwap = comparison(result[j], result[j - 1]);
                    if (shouldSwap == true)
                    {
                        Item temp = result[j];
                        result[j] = result[j - 1];
                        result[j - 1] = temp;
                    }
                }
            }
            return result;
        }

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
    }
}