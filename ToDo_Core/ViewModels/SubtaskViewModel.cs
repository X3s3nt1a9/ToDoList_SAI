using System.Windows.Input;
using ToDo_Core.Services;
using ToDo_Core.ViewModels;
using ToDo_Core.Models;

namespace ToDo_Core.ViewModels
{
    public class SubtaskViewModel : ObservableObject
    {
        private readonly Subtask _subtask;
        private readonly DatabaseService _db;
        private readonly MainViewModel _main;

        public ICommand DeleteSubtaskCommand { get; }

        public SubtaskViewModel(Subtask subtask, DatabaseService db, MainViewModel main)
        {
            _subtask = subtask;
            _db = db;
            _main = main;
            DeleteSubtaskCommand = new Command(DeleteSubtask);
        }

        public int Id => _subtask.Id;
        public string Title => _subtask.Title;

        public bool IsDone
        {
            get => _subtask.IsDone;
            set
            {
                _subtask.IsDone = value;
                OnPropertyChanged();
                _db.UpdateSubtask(_subtask);
            }
        }

        private void DeleteSubtask()
        {
            _db.DeleteSubtask(_subtask.Id);
            _main.ReloadTasks();
        }
    }
}