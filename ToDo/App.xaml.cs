using Microsoft.Maui.Storage;
using System.IO;
using ToDo;
using ToDo_Core.Services;

namespace ToDo;

public partial class App : Application
{
    public static DatabaseService Database { get; set; } = null!;

    public App()
    {
        InitializeComponent();

        string path = Path.Combine(FileSystem.AppDataDirectory, "todo.db");
        Database = new DatabaseService("Data Source=" + path);

        MainPage = new AppShell();
    }
}