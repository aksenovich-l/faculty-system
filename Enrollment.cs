using System;

namespace TrpoLab
{
    public class Enrollment
    {
        private Student student;
        private Course course;
        private Grade grade;

        public Enrollment(Student student, Course course)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            this.student = student;
            this.course = course;
        }

        public Student Student { get { return student; } }
        public Course Course { get { return course; } }
        public Grade Grade
        {
            get { return grade; }
            internal set { grade = value; }
        }

        public override string ToString()
        {
            string result = course.Title + " (" + course.Tutor.GetFIO() + "): ";
            return result + (grade == null
                ? "обучение не завершено" : grade.ToString());
        }
    }
}
