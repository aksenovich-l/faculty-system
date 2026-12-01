using System;
using System.Collections.Generic;

namespace TrpoLab
{
    public class Tutor : Person
    {
        private string position;
        private List<Course> courses;

        public Tutor(string lastName, string firstName, string middleName,
            string position)
            : base(lastName, firstName, middleName)
        {
            if (string.IsNullOrWhiteSpace(position))
            {
                throw new ArgumentException(
                    "Должность не может быть пустой.", nameof(position));
            }
            this.position = position;
            courses = new List<Course>();
        }

        public string Position { get { return position; } }
        public List<Course> Courses { get { return courses; } }

        public void SetGrade(Enrollment enrollment, int mark, string review)
        {
            if (enrollment == null)
            {
                throw new ArgumentNullException(nameof(enrollment));
            }
            if (enrollment.Course.Tutor != this)
            {
                throw new InvalidOperationException(
                    "Преподаватель не ведёт этот курс.");
            }
            if (enrollment.Grade != null)
            {
                throw new InvalidOperationException(
                    "Оценка по этому курсу уже выставлена.");
            }
            enrollment.Grade = new Grade(mark, review);
        }
    }
}
