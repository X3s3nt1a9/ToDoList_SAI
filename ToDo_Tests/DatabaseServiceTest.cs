using Microsoft.VisualStudio.TestTools.UnitTesting;
using ToDo_Core.Models;
using ToDo_Core.Services;

namespace ToDo_Tests
{
    [TestClass]
    public class DatabaseServiceTests
    {
        [TestMethod]
        public void GetTasks_ВозвращаетПустойСписок_ЕслиЗадачиОтсутствуют()
        {
            var db = new DatabaseService("Data Source=:memory:");

            var tasks = db.GetTasks();

            Assert.IsNotNull(tasks);
            Assert.HasCount(0, tasks);
        }

        [TestMethod]
        public void ДобавитьЗадачуСохраняющуюКорректные_Свойства()
        {
            var db = new DatabaseService("Data Source=:memory:");

            db.AddTask("Купить молоко", 1);
            var tasks = db.GetTasks();

            Assert.HasCount(1, tasks);
        }

        [TestMethod]
        public void AddTask_SavesCorrectProperties()
        {
            var db = new DatabaseService("Data Source=:memory:");
            string expectedTitle = "Сдать лабораторную работу";
            int expectedCategory = 2;

            db.AddTask(expectedTitle, expectedCategory);
            var tasks = db.GetTasks();

            Assert.HasCount(1, tasks);
            Assert.AreEqual(expectedTitle, tasks[0].Title);
            Assert.AreEqual(expectedCategory, tasks[0].CategoryId);
            Assert.IsFalse(tasks[0].IsDone);
        }

        [TestMethod]
        public void DeleteTask_RemovesTaskFromDatabase()
        {
            var db = new DatabaseService("Data Source=:memory:");
            db.AddTask("Задача на удаление", 3);
            var tasksBefore = db.GetTasks();
            int taskId = tasksBefore[0].Id;

            db.DeleteTask(taskId);
            var tasksAfter = db.GetTasks();

            Assert.IsEmpty(tasksAfter);
        }

        [TestMethod]
        public void ОбновитьСтатусВыполненияЗадачи_Task_Saves()
        {
            var db = new DatabaseService("Data Source=:memory:");
            db.AddTask("Выполнить задачу", 1);
            var task = db.GetTasks()[0];

            task.IsDone = true;
            db.UpdateTask(task);

            var updatedTasks = db.GetTasks();
            Assert.IsTrue(updatedTasks[0].IsDone);
        }

        [TestMethod]
        public void ОбновлениеЗадачи_СохранениеНовогоНазванияИКатегории()
        {
            var db = new DatabaseService("Data Source=:memory:");
            db.AddTask("Старый заголовок", 1);
            var task = db.GetTasks()[0];

            task.Title = "Новый заголовок";
            task.CategoryId = 3;
            db.UpdateTask(task);

            var updatedTasks = db.GetTasks();
            Assert.AreEqual("Новый заголовок", updatedTasks[0].Title);
            Assert.AreEqual(3, updatedTasks[0].CategoryId);
        }

        [TestMethod]
        public void ДобавлениеНесколькихЗадач_СохранениеВсехЭлементов()
        {
            var db = new DatabaseService("Data Source=:memory:");

            db.AddTask("Задача 1", 1);
            db.AddTask("Задача 2", 2);
            db.AddTask("Задача 3", 3);
            var tasks = db.GetTasks();

            Assert.HasCount(3, tasks);
            Assert.AreEqual("Задача 1", tasks[0].Title);
            Assert.AreEqual("Задача 2", tasks[1].Title);
            Assert.AreEqual("Задача 3", tasks[2].Title);
        }
    }
}