using System.Collections.Generic;
using UniSystem.Models.Persons;

namespace UniSystem.Interfaces
{
    public interface ICourse
    {
        string CourseId { get; }
        string Name { get; }
        string Description { get; }
        Teacher? Instructor { get; set; }
        List<Student> Students { get; }
        void AddStudent(Student student);
        void RemoveStudent(Student student);
        string GetCourseInfo();
    }
}