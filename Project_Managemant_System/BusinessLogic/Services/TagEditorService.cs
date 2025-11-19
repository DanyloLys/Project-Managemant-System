using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class TagEditorService : ITagEditor
    {
        public bool TryAddTag(string name, out string message)
        {
            message = "";
            name = name.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(name))
            {
                message = "❌ Тег не може бути порожнім!";
                return false;
            }

            if (TagList.Tags.Any(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                message = "⚠️ Такий тег вже існує!";
                return false;
            }

            TagList.Tags.Add(new Tag(name));
            message = $"✅ Тег '{name}' успішно додано!";
            return true;
        }

        public bool TryEditTag(int index, string newName, Menu menu, out string message)
        {
            message = "";

            if (index < 1 || index > TagList.Tags.Count)
            {
                message = "⚠️ Тегу з таким номером не існує!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(newName))
            {
                message = "❌ Тег не може бути порожнім!";
                return false;
            }

            if (TagList.Tags.Any(t => t.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            {
                message = "⚠️ Такий тег вже існує!";
                return false;
            }

            var tagToEdit = TagList.Tags[index - 1];

            string oldName = tagToEdit.Name;
            tagToEdit.Name = newName.ToLower();

            foreach (MenuItem item in menu.items)
            {
                foreach (Tag tag in item.Tags)
                {
                    if (tag.Id.Equals(tagToEdit.Id))
                    {
                        tag.Name = tagToEdit.Name;
                    }
                }
            }

            message = $"✅ Тег '{oldName}' успішно змінено на '{newName.ToLower()}'!";
            return true;
        }

        public bool TryDeleteTag(int index, Menu menu, out string message)
        {
            message = "";

            if (index < 1 || index > TagList.Tags.Count)
            {
                message = "⚠️ Тегу з таким номером не існує!";
                return false;
            }

            var tagToRemove = TagList.Tags[index - 1];

            foreach (MenuItem item in menu.items)
            {
                var tagsToDelete = item.Tags
                    .Where(t => t.Id.Equals(tagToRemove.Id))
                    .ToList();

                foreach (var tag in tagsToDelete)
                    item.Tags.Remove(tag);
            }

            TagList.Tags.Remove(tagToRemove);

            message = $"✅ Тег '{tagToRemove.Name}' успішно видалено!";
            return true;
        }

    }
}
