using WebApplication1.Models;

namespace WebApplication1.Services;

public class DemoStudentStore
{
    private readonly List<Student> _students =
    [
        new Student
        {
            Id = 1,
            Name = "Ana Cruz",
            Email = "ana@example.com",
            Course = "Computer Science"
        }
    ];

    public List<Student> GetAll() => _students.Select(Copy).ToList();

    public Student? GetById(int id)
    {
        var found = _students.FirstOrDefault(s => s.Id == id);
        return found is null ? null : Copy(found);
    }

    public void Add(Student student)
    {
        var nextId = _students.Count == 0 ? 1 : _students.Max(s => s.Id) + 1;
        student.Id = nextId;
        _students.Add(Copy(student));
    }

    private static Student Copy(Student student) => new Student
    {
        Id = student.Id,
        Name = student.Name,
        Email = student.Email,
        Course = student.Course
    };
}