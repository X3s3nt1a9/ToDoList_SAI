using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;
using ToDo_Core.Models;

namespace ToDo_Core.Services
{
    public class DatabaseService
    {
        private readonly SqliteConnection _connection;

        public DatabaseService(string connectionString)
        {
            _connection = new SqliteConnection(connectionString);
            _connection.Open();
            CreateTables();
        }

        private void CreateTables()
        {
            _connection.Execute(
                "CREATE TABLE IF NOT EXISTS Tasks (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Title TEXT NOT NULL, " +
                "IsDone INTEGER NOT NULL DEFAULT 0, " +
                "CategoryId INTEGER NOT NULL DEFAULT 3)");
        }

        public void AddTask(string title, int categoryId)
        {
            _connection.Execute(
                "INSERT INTO Tasks (Title, CategoryId) VALUES (@title, @categoryId)",
                new { title, categoryId });
        }

        public List<TaskItem> GetTasks()
        {
            return _connection.Query<TaskItem>(
                "SELECT Id, Title, IsDone, CategoryId FROM Tasks").ToList();
        }

        public void DeleteTask(int taskId)
        {
            _connection.Execute("DELETE FROM Tasks WHERE Id = @taskId", new { taskId });
        }

        public void UpdateTask(TaskItem task)
        {
            _connection.Execute(
                "UPDATE Tasks SET Title = @title, IsDone = @isDone, CategoryId = @categoryId WHERE Id = @id",
                new { title = task.Title, isDone = task.IsDone, categoryId = task.CategoryId, id = task.Id });
        }
    }
}