namespace StudentInfoGraphy
{
    public partial class Form1 : Form
    {
        public void ClearTextBoxes()
        {
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            ageTextBox.Clear();
            avgTextBox.Clear();
        }
        public void TotalAndAvg()
        {
            var count = studentsDataGridView.Rows.Count;
            totalStudents.HeaderText = $"Total Students: {count - 1}";
            pointsAvg.HeaderText = $"Average Points: {students.Average(s => s.Avg):0.00}";
        }

        static List<StudentInfo> students = new();
        BindingSource source = new();
        int num = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void addInfoButton_Click(object sender, EventArgs e)
        {
            StudentInfo student = new();


            student.Id = num;

            if (firstNameTextBox.Text != "")
                student.FirstName = firstNameTextBox.Text;
            else
            {
                student.FirstName = string.Empty;
                MessageBox.Show("Please fill in the first name field");
            }

            if (lastNameTextBox.Text != "")
                student.LastName = lastNameTextBox.Text;
            else
            {
                student.LastName = string.Empty;
                MessageBox.Show("Please fill in the last name field");
            }

            if (int.Parse(ageTextBox.Text) > 6 && int.Parse(ageTextBox.Text) <= 18)
                student.Age = int.Parse(ageTextBox.Text);
            else
                MessageBox.Show("Age must be between 6 and 18");

            if (float.Parse(avgTextBox.Text) > 0 && float.Parse(avgTextBox.Text) <= 20)
                student.Avg = float.Parse(avgTextBox.Text);
            else
                MessageBox.Show("Average must be between 1 and 20");


            if (student.Age > 6 && student.Age <= 18 && student.Avg > 0 && student.Avg <= 20 && student.FirstName != string.Empty && student.LastName != string.Empty)
            {
                source.Add(student);
                students.Add(student);
                num++;
                MessageBox.Show("Information Added Successfully");
                ClearTextBoxes();
            }

            studentsDataGridView.DataSource = source;
            TotalAndAvg();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            firstNameTextBox.Focus();
        }

        private void studentsDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < studentsDataGridView.RowCount - 1)
            {
                firstNameTextBox.Text = studentsDataGridView.CurrentRow.Cells[3].Value.ToString();
                lastNameTextBox.Text = studentsDataGridView.CurrentRow.Cells[4].Value.ToString();
                ageTextBox.Text = studentsDataGridView.CurrentRow.Cells[5].Value.ToString();
                avgTextBox.Text = studentsDataGridView.CurrentRow.Cells[6].Value.ToString();
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            studentsDataGridView.CurrentRow.Cells[3].Value = firstNameTextBox.Text;
            studentsDataGridView.CurrentRow.Cells[4].Value = lastNameTextBox.Text;
            studentsDataGridView.CurrentRow.Cells[5].Value = ageTextBox.Text;
            studentsDataGridView.CurrentRow.Cells[6].Value = avgTextBox.Text;
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            studentsDataGridView.Rows.RemoveAt(studentsDataGridView.CurrentRow.Index);
            ClearTextBoxes();
            TotalAndAvg();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            studentsDataGridView.DataSource = null;
            ClearTextBoxes();
            TotalAndAvg();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            var namesResult = students.Where(c => c.FirstName.Contains(firstNameTextBox.Text) && c.LastName.Contains(lastNameTextBox.Text));

            List<StudentInfo> names = new();
            foreach (var name in namesResult)
                names.Add(name);

            studentsDataGridView?.DataSource = names;
        }

        private void backToMainGridViewButton_Click(object sender, EventArgs e)
        {
            studentsDataGridView.DataSource = source;
        }

        private void avg18AboveButton_Click(object sender, EventArgs e)
        {
            var avgResult = students.Where(c => c.Avg >= 18);

            List<StudentInfo> avgs = new();
            foreach (var avg in avgResult)
                avgs.Add(avg);

            studentsDataGridView.DataSource = avgs;
        }

        private void under12avgButton_Click(object sender, EventArgs e)
        {

        }

        private void sortAvg_Click(object sender, EventArgs e)
        {
            studentsDataGridView.Sort(studentsDataGridView.Columns[6], System.ComponentModel.ListSortDirection.Descending);

        }

    }
}
