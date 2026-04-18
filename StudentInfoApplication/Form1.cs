using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentNamespace;

namespace StudentInfoApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {

            // saying  inputs are not empty
            if (string.IsNullOrWhiteSpace(txtStudsId.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            // Create the object using the parameterized constructor
            StudentInfo newStudent = new StudentInfo(
                Convert.ToInt64(txtStudsId.Text),
                txtFirstName.Text,
                txtLastName.Text
            );

            // Add ListBoxes
            lstStudentId.Items.Add(newStudent.StudentId);
            lstFirstName.Items.Add(newStudent.FirstName);
            lstLastName.Items.Add(newStudent.LastName);

            // Reset input fields
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtStudsId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtStudsId.Focus();

        }
    }


}