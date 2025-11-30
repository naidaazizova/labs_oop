using System.Collections.Generic;
using System.Linq;
using UniSystem.Interfaces;
using UniSystem.Models.Persons;

namespace UniSystem.Services
{
    public class UniversitySystem
    {
        private List<ICourse> courses;
        private List<Teacher> teachers;
        private List<Student> students;

        public UniversitySystem()
        {
            courses = new List<ICourse>();
            teachers = new List<Teacher>();
            students = new List<Student>();
        }

        // Методы для работы с курсами
        public void AddCourse(ICourse course)
        {
            if (!courses.Contains(course))
            {
                courses.Add(course);
                Console.WriteLine($"Курс {course.Name} добавлен в систему");
            }
        }

        public void RemoveCourse(ICourse course)
        {
            if (courses.Contains(course))
            {
                // Удаляем курс у всех преподавателей
                foreach (var teacher in teachers)
                {
                    teacher.RemoveFromCourse(course);
                }
                
                // Удаляем курс у всех студентов
                foreach (var student in students)
                {
                    student.DropCourse(course);
                }
                
                courses.Remove(course);
                Console.WriteLine($"Курс {course.Name} удален из системы");
            }
        }

        // Методы для работы с преподавателями
        public void AddTeacher(Teacher teacher)
        {
            if (!teachers.Contains(teacher))
            {
                teachers.Add(teacher);
                Console.WriteLine($"Преподаватель {teacher.Name} добавлен в систему");
            }
        }

        public void RemoveTeacher(Teacher teacher)
        {
            if (teachers.Contains(teacher))
            {
                // Удаляем преподавателя со всех курсов
                foreach (var course in teacher.GetTeachingCourses().ToList())
                {
                    teacher.RemoveFromCourse(course);
                }
                
                teachers.Remove(teacher);
                Console.WriteLine($"Преподаватель {teacher.Name} удален из системы");
            }
        }

        // Методы для работы со студентами
        public void AddStudent(Student student)
        {
            if (!students.Contains(student))
            {
                students.Add(student);
                Console.WriteLine($"Студент {student.Name} добавлен в систему");
            }
        }

        public void RemoveStudent(Student student)
        {
            if (students.Contains(student))
            {
                // Удаляем студента со всех курсов
                foreach (var course in student.EnrolledCourses.ToList())
                {
                    student.DropCourse(course);
                }
                
                students.Remove(student);
                Console.WriteLine($"Студент {student.Name} удален из системы");
            }
        }

        // Поиск и получение информации
        public List<ICourse> GetCoursesByTeacher(Teacher teacher)
        {
            return teacher.GetTeachingCourses();
        }

        public List<Student> GetStudentsInCourse(ICourse course)
        {
            return course.Students;
        }

        public List<ICourse> GetAllCourses()
        {
            return new List<ICourse>(courses);
        }

        public List<Teacher> GetAllTeachers()
        {
            return new List<Teacher>(teachers);
        }

        public List<Student> GetAllStudents()
        {
            return new List<Student>(students);
        }

        public ICourse? FindCourseById(string courseId)
        {
            return courses.FirstOrDefault(c => c.CourseId == courseId);
        }

        public Teacher? FindTeacherById(string teacherId)
        {
            return teachers.FirstOrDefault(t => t.Id == teacherId);
        }

        public Student? FindStudentById(string studentId)
        {
            return students.FirstOrDefault(s => s.Id == studentId);
        }
    }
}