namespace Programming.Model
{
    /// <summary>
    /// Класс дисциплины учебного плана.
    /// </summary>
    public class Discipline
    {
        private string _name;
        private int _credits;
        private int _semester;
        private int _grade;

        /// <summary>
        /// Возвращает и задает название дисциплины. Не пустое.
        /// </summary>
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

        /// <summary>
        /// Возвращает и задает количество кредитов. От 1 до 10.
        /// </summary>
        public int Credits
        {
            get { return _credits; }
            set
            {
                Validator.AssertValueInRange(value, 1, 10, "Credits");
                _credits = value;
            }
        }

        /// <summary>
        /// Возвращает и задает семестр. От 1 до 8.
        /// </summary>
        public int Semester
        {
            get { return _semester;}
            set
            {
                Validator.AssertValueInRange(value, 1, 8, "Semester");
                _semester = value;
            }
        }

        /// <summary>
        /// Возвращает и задает оценку. От 2 до 5.
        /// </summary>
        public int Grade
        {
            get { return _grade; }
            set
            {
                Validator.AssertValueInRange(value, 2, 5, "Grade");
                _grade = value;
            }
        }

        /// <summary>
        /// Создает пустой экземпляр класса <see cref="Discipline"/>.
        /// </summary>
        public Discipline() { }

        /// <summary>
        /// Создает экземпляр класса <see cref="Discipline"/>.
        /// </summary>
        /// <param name="name">Название. Не пустое.</param>
        /// <param name="credits">Кредиты. От 1 до 10.</param>
        /// <param name="semester">Семестр. От 1 до 8.</param>
        /// <param name="grade">Оценка. От 2 до 5.</param>
        public Discipline(string name, int credits, int semester, int grade)
        {
            Name = name;
            Credits = credits;
            Semester = semester;
            Grade = grade;
        }
    }
}