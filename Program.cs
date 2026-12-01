using System;
using System.Collections.Generic;

namespace TrpoLab
{
    class Program
    {
        // Списки объектов системы «Факультатив»
        static List<Tutor> tutors = new List<Tutor>();
        static List<Course> courses = new List<Course>();
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            // Кодировка нужна для корректного ввода и вывода кириллицы
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int selectItem = -1;
            // Главный цикл меню работает, пока пользователь не выберет «Выход»
            while (selectItem != 0)
            {
                ShowMenu();
                selectItem = ReadInt("> ", 0, 8);
                Console.WriteLine();

                switch (selectItem)
                {
                    case 1:
                        AddTutor();
                        break;
                    case 2:
                        AddCourse();
                        break;
                    case 3:
                        AddStudent();
                        break;
                    case 4:
                        EnrollStudent();
                        break;
                    case 5:
                        SetGrade();
                        break;
                    case 6:
                        ShowCourses();
                        break;
                    case 7:
                        ShowStatement();
                        break;
                    case 8:
                        ShowStudentCourses();
                        break;
                    case 0:
                        Console.WriteLine("Работа программы завершена.");
                        break;
                }

                // Пауза, чтобы пользователь успел прочитать результат
                if (selectItem != 0)
                {
                    Console.WriteLine("Нажмите \"Ввод\" для продолжения");
                    Console.ReadLine();
                }
            }
        }

        // Вывод текстового меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Система «Факультатив» ===");
            Console.WriteLine("1 – Добавить преподавателя");
            Console.WriteLine("2 – Добавить курс");
            Console.WriteLine("3 – Добавить студента");
            Console.WriteLine("4 – Записать студента на курс");
            Console.WriteLine("5 – Выставить оценку и отзыв");
            Console.WriteLine("6 – Показать список курсов");
            Console.WriteLine("7 – Показать ведомость курса");
            Console.WriteLine("8 – Показать курсы студента");
            Console.WriteLine("0 – Выход");
        }

        // Ввод непустой строки с повторным запросом при ошибке
        static string ReadString(string prompt, bool allowEmpty = false)
        {
            string value;
            bool correctInput;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine();
                if (value == null)
                {
                    value = "";
                }
                value = value.Trim();
                correctInput = allowEmpty || value.Length > 0;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correctInput);
            return value;
        }

        // Ввод целого числа в заданном диапазоне (проверка через TryParse)
        static int ReadInt(string prompt, int min, int max)
        {
            string tmpStr;
            int result;
            bool correctInput;
            do
            {
                Console.Write(prompt);
                tmpStr = Console.ReadLine();
                correctInput = int.TryParse(tmpStr, out result)
                    && result >= min && result <= max;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода! Введите целое число от "
                        + min + " до " + max);
                }
            }
            while (!correctInput);
            return result;
        }

        // Выбор преподавателя из списка (null, если список пуст)
        static Tutor ChooseTutor()
        {
            if (tutors.Count == 0)
            {
                Console.WriteLine("Нет ни одного преподавателя! Сначала добавьте преподавателя.");
                return null;
            }
            for (int i = 0; i < tutors.Count; i++)
            {
                Console.WriteLine((i + 1) + " – " + tutors[i].GetFIO()
                    + " (" + tutors[i].Position + ")");
            }
            int number = ReadInt("Выберите преподавателя: ", 1, tutors.Count);
            return tutors[number - 1];
        }

        // Выбор курса из списка (null, если список пуст)
        static Course ChooseCourse()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Нет ни одного курса! Сначала добавьте курс.");
                return null;
            }
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine((i + 1) + " – " + courses[i].Title
                    + " (" + courses[i].Hours + " ч.)");
            }
            int number = ReadInt("Выберите курс: ", 1, courses.Count);
            return courses[number - 1];
        }

        // Выбор студента из списка (null, если список пуст)
        static Student ChooseStudent()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Нет ни одного студента! Сначала добавьте студента.");
                return null;
            }
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine((i + 1) + " – " + students[i].GetFIO()
                    + " (группа " + students[i].GroupNumber + ")");
            }
            int number = ReadInt("Выберите студента: ", 1, students.Count);
            return students[number - 1];
        }

        // Пункт 1: создание преподавателя по данным, введённым пользователем
        static void AddTutor()
        {
            string lastName = ReadString("Фамилия: ");
            string firstName = ReadString("Имя: ");
            string middleName = ReadString("Отчество (можно пропустить): ", true);
            string position = ReadString("Должность: ");
            tutors.Add(new Tutor(lastName, firstName, middleName, position));
            Console.WriteLine("Преподаватель добавлен.");
        }

        // Пункт 2: создание курса; объект Tutor передаётся в конструктор Course
        static void AddCourse()
        {
            Tutor tutor = ChooseTutor();
            if (tutor == null)
            {
                return;
            }
            string title = ReadString("Название курса: ");
            int hours = ReadInt("Число часов (1–500): ", 1, 500);
            courses.Add(new Course(title, hours, tutor));
            Console.WriteLine("Курс добавлен.");
        }

        // Пункт 3: создание студента
        static void AddStudent()
        {
            string lastName = ReadString("Фамилия: ");
            string firstName = ReadString("Имя: ");
            string middleName = ReadString("Отчество (можно пропустить): ", true);
            int group = ReadInt("Номер группы: ", 1, 99999999);
            int gradebook = ReadInt("Номер зачётной книжки: ", 1, 9999999);
            students.Add(new Student(lastName, firstName, middleName, group, gradebook));
            Console.WriteLine("Студент добавлен.");
        }

        // Пункт 4: запись студента на курс (взаимодействие Student и Course)
        static void EnrollStudent()
        {
            Student student = ChooseStudent();
            if (student == null)
            {
                return;
            }
            Course course = ChooseCourse();
            if (course == null)
            {
                return;
            }
            try
            {
                student.EnrollToCourse(course);
                Console.WriteLine("Студент записан на курс.");
            }
            catch (InvalidOperationException ex)
            {
                // Например, студент уже записан на этот курс
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        // Пункт 5: преподаватель курса выставляет оценку и отзыв
        static void SetGrade()
        {
            Course course = ChooseCourse();
            if (course == null)
            {
                return;
            }
            if (course.Enrollments.Count == 0)
            {
                Console.WriteLine("На этот курс никто не записан!");
                return;
            }
            for (int i = 0; i < course.Enrollments.Count; i++)
            {
                Enrollment item = course.Enrollments[i];
                Console.WriteLine((i + 1) + " – " + item.Student.GetFIO()
                    + (item.Grade == null ? "" : " (оценка уже выставлена)"));
            }
            int number = ReadInt("Выберите студента: ", 1, course.Enrollments.Count);
            Enrollment enrollment = course.Enrollments[number - 1];
            int mark = ReadInt("Оценка (0–10): ", 0, 10);
            string review = ReadString("Отзыв: ");
            try
            {
                // Оценку выставляет преподаватель, закреплённый за курсом
                course.Tutor.SetGrade(enrollment, mark, review);
                Console.WriteLine("Оценка выставлена.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        // Пункт 6: вывод списка всех курсов
        static void ShowCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Список курсов пуст!");
                return;
            }
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + courses[i].Title + ", "
                    + courses[i].Hours + " ч., преподаватель: "
                    + courses[i].Tutor.GetFIO() + ", студентов: "
                    + courses[i].Enrollments.Count);
            }
        }

        // Пункт 7: ведомость курса – студенты с оценками и отзывами
        static void ShowStatement()
        {
            Course course = ChooseCourse();
            if (course == null)
            {
                return;
            }
            if (course.Enrollments.Count == 0)
            {
                Console.WriteLine("На курс никто не записан!");
                return;
            }
            Console.WriteLine("Ведомость курса «" + course.Title + "»:");
            int index = 1;
            foreach (Enrollment item in course.Enrollments)
            {
                Console.WriteLine(index + " | " + item.Student.GetFIO() + " | "
                    + (item.Grade == null
                        ? "обучение не завершено" : item.Grade.ToString()));
                index++;
            }
        }

        // Пункт 8: вывод курсов выбранного студента (метод класса Student)
        static void ShowStudentCourses()
        {
            Student student = ChooseStudent();
            if (student != null)
            {
                student.ShowCourses();
            }
        }
    }
}
