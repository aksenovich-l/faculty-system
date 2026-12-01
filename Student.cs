using System;
using System.Collections.Generic;

namespace TrpoLab
{
    public class Student : Person
    {
        private int groupNumber;
        private int recordBookNumber;
        private List<Enrollment> enrollments;

        public Student(string lastName, string firstName, string middleName,
            int groupNumber, int recordBookNumber)
            : base(lastName, firstName, middleName)
        {
            if (groupNumber <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(groupNumber),
                    "Номер группы должен быть положительным.");
            }
            if (recordBookNumber <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(recordBookNumber),
                    "Номер зачётной книжки должен быть положительным.");
            }
            this.groupNumber = groupNumber;
            this.recordBookNumber = recordBookNumber;
            enrollments = new List<Enrollment>();
        }

        public int GroupNumber { get { return groupNumber; } }
        public int RecordBookNumber { get { return recordBookNumber; } }
        public List<Enrollment> Enrollments { get { return enrollments; } }

        public Enrollment EnrollToCourse(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            foreach (Enrollment item in enrollments)
            {
                if (item.Course == course)
                {
                    throw new InvalidOperationException(
                        "Студент уже записан на курс «" + course.Title + "».");
                }
            }
            Enrollment enrollment = new Enrollment(this, course);
            enrollments.Add(enrollment);
            course.Enrollments.Add(enrollment);
            return enrollment;
        }

        public void ShowCourses()
        {
            if (enrollments.Count > 0)
            {
                Console.WriteLine("Курсы студента " + GetFIO() + ":");
                foreach (Enrollment item in enrollments)
                {
                    Console.WriteLine("  " + item);
                }
            }
            else
            {
                Console.WriteLine("Студент не записан ни на один курс!");
            }
        }
    }
}
