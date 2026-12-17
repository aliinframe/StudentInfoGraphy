namespace StudentInfoGraphy
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lastNameLabel = new Label();
            ageLabel = new Label();
            avgLabel = new Label();
            lastNameTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            ageTextBox = new TextBox();
            avgTextBox = new TextBox();
            studentsDataGridView = new DataGridView();
            totalStudents = new DataGridViewTextBoxColumn();
            pointsAvg = new DataGridViewTextBoxColumn();
            addInfoButton = new Button();
            deleteButton = new Button();
            clearButton = new Button();
            firstNameLabel = new Label();
            editButton = new Button();
            exitButton = new Button();
            welcomeLabel = new Label();
            searchButton = new Button();
            viewFullListButton = new Button();
            avg18AboveButton = new Button();
            under12avgButton = new Button();
            sortAvg = new Button();
            ((System.ComponentModel.ISupportInitialize)studentsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(242, 84);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(66, 15);
            lastNameLabel.TabIndex = 1;
            lastNameLabel.Text = "Last Name:";
            // 
            // ageLabel
            // 
            ageLabel.AutoSize = true;
            ageLabel.Location = new Point(449, 84);
            ageLabel.Name = "ageLabel";
            ageLabel.Size = new Size(31, 15);
            ageLabel.TabIndex = 2;
            ageLabel.Text = "Age:";
            // 
            // avgLabel
            // 
            avgLabel.AutoSize = true;
            avgLabel.Location = new Point(628, 84);
            avgLabel.Name = "avgLabel";
            avgLabel.Size = new Size(32, 15);
            avgLabel.TabIndex = 3;
            avgLabel.Text = "AVG:";
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(314, 81);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(100, 23);
            lastNameTextBox.TabIndex = 4;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(109, 81);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(100, 23);
            firstNameTextBox.TabIndex = 5;
            // 
            // ageTextBox
            // 
            ageTextBox.Location = new Point(486, 81);
            ageTextBox.Name = "ageTextBox";
            ageTextBox.Size = new Size(100, 23);
            ageTextBox.TabIndex = 6;
            // 
            // avgTextBox
            // 
            avgTextBox.Location = new Point(666, 81);
            avgTextBox.Name = "avgTextBox";
            avgTextBox.Size = new Size(100, 23);
            avgTextBox.TabIndex = 7;
            // 
            // studentsDataGridView
            // 
            studentsDataGridView.AllowUserToOrderColumns = true;
            studentsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentsDataGridView.Columns.AddRange(new DataGridViewColumn[] { totalStudents, pointsAvg });
            studentsDataGridView.Location = new Point(36, 196);
            studentsDataGridView.Name = "studentsDataGridView";
            studentsDataGridView.Size = new Size(730, 252);
            studentsDataGridView.TabIndex = 8;
            // 
            // totalStudents
            // 
            totalStudents.Frozen = true;
            totalStudents.HeaderText = "Total Students";
            totalStudents.Name = "totalStudents";
            // 
            // pointsAvg
            // 
            pointsAvg.HeaderText = "Average of Avg's";
            pointsAvg.Name = "pointsAvg";
            pointsAvg.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // addInfoButton
            // 
            addInfoButton.Location = new Point(109, 110);
            addInfoButton.Name = "addInfoButton";
            addInfoButton.Size = new Size(49, 23);
            addInfoButton.TabIndex = 9;
            addInfoButton.Text = "Add";
            addInfoButton.UseVisualStyleBackColor = true;
            addInfoButton.Click += addInfoButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(479, 110);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(48, 23);
            deleteButton.TabIndex = 10;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(533, 110);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(48, 23);
            clearButton.TabIndex = 12;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(36, 84);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(67, 15);
            firstNameLabel.TabIndex = 13;
            firstNameLabel.Text = "First Name:";
            // 
            // editButton
            // 
            editButton.Location = new Point(219, 110);
            editButton.Name = "editButton";
            editButton.Size = new Size(48, 23);
            editButton.TabIndex = 14;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(36, 167);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(730, 23);
            exitButton.TabIndex = 15;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("B Nazanin", 24F, FontStyle.Bold, GraphicsUnit.Point, 178);
            welcomeLabel.Location = new Point(336, 9);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(144, 51);
            welcomeLabel.TabIndex = 16;
            welcomeLabel.Text = "بسمه تعالی";
            // 
            // searchButton
            // 
            searchButton.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchButton.Location = new Point(164, 110);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(49, 23);
            searchButton.TabIndex = 17;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // viewFullListButton
            // 
            viewFullListButton.Font = new Font("Segoe UI", 8F);
            viewFullListButton.Location = new Point(296, 138);
            viewFullListButton.Name = "viewFullListButton";
            viewFullListButton.Size = new Size(207, 23);
            viewFullListButton.TabIndex = 18;
            viewFullListButton.Text = "View Full List";
            viewFullListButton.UseVisualStyleBackColor = true;
            viewFullListButton.Click += backToMainGridViewButton_Click;
            // 
            // avg18AboveButton
            // 
            avg18AboveButton.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            avg18AboveButton.Location = new Point(273, 110);
            avg18AboveButton.Name = "avg18AboveButton";
            avg18AboveButton.Size = new Size(70, 23);
            avg18AboveButton.TabIndex = 19;
            avg18AboveButton.Text = "Over18Avg";
            avg18AboveButton.UseVisualStyleBackColor = true;
            avg18AboveButton.Click += avg18AboveButton_Click;
            // 
            // under12avgButton
            // 
            under12avgButton.Location = new Point(349, 110);
            under12avgButton.Name = "under12avgButton";
            under12avgButton.Size = new Size(70, 23);
            under12avgButton.TabIndex = 20;
            under12avgButton.Text = "Less12Avg";
            under12avgButton.UseVisualStyleBackColor = true;
            under12avgButton.Click += under12avgButton_Click;
            // 
            // sortAvg
            // 
            sortAvg.Location = new Point(425, 110);
            sortAvg.Name = "sortAvg";
            sortAvg.Size = new Size(48, 23);
            sortAvg.TabIndex = 21;
            sortAvg.Text = "Sort";
            sortAvg.UseVisualStyleBackColor = true;
            sortAvg.Click += sortAvg_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(sortAvg);
            Controls.Add(under12avgButton);
            Controls.Add(avg18AboveButton);
            Controls.Add(viewFullListButton);
            Controls.Add(searchButton);
            Controls.Add(firstNameTextBox);
            Controls.Add(welcomeLabel);
            Controls.Add(exitButton);
            Controls.Add(editButton);
            Controls.Add(firstNameLabel);
            Controls.Add(clearButton);
            Controls.Add(deleteButton);
            Controls.Add(addInfoButton);
            Controls.Add(avgTextBox);
            Controls.Add(ageTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(avgLabel);
            Controls.Add(ageLabel);
            Controls.Add(lastNameLabel);
            Controls.Add(studentsDataGridView);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)studentsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label welcomeLabel;
        private Label lastNameLabel;
        private Label ageLabel;
        private Label avgLabel;
        private TextBox lastNameTextBox;
        private TextBox firstNameTextBox;
        private TextBox ageTextBox;
        private TextBox avgTextBox;
        private DataGridView studentsDataGridView;
        private Button addInfoButton;
        private Button deleteButton;
        private Button clearButton;
        private Label firstNameLabel;
        private Button editButton;
        private Button exitButton;
        private DataGridViewTextBoxColumn totalStudents;
        private DataGridViewTextBoxColumn pointsAvg;
        private Button searchButton;
        private Button viewFullListButton;
        private Button avg18AboveButton;
        private Button under12avgButton;
        private Button sortAvg;
    }
}
