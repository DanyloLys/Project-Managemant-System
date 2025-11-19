using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class MenuEditorService : IMenuEditor
    {
        public bool TryAddItem(Menu menu, string name, decimal price, decimal costPrice, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(name))
            {
                message = "❌ Назва не може бути порожньою!";
                return false;
            }

            if (menu.items.Exists(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                message = "❌ Позиція з такою назвою вже існує!";
                return false;
            }

            if (price <= 0)
            {
                message = "❌ Невірна ціна!";
                return false;
            }

            if (costPrice < 0)
            {
                message = "❌ Невірна собівартість!";
                return false;
            }

            menu.items.Add(new MenuItem(name, price, costPrice));
            message = $"✅ Позицію '{name}' успішно додано!";
            return true;
        }

        public bool TryEditItem(MenuItem item, string? newName, decimal? newPrice, decimal? newCostPrice, out string message)
        {
            message = "";

            if (newName != null)
            {
                if (string.IsNullOrWhiteSpace(newName))
                {
                    message = "❌ Назва не може бути порожньою!";
                    return false;
                }
                item.Name = newName;
                message = "✅ Назву оновлено!";
                return true;
            }

            if (newPrice != null)
            {
                if (newPrice <= 0)
                {
                    message = "❌ Невірна ціна!";
                    return false;
                }
                item.Price = newPrice.Value;
                message = "✅ Ціну оновлено!";
                return true;
            }

            if (newCostPrice != null)
            {
                if (newCostPrice < 0)
                {
                    message = "❌ Невірна собівартість!";
                    return false;
                }
                item.CostPrice = newCostPrice.Value;
                message = "✅ Собівартість оновлено!";
                return true;
            }

            message = "❌ Невірні дані для редагування!";
            return false;
        }

        public bool TryRemoveItem(Menu menu, int index, out string message)
        {
            message = "";

            if (index <= 0 || index > menu.items.Count)
            {
                message = "❌ Невірний номер!";
                return false;
            }

            menu.items.RemoveAt(index - 1);
            message = "🗑️ Позицію видалено!";
            return true;
        }

        public bool TryChangeStatus(MenuItem item, int choice, out string message)
        {
            message = "";

            switch (choice)
            {
                case 1:
                    item.IsBlocked = !item.IsBlocked;
                    message = item.IsBlocked ? "🚫 Позицію заблоковано." : "✅ Позицію розблоковано.";
                    return true;
                case 2:
                    item.IsPriority = !item.IsPriority;
                    message = item.IsPriority ? "⭐ Позицію зроблено пріоритетною." : "⚪ Пріоритет знято.";
                    return true;
                default:
                    message = "❌ Невірний вибір!";
                    return false;
            }
        }

        public bool TryAddTagToItem(MenuItem item, Tag tag, out string message)
        {
            message = "";

            if (item.Tags.Any(t => t.Id == tag.Id))
            {
                message = $"⚠️ Тег '{tag}' вже додано!";
                return false;
            }

            item.Tags.Add(tag);
            message = $"➕ Тег '{tag}' додано!";
            return true;
        }

        public bool TryDeleteTagFromItem(MenuItem item, int tagIndex, out string message)
        {
            message = "";

            if (tagIndex < 0 || tagIndex >= item.Tags.Count)
            {
                message = "❌ Невірний номер тегу!";
                return false;
            }

            var tag = item.Tags[tagIndex];
            item.Tags.Remove(tag);
            message = $"✅ Тег '{tag}' видалено!";
            return true;
        }

    }
}
