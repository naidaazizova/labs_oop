using System;
using System.Collections.Generic;
using System.Collections.Generic;
using UniSystem.Interfaces;

namespace UniSystem.Models.Persons
{
    public class Student : Person
    {
        public string Major { get; private set; }
        public int Year { get; private set; }
        public List<ICourse> EnrolledCourses { get; private set; }

        public Student(string id, string name, string email, string major, int year)
            : base(id, name, email)
        {
            Major = major;
            Year = year;
            EnrolledCourses = new List<ICourse>();
        }

        public void EnrollInCourse(ICourse course)
        {
            if (!EnrolledCourses.Contains(course))
            {
                EnrolledCourses.Add(course);
                course.AddStudent(this);
                Console.WriteLine($"Студент {Name} записан на курс {course.Name}");
            }
        }

        public void DropCourse(ICourse course)
        {
            if (EnrolledCourses.Contains(course))
            {
                EnrolledCourses.Remove(course);
                course.RemoveStudent(this);
                Console.WriteLine($"Студент {Name} отчислен с курса {course.Name}");
            }
        }

        public override string GetInfo()
        {
            return $"Студент: {Name}\n" +
                   $"ID: {Id}\n" +
                   $"Email: {Email}\n" +
                   $"Специальность: {Major}\n" +
                   $"Год обучения: {Year}\n" +
                   $"Количество курсов: {EnrolledCourses.Count}";
        }
    }
}