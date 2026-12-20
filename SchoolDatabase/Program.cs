using SchoolDatabase.Controllers;
using SchoolDatabase.Data;
using SchoolDatabase.Services;
using SchoolDatabase.Views;

var initializer = new DatabaseInitializer();
initializer.Initialize();

var context = new SchoolDbContext();

var view = new ConsoleView();
var service = new SchoolService(context);
var controller = new ApplicationController(view, service);

controller.Run();
