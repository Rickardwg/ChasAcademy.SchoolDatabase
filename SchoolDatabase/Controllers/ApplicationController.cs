using SchoolDatabase.Dtos;
using SchoolDatabase.Models;
using SchoolDatabase.Services;
using SchoolDatabase.Views;

namespace SchoolDatabase.Controllers;

internal class ApplicationController(ConsoleView view, SchoolService service)
{
    private readonly ConsoleView _view = view;
    private readonly SchoolService _service = service;

    public void Run()
    {
        while (true)
        {
            MenuAction action = _view.ShowMainMenu();

            switch (action)
            {
                case MenuAction.ShowStudents:
                    ShowAllStudents();
                    break;

                case MenuAction.ShowStudentsInClass:
                    ShowStudentsInClass();
                    break;

                case MenuAction.ShowStudentCountPerClass:
                    ShowStudentCountPerClass();
                    break;

                case MenuAction.ShowStaff:
                    ShowStaff();
                    break;

                case MenuAction.ShowCourseStatistics:
                    ShowCourseStatistics();
                    break;

                case MenuAction.ShowTeacherCountPerDepartment:
                    ShowTeacherCountPerDepartment();
                    break;

                case MenuAction.ShowStudentsWithCourseInfo:
                    ShowStudentsWithCourseInfo();
                    break;

                case MenuAction.ShowActiveCourses:
                    ShowActiveCourses();
                    break;

                case MenuAction.ShowStaffEmployment:
                    ShowStaffEmploymentInfo();
                    break;

                case MenuAction.ShowStudentsAwaitingGrades:
                    ShowStudentsAwaitingGrades();
                    break;

                case MenuAction.ShowDepartmentCosts:
                    ShowDepartmentCosts();
                    break;

                case MenuAction.ShowTeacherGradeCount:
                    ShowTeacherGradeCount();
                    break;

                case MenuAction.AddStudent:
                    AddStudent();
                    break;

                case MenuAction.AddStaff:
                    AddStaff();
                    break;

                case MenuAction.Exit:
                    return;
            }
        }
    }

    private void ShowAllStudents()
    {
        StudentSortKey sortKey = _view.ReadStudentSortKey();
        SortDirection direction = _view.ReadSortDirection();

        IReadOnlyList<Student> students = _service.GetAllStudents(sortKey, direction);

        _view.ShowAllStudents(students);
    }

    private void ShowStudentsInClass()
    {
        IReadOnlyList<SchoolClass> classes = _service.GetAllClasses();
        SchoolClass schoolClass = _view.ReadClass(classes);
        IReadOnlyList<Student> students = _service.GetStudentsByClass(schoolClass);

        _view.ShowAllStudents(students);
    }

    private void ShowStaff()
    {
        IReadOnlyList<JobTitle> jobTitles = _service.GetAllJobTitles();
        string? jobTitle = _view.ReadJobTitleFilter(jobTitles);
        IReadOnlyList<Staff> staff = _service.GetStaff(jobTitle);
        _view.ShowStaff(staff);
    }

    private void ShowTeacherCountPerDepartment()
    {
        IReadOnlyList<DepartmentTeacherCountDto> dtos = _service.GetTeacherCountPerDepartment();
        _view.ShowTeacherCountPerDepartment(dtos);
    }

    private void ShowStudentsWithCourseInfo()
    {
        IReadOnlyList<Student> students = _service.GetStudentsWithCourseInfo();
        _view.ShowStudentsWithCourseInfo(students);
    }

    private void ShowActiveCourses()
    {
        IReadOnlyList<Course> courses = _service.GetAllActiveCourses();
        _view.ShowAllActiveCourses(courses);
    }

    private void ShowStaffEmploymentInfo()
    {
        IReadOnlyList<StaffEmploymentDto> dtos = _service.GetStaffEmploymentInfo();
        _view.ShowStaffEmployment(dtos);
    }

    private void ShowStudentsAwaitingGrades()
    {
        IReadOnlyList<StudentAwaitingGradeDto> dtos = _service.GetStudentsAwaitingGrades();
        _view.ShowStudentsAwaitingGrades(dtos);
    }

    private void ShowDepartmentCosts()
    {
        IReadOnlyList<DepartmentCostsDto> dtos = _service.GetDepartmentCosts();
        _view.ShowDepartmentCosts(dtos);
    }

    private void ShowTeacherGradeCount()
    {
        IReadOnlyList<TeacherGradeCountDto> dtos = _service.GetTeacherGradeCounts();
        _view.ShowTeacherGradeCounts(dtos);
    }

    private void AddStudent()
    {
        IReadOnlyList<SchoolClass> classes = _service.GetAllClasses();
        SchoolClass schoolClass = _view.ReadClass(classes);

        var dto = new StudentDto(
            _view.ReadString("First name:"),
            _view.ReadString("Last name:"),
            _view.ReadSocialSecurityNumber(),
            schoolClass.ClassId);

        _service.AddStudent(dto);
    }

    private void AddStaff()
    {
        IReadOnlyList<JobTitle> jobTitles = _service.GetAllJobTitles();
        IReadOnlyList<Department> departments = _service.GetAllDepartments();

        var dto = new StaffDto(
            _view.ReadString("First name:"),
            _view.ReadString("Last name:"),
            _view.ReadSocialSecurityNumber(),
            _view.ReadDate("Employment date:"),
            _view.ReadPositiveDecimal("Monthly salary:"),
            _view.ReadJobTitle(jobTitles).JobTitleId,
            _view.ReadDepartment(departments).DepartmentId);

        _service.AddStaff(dto);
    }

    private void ShowStudentCountPerClass()
    {
        IReadOnlyList<ClassStudentCountDto> dtos = _service.GetStudentCountPerClass();
        _view.ShowStudentCountPerClass(dtos);
    }

    private void ShowCourseStatistics()
    {
        IReadOnlyList<CourseStatisticsDto> dtos = _service.GetCourseStatistics();
        _view.ShowCourseStatistics(dtos);
    }
}
