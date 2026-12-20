using SchoolDatabase.Controllers;
using SchoolDatabase.Data;
using SchoolDatabase.Views;

var initializer = new DatabaseInitializer();
initializer.Initialize();

var view = new ConsoleView();
var controller = new ApplicationController(view);

controller.Run();
