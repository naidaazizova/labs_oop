using System;
using UniSystem.Interfaces;
using UniSystem.Models.Persons;
using UniSystem.Models.Courses;
using UniSystem.Services;

namespace UniSystem
{
    class Program
    {
        static UniversitySystem system = new UniversitySystem();

        static void Main(string[] args)
        {
            AddTestData();
            ShowMainMenu();
        }

        static void AddTestData()
        {
            // Создаем преподавателей
            var teacher1 = new Teacher("T001", "Иванов Иван Иванович", "ivanov@university.ru", "Компьютерные науки");
            var teacher2 = new Teacher("T002", "Петрова Анна Сергеевна", "petrova@university.ru", "Математика");

            // Создаем студентов
            var student1 = new Student("S001", "Сидоров Алексей", "sidorov@student.ru", "Информатика", 2);
            var student2 = new Student("S002", "Козлова Мария", "kozlov@student.ru", "Математика", 1);
            var student3 = new Student("S003", "Николаев Дмитрий", "nikolaev@student.ru", "Информатика", 3);

            // Создаем курсы
            var onlineCourse = new OnlineCourse("CS101", "Программирование на C#", 
                "Основы программирования на языке C#", "Microsoft Teams", 
                "https://teams.microsoft.com/course", TimeSpan.FromHours(2));

            var offlineCourse = new OfflineCourse("MATH201", "Высшая математика", 
                "Продвинутый курс математики", "Аудитория 301", 
                "Пн, Ср, Пт 10:00-11:30", 30);

            // Добавляем в систему
            system.AddTeacher(teacher1);
            system.AddTeacher(teacher2);
            system.AddStudent(student1);
            system.AddStudent(student2);
            system.AddStudent(student3);
            system.AddCourse(onlineCourse);
            system.AddCourse(offlineCourse);

            // Назначаем преподавателей
            teacher1.AssignToCourse(onlineCourse);
            teacher2.AssignToCourse(offlineCourse);

            // Записываем студентов
            student1.EnrollInCourse(onlineCourse);
            student2.EnrollInCourse(onlineCourse);
            student3.EnrollInCourse(onlineCourse);
            student1.EnrollInCourse(offlineCourse);
            student2.EnrollInCourse(offlineCourse);
        }

        static void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ КУРСАМИ И ПРЕПОДАВАТЕЛЯМИ ===");
                Console.WriteLine("1. Просмотр всех курсов");
                Console.WriteLine("2. Просмотр всех преподавателей");
                Console.WriteLine("3. Просмотр всех студентов");
                Console.WriteLine("4. Добавить новый курс");
                Console.WriteLine("5. Добавить нового преподавателя");
                Console.WriteLine("6. Добавить нового студента");
                Console.WriteLine("7. Назначить преподавателя на курс");
                Console.WriteLine("8. Записать студента на курс");
                Console.WriteLine("9. Удалить студента с курса");
                Console.WriteLine("10. Информация о курсе");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllCourses(); break;
                    case "2": ShowAllTeachers(); break;
                    case "3": ShowAllStudents(); break;
                    case "4": AddNewCourse(); break;
                    case "5": AddNewTeacher(); break;
                    case "6": AddNewStudent(); break;
                    case "7": AssignTeacherToCourse(); break;
                    case "8": EnrollStudentToCourse(); break;
                    case "9": RemoveStudentFromCourse(); break;
                    case "10": ShowCourseDetails(); break;
                    case "0": return;
                    default: ShowMessage("Неверный выбор!"); break;
                }
            }
        }

        static void ShowAllCourses()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ КУРСЫ ===\n");

            var courses = system.GetAllCourses();
            if (courses.Count == 0)
            {
                Console.WriteLine("Курсы не найдены.");
            }
            else
            {
                foreach (var course in courses)
                {
                    Console.WriteLine($"ID: {course.CourseId}");
                    Console.WriteLine($"Название: {course.Name}");
                    Console.WriteLine($"Тип: {(course is OnlineCourse ? "Онлайн" : "Офлайн")}");
                    Console.WriteLine($"Преподаватель: {course.Instructor?.Name ?? "Не назначен"}");
                    Console.WriteLine($"Студентов: {course.Students.Count}");
                    Console.WriteLine("---");
                }
            }
            WaitForInput();
        }

        static void ShowAllTeachers()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ ПРЕПОДАВАТЕЛИ ===\n");

            var teachers = system.GetAllTeachers();
            if (teachers.Count == 0)
            {
                Console.WriteLine("Преподаватели не найдены.");
            }
            else
            {
                foreach (var teacher in teachers)
                {
                    Console.WriteLine(teacher.GetInfo());
                    Console.WriteLine("---");
                }
            }
            WaitForInput();
        }

        static void ShowAllStudents()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ СТУДЕНТЫ ===\n");

            var students = system.GetAllStudents();
            if (students.Count == 0)
            {
                Console.WriteLine("Студенты не найдены.");
            }
            else
            {
                foreach (var student in students)
                {
                    Console.WriteLine(student.GetInfo());
                    Console.WriteLine("---");
                }
            }
            WaitForInput();
        }

        static void AddNewCourse()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОГО КУРСА ===\n");

            try
            {
                Console.Write("ID курса: ");
                string id = Console.ReadLine();

                Console.Write("Название курса: ");
                string name = Console.ReadLine();

                Console.Write("Описание: ");
                string description = Console.ReadLine();

                Console.WriteLine("Тип курса:");
                Console.WriteLine("1. Онлайн курс");
                Console.WriteLine("2. Офлайн курс");
                Console.Write("Выберите тип: ");
                string typeChoice = Console.ReadLine();

                ICourse course;

                if (typeChoice == "1")
                {
                    Console.Write("Платформа (Zoom, Teams и т.д.): ");
                    string platform = Console.ReadLine();

                    Console.Write("Ссылка на встречу: ");
                    string link = Console.ReadLine();

                    Console.Write("Длительность (в часах): ");
                    if (double.TryParse(Console.ReadLine(), out double hours))
                    {
                        course = new OnlineCourse(id, name, description, platform, link, TimeSpan.FromHours(hours));
                    }
                    else
                    {
                        ShowMessage("Ошибка ввода длительности!");
                        return;
                    }
                }
                else if (typeChoice == "2")
                {
                    Console.Write("Аудитория: ");
                    string classroom = Console.ReadLine();

                    Console.Write("Расписание: ");
                    string schedule = Console.ReadLine();

                    Console.Write("Вместимость: ");
                    if (int.TryParse(Console.ReadLine(), out int capacity))
                    {
                        course = new OfflineCourse(id, name, description, classroom, schedule, capacity);
                    }
                    else
                    {
                        ShowMessage("Ошибка ввода вместимости!");
                        return;
                    }
                }
                else
                {
                    ShowMessage("Неверный выбор типа курса!");
                    return;
                }

                system.AddCourse(course);
                ShowMessage($"Курс '{name}' успешно добавлен!");
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}");
            }
        }

        static void AddNewTeacher()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОГО ПРЕПОДАВАТЕЛЯ ===\n");

            try
            {
                Console.Write("ID преподавателя: ");
                string id = Console.ReadLine();

                Console.Write("ФИО: ");
                string name = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Кафедра: ");
                string department = Console.ReadLine();

                var teacher = new Teacher(id, name, email, department);
                system.AddTeacher(teacher);

                ShowMessage($"Преподаватель '{name}' успешно добавлен!");
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}");
            }
        }

        static void AddNewStudent()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОГО СТУДЕНТА ===\n");

            try
            {
                Console.Write("ID студента: ");
                string id = Console.ReadLine();

                Console.Write("ФИО: ");
                string name = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Специальность: ");
                string major = Console.ReadLine();

                Console.Write("Год обучения: ");
                if (int.TryParse(Console.ReadLine(), out int year))
                {
                    var student = new Student(id, name, email, major, year);
                    system.AddStudent(student);

                    ShowMessage($"Студент '{name}' успешно добавлен!");
                }
                else
                {
                    ShowMessage("Ошибка ввода года обучения!");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}");
            }
        }

        static void AssignTeacherToCourse()
        {
            Console.Clear();
            Console.WriteLine("=== НАЗНАЧЕНИЕ ПРЕПОДАВАТЕЛЯ НА КУРС ===\n");

            try
            {
                // Показываем преподавателей
                var teachers = system.GetAllTeachers();
                if (teachers.Count == 0)
                {
                    ShowMessage("Нет доступных преподавателей!");
                    return;
                }

                Console.WriteLine("Доступные преподаватели:");
                foreach (var teacher in teachers)
                {
                    Console.WriteLine($"ID: {teacher.Id} - {teacher.Name}");
                }

                Console.Write("\nВведите ID преподавателя: ");
                string teacherId = Console.ReadLine();
                var teacherObj = system.FindTeacherById(teacherId);

                if (teacherObj == null)
                {
                    ShowMessage("Преподаватель не найден!");
                    return;
                }

                // Показываем курсы
                var courses = system.GetAllCourses();
                if (courses.Count == 0)
                {
                    ShowMessage("Нет доступных курсов!");
                    return;
                }

                Console.WriteLine("\nДоступные курсы:");
                foreach (var course in courses)
                {
                    Console.WriteLine($"ID: {course.CourseId} - {course.Name}");
                }

                Console.Write("\nВведите ID курса: ");
                string courseId = Console.ReadLine();
                var courseObj = system.FindCourseById(courseId);

                if (courseObj == null)
                {
                    ShowMessage("Курс не найден!");
                    return;
                }

                teacherObj.AssignToCourse(courseObj);
                ShowMessage($"Преподаватель '{teacherObj.Name}' назначен на курс '{courseObj.Name}'!");
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}");
            }
        }

        static void EnrollStudentToCourse()
        {
            Console.Clear();
            Console.WriteLine("=== ЗАПИСЬ СТУДЕНТА НА КУРС ===\n");

            try
            {
                // Показываем студентов
                var students = system.GetAllStudents();
                if (students.Count == 0)
                {
                    ShowMessage("Нет доступных студентов!");
                    return;
                }

                Console.WriteLine("Доступные студенты:");
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.Id} - {student.Name}");
                }

                Console.Write("\nВведите ID студента: ");
                string studentId = Console.ReadLine();
                var studentObj = system.FindStudentById(studentId);

                if (studentObj == null)
                {
                    ShowMessage("Студент не найден!");
                    return;
                }

                // Показываем курсы
                var courses = system.GetAllCourses();
                if (courses.Count == 0)
                {
                    ShowMessage("Нет доступных курсов!");
                    return;
                }

                Console.WriteLine("\nДоступные курсы:");
                foreach (var course in courses)
                {
                    Console.WriteLine($"ID: {course.CourseId} - {course.Name}");
                }

                Console.Write("\nВведите ID курса: ");
                string courseId = Console.ReadLine();
                var courseObj = system.FindCourseById(courseId);

                if (courseObj == null)
                {
                    ShowMessage("Курс не найден!");
                    return;
                }

                studentObj.EnrollInCourse(courseObj);
                ShowMessage($"Студент '{studentObj.Name}' записан на курс '{courseObj.Name}'!");
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}");
            }
        }

        static void RemoveStudentFromCourse()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ СТУДЕНТА С КУРСА ===\n");

            try
            {
                // Показываем студентов
                var students = system.GetAllStudents();
                if (students.Count == 0)
                {
                    ShowMessage("Нет доступных студентов!");
                    return;
                }

                Console.WriteLine("Доступные студенты:");
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.Id} - {student.Name}");
                }

                Console.Write("\nВведите ID студента: ");
                string studentId = Console.ReadLine();
                var studentObj = system.FindStudentById(studentId);

                if (studentObj == null)
                {
                    ShowMessage("Студент не найден!");
                    return;
                }

                // Показываем курсы студента
                if (studentObj.EnrolledCourses.Count == 0)
                {
                    ShowMessage("Студент не записан ни на один курс!");
                    return;
                }

                Console.WriteLine("\nКурсы студента:");
                foreach (var course in studentObj.EnrolledCourses)
                {
                    Console.WriteLine($"ID: {course.CourseId} - {course.Name}");
                }

                Console.Write("\nВведите ID курса: ");
                string courseId = Console.ReadLine();
                var courseObj = system.FindCourseById(courseId);

                if (courseObj == null)
                {
                    ShowMessage("Курс не найден!");
                    return;
                }

                studentObj.DropCourse(courseObj);
                ShowMessage($"Студент '{studentObj.Name}' удален с курса '{courseObj.Name}'!");
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}");
            }
        }

        static void ShowCourseDetails()
        {
            Console.Clear();
            Console.WriteLine("=== ИНФОРМАЦИЯ О КУРСЕ ===\n");

            var courses = system.GetAllCourses();
            if (courses.Count == 0)
            {
                ShowMessage("Нет доступных курсов!");
                return;
            }

            Console.WriteLine("Доступные курсы:");
            foreach (var crs in courses)
            {
                Console.WriteLine($"ID: {crs.CourseId} - {crs.Name}");
            }

            Console.Write("\nВведите ID курса: ");
            string courseId = Console.ReadLine();
            var course = system.FindCourseById(courseId);

            if (course == null)
            {
                ShowMessage("Курс не найден!");
                return;
            }

            Console.Clear();
            Console.WriteLine(course.GetCourseInfo());

            Console.WriteLine("\nСтуденты курса:");
            var students = system.GetStudentsInCourse(course);
            if (students.Count == 0)
            {
                Console.WriteLine("На курсе нет студентов.");
            }
            else
            {
                foreach (var student in students)
                {
                    Console.WriteLine($"- {student.Name} ({student.Major})");
                }
            }

            WaitForInput();
        }

        static void ShowMessage(string message)
        {
            Console.WriteLine($"\n{message}");
            WaitForInput();
        }

        static void WaitForInput()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}