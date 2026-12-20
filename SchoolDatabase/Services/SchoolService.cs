using Microsoft.EntityFrameworkCore;
using SchoolDatabase.Data;
using SchoolDatabase.Dtos;
using SchoolDatabase.Models;

namespace SchoolDatabase.Services;

internal class SchoolService(SchoolDbContext context)
{
    private readonly SchoolDbContext _context = context;

    public IReadOnlyList<Student> GetAllStudents(StudentSortKey sortKey, SortDirection direction)
    {
        IQueryable<Student> query = _context.Students.Include(s => s.Class);

        query = sortKey switch
        {
            StudentSortKey.FirstName => direction == SortDirection.Ascending
                ? query.OrderBy(s => s.FirstName)
                : query.OrderByDescending(s => s.FirstName),
            StudentSortKey.LastName => direction == SortDirection.Ascending
                ? query.OrderBy(s => s.LastName)
                : query.OrderByDescending(s => s.LastName),
            _ => query
        };

        return [.. query];
    }

    public IReadOnlyList<SchoolClass> GetAllClasses()
    {
        return [.. _context.SchoolClasses.Include(c => c.Mentor).OrderBy(c => c.Name)];
    }

    public IReadOnlyList<Student> GetStudentsByClass(SchoolClass schoolClass)
    {
        return [.. _context.Students.Include(s => s.Class).Where(s => s.ClassId == schoolClass.ClassId)];
    }

    public IReadOnlyList<Staff> GetStaff(string? position)
    {
        IQueryable<Staff> query = _context.Staff;

        if (!string.IsNullOrWhiteSpace(position))
        {
            query = query.Where(s => s.Position == position);
        }

        return [.. query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName)];
    }

    public void AddStudent(StudentDto dto)
    {
        var student = new Student
        { 
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            SocialSecurityNumber = dto.SocialSecurityNumber,
            ClassId = dto.ClassId,
        };

        _context.Students.Add(student);
        _context.SaveChanges();
    }

    public void AddStaff(StaffDto dto)
    {
        var staff = new Staff
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            SocialSecurityNumber = dto.SocialSecurityNumber,
            Position = dto.Position
        };

        _context.Staff.Add(staff);
        _context.SaveChanges();
    }
}
