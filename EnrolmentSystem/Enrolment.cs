using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public class Enrolment
    {

        // Property Assessor Method for Enrolled Subject
        public Subject EnrolledSubject {  get; set; }

        // Property Assessor Method for Enrolled date
        public DateTime DateEnrolled { get; set; }

        // Property Assessor Method for Grade
        public string Grade {  get; set; }

        // Property Assessor Method for Method
        public string Semester { get; set; }

        //Constants for defaults
        public const string DEF_GRADE = "No grade provided";
        public const string DEF_SEMESTER = "No semester provided";

        //Constructors
        //  Constructor (no args) - called when new object is created not knowing the values for Student, Subject, date registered, Grade and semester
        public Enrolment() : this(new Subject(), DateTime.Now, DEF_GRADE, DEF_SEMESTER)
        {
            //call all-arg - default values will be used for Student, Subject, date registered, Grade and semester
        }

        //  Constructor (all args) - called when new object created knowing the values for Student, Subject, date registered, Grade and semester
        public Enrolment(Subject subject, DateTime dateEnrolled, string grade, string semester)
        {
            
            EnrolledSubject = subject;   // assign 'subject details' (via Assessor method)
            DateEnrolled = dateEnrolled; // assign 'dateEnrolled' (via Assessor method)
            Grade = grade; // assign 'grade' (via Assessor method)
            Semester = semester; 
        }

        //ToString
        public override string ToString()       // *** Note - OVERRIDE ***
        {
            return "Subject Details: " + EnrolledSubject + " Date Enrolled: " + DateEnrolled + " Grade: " + Grade + " Semester: " + Semester;
        }
    }
}
