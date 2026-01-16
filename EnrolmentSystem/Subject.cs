using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public class Subject
    {
        // Property Assessor Method for Subject Code
        public string SubjectCode { get; set; }

        // Property Assessor Method for Subject name
        public string SubjectName { get; set; }

        // Property Assessor Method for Subject cost
        public double SubjectCost { get; set; }

        // Constants for default values
        public const string DEF_CODE = "No Subject Code provided";
        public const string DEF_NAME = "No Subject Name provided";
        public const double DEF_COST = 0.0;

        //Constructors
        //  Constructor (no args) - called when new object is created not knowing the values for Subject Code, Subject name and Subject cost
        public Subject() : this(DEF_CODE, DEF_NAME, DEF_COST)
        {
            //call all-arg - default values will be used for Subject Code, Subject name and Subject cost
        }
        //  Constructor (all args) - called when new object created knowing the values for Subject Code, Subject name and Subject cost
        public Subject(string subjectCode, string subjectName, double cost)
        {
            SubjectCode = subjectCode;
            SubjectName = subjectName;
            SubjectCost = cost;
        }

        // ToString method to display object details
        public override string ToString() {
            return "Subject Code: " + SubjectCode + " Subject Name: " + SubjectName + " Subject Cost: " + SubjectCost.ToString("C");
        }


    }
}
