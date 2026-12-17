namespace StudentInfoGraphy
{
    internal class StudentInfo
    {
        #region [ Fields && Properties ]

        private int id;
        /// <summary>
        /// Student Id
        /// </summary>
        /// <param name="status"></param>
        public int Id
        {
            get => id;
            set => id = value;
        }

        private string firstName;
        /// <summary>
        /// Student First Name
        /// </summary>
        /// <param name="status"></param>
        public string FirstName
        {
            get => firstName;
            set => firstName = value;
        }

        private string lastName;
        /// <summary>
        /// Student Last Name
        /// </summary>
        /// <param name="status"></param>
        public string LastName
        {
            get => lastName;
            set => lastName = value;
        }

        private int age;
        /// <summary>
        /// Student Age
        /// </summary>
        /// <param name="status"></param>
        public int Age
        {
            get => age;
            set => age = value;
        }

        private float avg;
        /// <summary>
        /// Student Average Point
        /// </summary>
        /// <param name="status"></param>
        public float Avg
        {
            get => avg;
            set => avg = value;
        }

        #endregion [ Fields && Properties ]
    }
}
