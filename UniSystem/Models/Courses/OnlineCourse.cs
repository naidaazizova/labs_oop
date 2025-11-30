using UniSystem.Models.Persons;

namespace UniSystem.Models.Courses
{
    public class OnlineCourse : Course
    {
        public string Platform { get; private set; }
        public string MeetingLink { get; private set; }
        public TimeSpan Duration { get; private set; }

        public OnlineCourse(string courseId, string name, string description, 
                           string platform, string meetingLink, TimeSpan duration)
            : base(courseId, name, description)
        {
            Platform = platform;
            MeetingLink = meetingLink;
            Duration = duration;
        }

        public override string GetCourseInfo()
        {
            return $"Онлайн курс: {Name} ({CourseId})\n" +
                   $"Описание: {Description}\n" +
                   $"Платформа: {Platform}\n" +
                   $"Ссылка: {MeetingLink}\n" +
                   $"Длительность: {Duration}\n" +
                   $"Преподаватель: {Instructor?.Name ?? "Не назначен"}\n" +
                   $"Количество студентов: {Students.Count}";
        }
    }
}