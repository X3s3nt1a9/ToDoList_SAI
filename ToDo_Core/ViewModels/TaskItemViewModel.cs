using System.Collections.Generic;
using System.Windows.Input;
using ToDo_Core.Models;
using ToDo_Core.Services;
using ToDo_Core.ViewModels;

namespace ToDo_Core.ViewModels
{
    public class TaskItemViewModel : ObservableObject
    {
        private readonly TaskItem _task;
        private readonly DatabaseService _db;
        private readonly MainViewModel _main;
        private string _newSubtaskTitle = "";

        public ICommand DeleteTaskCommand { get; }
        public ICommand AddSubtaskCommand { get; }
        public List<SubtaskViewModel> Subtasks { get; } = new();

        public TaskItemViewModel(TaskItem task, DatabaseService db, MainViewModel main)
        {
            _task = task;
            _db = db;
            _main = main;

            DeleteTaskCommand = new Command(DeleteTask);
            AddSubtaskCommand = new Command(AddSubtask);

            foreach (var sub in task.Subtasks)
            {
                Subtasks.Add(new SubtaskViewModel(sub, db, main));
            }
        }

        public int Id => _task.Id;
        public string Title => _task.Title;

        public bool IsDone
        {
            get => _task.IsDone;
            set
            {
                _task.IsDone = value;
                OnPropertyChanged();
                _db.UpdateTask(_task);
            }
        }

        public string Color
        {
            get
            {
                foreach (var cat in Categories.All)
                    if (cat.Id == _task.CategoryId) return cat.Color;
                return "#9E9E9E";
            }
        }

        public string CategoryName
        {
            get
            {
                foreach (var cat in Categories.All)
                    if (cat.Id == _task.CategoryId) return cat.Name;
                return "Другое";
            }
        }

        public string NewSubtaskTitle
        {
            get => _newSubtaskTitle;
            set { _newSubtaskTitle = value; OnPropertyChanged(); }
        }

        private void DeleteTask()
        {
            _db.DeleteTask(_task.Id);
            _main.ReloadTasks();
        }

        private void AddSubtask()
        {
            if (!string.IsNullOrWhiteSpace(NewSubtaskTitle))
            {
                _db.AddSubtask(_task.Id, NewSubtaskTitle);
                NewSubtaskTitle = "";
                _main.ReloadTasks();
            }
        }
    }
}