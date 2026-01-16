using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EnrolmentSystem
{
    //inheritance from person
    /// <summary>
    /// /// Represents a student, inheriting from Person.
    /// Stores student ID, program, and registration date.
    /// Implements custom equality and hash code logic.
    /// </summary>
    public class Student : Person, IComparable<Student>
    {
   
        // Property Assessor Method for student ID
        public string StudentID { get; set; }

        // Property Assessor Method for email
        public string StudentProgram { get; set; }

        // Property Assessor Method for phoneNumber
        public DateTime DateRegistered { get; set; }

        // Property Assessor Method for enrolment (aggregation)
        public Enrolment Enrolment { get; set; }

        //Constants for defaults
        const string DEF_STUDENT_ID = "No Student ID provided";
        const string DEF_STUDENT_PROGRAM = "No Student Program provided";


        //Constructors
        //  Constructor (no args) - called when new object is created not knowing the values for name, email, phone number, student ID, student program and date
        public Student() : this(DEF_NAME, DEF_EMAIL, DEF_PHONENUMBER, new Address(), DEF_STUDENT_ID, DEF_STUDENT_PROGRAM, DateTime.Now, new Enrolment())
        {
            //call all-arg - default values will be used for name, email and phone number
        }

        //  Constructor (all args) - called when new object created knowing the values for for name, email, phone number, student ID, student program and date
        public Student(string name, string email, string phoneNumber, Address address, string studentID, string program, DateTime dateRegistered, Enrolment enrolment)
           : base(name, email, phoneNumber, address)
        {
            StudentID = studentID;
            StudentProgram = program;
            DateRegistered = dateRegistered;
            Enrolment = enrolment; 


        }
        // ToString method to display object details
        /// <summary>
        /// Returns a string representation of the student.
        /// </summary>
        /// <returns>A string containing student details.</returns>
        public override string ToString()
        {
            return base.ToString() + " StudentID: " + StudentID + " Student Program: " + StudentProgram + " Student Registered Date: " + DateRegistered + " Enrolment: " + Enrolment;
        }

        /// <summary>
        /// Generates a hash code for the student.
        /// </summary>
        /// <returns>A hash code for the current student.</returns>
        // Overriding GetHashCode with simple hashing
        public override int GetHashCode()
        {
            return StudentID.GetHashCode();
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current student.
        /// </summary>
        /// <param name="obj">The object to compare with the current student.</param>
        /// <returns>True if the objects are equal; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            //Check if the objects is null
            if (obj == null) 
                return false;
            //Check if the references are the same
            if(ReferenceEquals(obj, this))
                return true;
            //Check if the types are the same
            if (obj.GetType() != this.GetType())
                return false;
            var other = (Student) obj;
            //Compare properties
            return StudentID == other.StudentID;
        }

        /// <summary>
        /// Determines whether two students are equal.
        /// </summary>
        /// <param name="student1">The first student to compare.</param>
        /// <param name="student2">The second student to compare.</param>
        /// <returns>True if the students are equal, otherwise false.</returns>
        public static bool operator == (Student student1, Student student2) 
        {
            return object.Equals(student1, student2);
        }

        /// <summary>
        /// Determines whether two students are not equal.
        /// </summary>
        /// <param name="student1">The first student to compare.</param>
        /// <param name="student2">The second student to compare.</param>
        /// <returns>True if the students are not equal; otherwise, false.</returns>
        public static bool operator !=(Student student1, Student student2)
        {
            return !object.Equals(student1, student2);
        }

        /// <summary>
        /// Implementing the IComparable<Student> interface,  Compares the current student with another student.
        /// </summary>
        /// <param name="other">The student to compare with.</param>
        /// <returns></returns>
        public int CompareTo(Student other)
        {
            // If the other object is null, the current object is considered greater.
            if (other == null) 
                return 1;
            //compare by StudentId
            return this.StudentID.CompareTo(other.StudentID);
        }

        public static bool operator >(Student student1, Student student2)
        {
            return student1.CompareTo(student2) > 0; // Use CompareTo to check if student1 is greater than student2 based on StudentID
        }

        public static bool operator <(Student student1, Student student2)
        {
            return student1.CompareTo(student2) < 0;// Use CompareTo to check if student1 is less than student2 based on StudentID
        }

        public static bool operator >=(Student student1, Student student2)// Use CompareTo to check if student1 is greater than or equal to student2 based on StudentID
        {
            return student1.CompareTo(student2) >= 0;
        }
        public static bool operator <=(Student student1, Student student2)// Use CompareTo to check if student1 is less than or equal to student2 based on StudentID
        {
            return student1.CompareTo(student2) <= 0;
        }
    }

}
