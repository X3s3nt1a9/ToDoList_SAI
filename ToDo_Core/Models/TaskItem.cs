using System.Collections.Generic;
using ToDo_Core.Models;

namespace ToDo_Core.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsDone { get; set; }
        public int CategoryId { get; set; } = 3;
        public List<Subtask> Subtasks { get; set; } = new();
    }
}