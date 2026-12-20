using SchoolDatabase.Views;

namespace SchoolDatabase.Controllers;

internal class ApplicationController(ConsoleView view)
{
    private readonly ConsoleView _view = view;

    public void Run()
    {
        while (true)
        {
            MenuAction action = _view.ShowMainMenu();

            switch (action)
            {
                case MenuAction.ShowStudents:
                    break;

                case MenuAction.ShowStudentsInClass:
                    break;

                case MenuAction.ShowStudentCountPerClass:
                    break;

                case MenuAction.ShowStaff:
                    break;

                case MenuAction.ShowCourseStatistics:
                    break;

                case MenuAction.AddStudent:
                    break;

                case MenuAction.AddStaff:
                    break;

                case MenuAction.Exit:
                    return;
            }
        }
    }
}
