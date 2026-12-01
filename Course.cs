using System;
using System.Collections.Generic;

namespace TrpoLab
{
    public class Course
    {
        private string title;
        private int hours;
        private Tutor tutor;
        private List<Enrollment> enrollments;

        public Course(string title, int hours, Tutor tutor)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "Название курса не может быть пустым.", nameof(title));
            }
            if (hours <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hours),
                    "Число часов должно быть положительным.");
            }
            if (tutor == null)
            {
                throw new ArgumentNullException(nameof(tutor));
            }
            this.title = title;
            this.hours = hours;
            this.tutor = tutor;
            enrollments = new List<Enrollment>();
            tutor.Courses.Add(this);
        }

        public string Title { get { return title; } }
        public int Hours { get { return hours; } }
        public Tutor Tutor { get { return tutor; } }
        public List<Enrollment> Enrollments { get { return enrollments; } }

        public void ShowStudents()
        {
            if (enrollments.Count > 0)
            {
                int index = 1;
                Console.WriteLine("Курс «" + title + "», преподаватель "
                    + tutor.GetFIO() + ":");
                foreach (Enrollment item in enrollments)
                {
                    Console.WriteLine(index + " | " + item.Student.GetFIO());
                    index++;
                }
            }
            else
            {
                Console.WriteLine("На курс никто не записан!");
            }
        }
    }
}
