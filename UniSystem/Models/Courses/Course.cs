using System.Collections.Generic;
using UniSystem.Interfaces;
using UniSystem.Models.Persons;

namespace UniSystem.Models.Courses
{
    public abstract class Course : ICourse
    {
        public string CourseId { get; protected set; }
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public Teacher? Instructor { get; set; }
        public List<Student> Students { get; protected set; }

        protected Course(string courseId, string name, string description)
        {
            CourseId = courseId;
            Name = name;
            Description = description;
            Students = new List<Student>();
        }

        public virtual void AddStudent(Student student)
        {
            if (!Students.Contains(student))
            {
                Students.Add(student);
                Console.WriteLine($"Студент {student.Name} добавлен на курс {Name}");
            }
        }

        public virtual void RemoveStudent(Student student)
        {
            if (Students.Contains(student))
            {
                Students.Remove(student);
                Console.WriteLine($"Студент {student.Name} удален с курса {Name}");
            }
        }

        public abstract string GetCourseInfo();
    }
}