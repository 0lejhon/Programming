namespace Programming.Model
{
    public class Discipline
    {
        private string _name;
        private int _credits;
        private int _semester;
        private double _grade;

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
                if (value <= 0 || value > 10)
                    throw new ArgumentException("Кредиты от 1 до 10");
                _credits = value;
            }
        }

        public int Semester
        {
            get { return _semester;}
            set
            {
                if (value < 1 || value > 10)
                    throw new ArgumentException("Семестр от 1 до 10");
                _semester = value;
            }
        }

        public double Grade
        {
            get { return _grade; }
            set
            {
                if (value < 2 || value > 5)
                    throw new ArgumentException("Оценка от 2 до 5");
                _grade = value;
            }
        }

        public Discipline() { }

        public Discipline(string name, int credits, int semester, double grade)
        {
            Name = name;
            Credits = credits;
            Semester = semester;
            Grade = grade;
        }
    }
}