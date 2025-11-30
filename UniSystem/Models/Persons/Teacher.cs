using System;
using System.Collections.Generic;
using System.Collections.Generic;
using UniSystem.Interfaces;

namespace UniSystem.Models.Persons
{
    public class Teacher : Person
    {
        public string Department { get; private set; }
        public List<ICourse> TeachingCourses { get; private set; }

        public Teacher(string id, string name, string email, string department)
            : base(id, name, email)
        {
            Department = department;
            TeachingCourses = new List<ICourse>();
        }

        public void AssignToCourse(ICourse course)
        {
            if (!TeachingCourses.Contains(course))
            {
                TeachingCourses.Add(course);
                course.Instructor = this;
                Console.WriteLine($"Преподаватель {Name} назначен на курс {course.Name}");
            }
        }

        public void RemoveFromCourse(ICourse course)
        {
            if (TeachingCourses.Contains(course))
            {
                TeachingCourses.Remove(course);
                course.Instructor = null!;
                Console.WriteLine($"Преподаватель {Name} удален с курса {course.Name}");
            }
        }

        public List<ICourse> GetTeachingCourses()
        {
            return new List<ICourse>(TeachingCourses);
        }

        public override string GetInfo()
        {
            return $"Преподаватель: {Name}\n" +
                   $"ID: {Id}\n" +
                   $"Email: {Email}\n" +
                   $"Кафедра: {Department}\n" +
                   $"Количество курсов: {TeachingCourses.Count}";
        }
    }
}