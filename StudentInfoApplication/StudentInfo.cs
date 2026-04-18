using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentNamespace
{
    public class StudentInfo
    {

        // Encapsulated 
        public long StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Default Constructor
        public StudentInfo()
        {
            this.StudentId = 0;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
        }
        // Parameterized Constructor
        public StudentInfo(long studentId, string firstName, string lastName)
        {
            this.StudentId = studentId;
            this.FirstName = firstName;
            this.LastName = lastName;
        }
    }
}
