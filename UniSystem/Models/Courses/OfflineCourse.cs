using UniSystem.Models.Persons;

namespace UniSystem.Models.Courses
{
    public class OfflineCourse : Course
    {
        public string Classroom { get; private set; }
        public string Schedule { get; private set; }
        public int Capacity { get; private set; }

        public OfflineCourse(string courseId, string name, string description,
                            string classroom, string schedule, int capacity)
            : base(courseId, name, description)
        {
            Classroom = classroom;
            Schedule = schedule;
            Capacity = capacity;
        }

        public override void AddStudent(Student student)
        {
            if (Students.Count >= Capacity)
            {
                Console.WriteLine($"Невозможно добавить студента {student.Name}. Достигнута максимальная вместимость ({Capacity})");
                return;
            }
            
            base.AddStudent(student);
        }

        public override string GetCourseInfo()
        {
            return $"Офлайн курс: {Name} ({CourseId})\n" +
                   $"Описание: {Description}\n" +
                   $"Аудитория: {Classroom}\n" +
                   $"Расписание: {Schedule}\n" +
                   $"Вместимость: {Students.Count}/{Capacity}\n" +
                   $"Преподаватель: {Instructor?.Name ?? "Не назначен"}\n" +
                   $"Количество студентов: {Students.Count}";
        }
    }
}