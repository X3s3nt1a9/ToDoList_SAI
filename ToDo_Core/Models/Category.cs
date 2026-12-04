using System.Collections.Generic;

namespace ToDo_Core.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Color { get; set; } = "";
        public override string ToString() => Name;
    }

    public static class Categories
    {
        public static List<Category> All = new()
        {
            new Category { Id = 1, Name = "Учёба", Color = "#512BD4" },
            new Category { Id = 2, Name = "Работа", Color = "#2196F3" },
            new Category { Id = 3, Name = "Личное", Color = "#4CAF50" }
        };
    }
}