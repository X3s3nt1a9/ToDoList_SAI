// ViewModels/MainViewModel.cs
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using ToDo_Core.Models;
using ToDo_Core.Services;
using ToDo_Core.ViewModels;

namespace ToDo_Core.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private string _newTaskTitle = "";
        private Category _selectedCategory;

        public ObservableCollection<TaskItemViewModel> Tasks { get; } = new();
        public List<Category> CategoryList { get; } = Categories.All;

        public ICommand AddTaskCommand { get; }
        public ICommand SelectCategoryCommand { get; }

        public ICommand SelectProductsCommand { get; }
        public ICommand SelectHomeCommand { get; }

        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set { _newTaskTitle = value; OnPropertyChanged(); }
        }

        public Category SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        public MainViewModel(DatabaseService db)
        {
            _db = db;
            _selectedCategory = CategoryList[0];

            AddTaskCommand = new Command(AddTask);
            SelectProductsCommand = new Command(() => SelectedCategory = CategoryList[0]);
            SelectHomeCommand = new Command(() => SelectedCategory = CategoryList[1]);

            ReloadTasks();
        }

        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                int catId = SelectedCategory?.Id ?? 3;
                _db.AddTask(NewTaskTitle, catId);
                NewTaskTitle = "";
                ReloadTasks();
            }
        }

        public void ReloadTasks()
        {
            Tasks.Clear();
            var tasksFromDb = _db.GetTasks();
            foreach (var t in tasksFromDb)
            {
                Tasks.Add(new TaskItemViewModel(t, _db, this));
            }
        }
    }
}