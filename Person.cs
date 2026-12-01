namespace TrpoLab
{
    public class Person
    {
        protected string FirstName;
        protected string MiddleName;
        protected string LastName;

        public Person(string lastName, string firstName, string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        public string GetFIO()
        {
            return (LastName + " " + FirstName + " " + MiddleName).Trim();
        }
    }
}
