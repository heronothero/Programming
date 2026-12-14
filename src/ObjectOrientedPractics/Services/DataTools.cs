using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Предоставляет вспомогательные методы для работы со списками товаров (фильтрация и сортировка)
    /// </summary>
    public static class DataTools
    {
        /// <summary>
        /// Фильтрует список товаров по заданному условию
        /// </summary>
        /// <param name="items">Исходный список товаров</param>
        /// <param name="filter">Функция-фильрт</param>
        /// <returns>Результат фильтра списка товаров</returns>
        public static List<Item> Filter(List<Item> items, Func<Item, bool> filter)
        {
            List<Item> result = new List<Item>();

            if (items == null || filter == null)
            {
                return result;
            }

            foreach (var item in items)
            {
                if (filter(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        /// <summary>
        /// Проверяет, что стоимость товара превышает 5000.
        /// Критерий используется для демонстрации фильтрации через делегат.
        /// </summary>
        /// <param name="item">Товар для проверки</param>
        /// <returns>True, если стоимость товара больше 5000</returns>
        public static bool IsCostAbove5000(Item item)
        {
            return item != null && item.Cost > 5000m;
        }

        /// <summary>
        /// Проверяет, относится ли товар к первой категории перечисления.
        /// </summary>
        /// <param name="item">Товар для проверки</param>
        /// <returns>True, если товар относится к категории «Наушники»</returns>
        public static bool IsFirstCategory(Item item)
        {
            return item != null && item.Category == Category.Наушники;
        }

        /// <summary>
        /// Возвращает товары стоимостью выше 5000 без использования LINQ.
        /// </summary>
        /// <param name="items">Исходный список товаров</param>
        /// <returns>Новый список отфильтрованных товаров</returns>
        public static List<Item> FilterByCostAbove5000(List<Item> items)
        {
            return Filter(items, IsCostAbove5000);
        }

        /// <summary>
        /// Возвращает товары первой категории без использования LINQ.
        /// </summary>
        /// <param name="items">Исходный список товаров</param>
        /// <returns>Новый список отфильтрованных товаров</returns>
        public static List<Item> FilterByFirstCategory(List<Item> items)
        {
            return Filter(items, IsFirstCategory);
        }

        /// <summary>
        /// Сортирует список товаров с использованием переданной функции сортировки
        /// </summary>
        /// <param name="items">Текущий список товаов</param>
        /// <param name="sorter">Функция сортировки</param>
        /// <returns>Результат сортировки</returns>
        public static List<Item> Sort(List<Item> items, Func<List<Item>, List<Item>> sorter)
        {
            return sorter(items);
        }

        /// <summary>
        /// Сортирует товары по названию в алфавитном порядке
        /// </summary>
        public static List<Item> SortByName(List<Item> items)
        {
            return items.OrderBy(i => i.Name).ToList();
        }

        /// <summary>
        /// Сортирует товары по возрастанию стоимости
        /// </summary>
        public static List<Item> SortByCostAsc(List<Item> items)
        {
            return items.OrderBy(i => i.Cost).ToList();
        }

        /// <summary>
        /// Сортирует товары по уменьшению стоимости
        /// </summary>
        public static List<Item> SortByCostDesc(List<Item> items)
        {
            return items.OrderByDescending(i => i.Cost).ToList();
        }
    }
}
