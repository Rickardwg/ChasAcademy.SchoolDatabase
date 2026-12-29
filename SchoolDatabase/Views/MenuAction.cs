using System.ComponentModel.DataAnnotations;

namespace SchoolDatabase.Views;

internal enum MenuAction
{
    [Display(Name = "Show all students")]
    ShowStudents,

    [Display(Name = "Show students in a class")]
    ShowStudentsInClass,

    [Display(Name = "Show student count for every class")]
    ShowStudentCountPerClass,

    [Display(Name = "Show all staff")]
    ShowStaff,

    [Display(Name = "Show course statistics")]
    ShowCourseStatistics,

    [Display(Name = "Show teacher count per department")]
    ShowTeacherCountPerDepartment,

    [Display(Name = "Show students with courses and grades")]
    ShowStudentsWithCourseInfo,

    [Display(Name = "Show all active courses")]
    ShowActiveCourses,

    [Display(Name = "Show staff employment information")]
    ShowStaffEmployment,

    [Display(Name = "Show students awaiting grades")]
    ShowStudentsAwaitingGrades,

    [Display(Name = "Show monthly department costs")]
    ShowDepartmentCosts,

    [Display(Name = "Show grades per teacher")]
    ShowTeacherGradeCount,

    [Display(Name = "Add new student")]
    AddStudent,

    [Display(Name = "Add new staff-member")]
    AddStaff,

    [Display(Name = "Exit")]
    Exit
}
