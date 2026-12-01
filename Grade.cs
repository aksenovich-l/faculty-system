using System;

namespace TrpoLab
{
    public class Grade
    {
        private const int MinMark = 0;
        private const int MaxMark = 10;

        private int mark;
        private string review;
        private DateTime date;

        public Grade(int mark, string review)
        {
            if (mark < MinMark || mark > MaxMark)
            {
                throw new ArgumentOutOfRangeException(nameof(mark),
                    $"Оценка должна быть от {MinMark} до {MaxMark}.");
            }
            if (string.IsNullOrWhiteSpace(review))
            {
                throw new ArgumentException(
                    "Отзыв не может быть пустым.", nameof(review));
            }
            this.mark = mark;
            this.review = review.Trim();
            this.date = DateTime.Now;
        }

        public int Mark { get { return mark; } }
        public string Review { get { return review; } }
        public DateTime Date { get { return date; } }

        public override string ToString()
        {
            return "оценка " + mark + ", отзыв: " + review
                + " (" + date.ToShortDateString() + ")";
        }
    }
}
