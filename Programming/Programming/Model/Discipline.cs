namespace Programming.Model
{
    public class Discipline
    {
        private string _name;
        private int _credits;
        private int _semester;
        private int _grade;

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым");
                _name = value.Trim();
            }
        }

        public int Credits
        {
            get { return _credits; }
            set
            {
                Validator.AssertValueInRange(value, 1, 10, "Credits");
                _credits = value;
            }
        }

        public int Semester
        {
            get { return _semester;}
            set
            {
                Validator.AssertValueInRange(value, 1, 8, "Semester");
                _semester = value;
            }
        }

        public int Grade
        {
            get { return _grade; }
            set
            {
                Validator.AssertValueInRange(value, 2, 5, "Grade");
                _grade = value;
            }
        }

        public Discipline() { }

        public Discipline(string name, int credits, int semester, int grade)
        {
            Name = name;
            Credits = credits;
            Semester = semester;
            Grade = grade;
        }
    }
}