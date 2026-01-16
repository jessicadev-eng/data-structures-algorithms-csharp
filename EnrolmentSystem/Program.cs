using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("       ENROLMENT SYSTEM TEST");
            Console.WriteLine("====================================\n");

            // ========================
            // Creating and testing Address
            // ========================
            Address address1 = new Address(); // No-arg constructor
            Console.WriteLine("Address (No-Arg Constructor): " + address1);

            // Update values using setters
            address1.StreetNum = 123;
            address1.StreetName = "Currie Street";
            address1.Suburb = "Central";
            address1.Postcode = "5000";
            address1.State = "SA";

            Console.WriteLine("Updated Address: " + address1 + "\n");

            Address address2 = new Address(123, "Main Street", "City", "4000", "QLD"); // All-arg constructor
            Console.WriteLine("Address (All-Arg Constructor): " + address2 + "\n");

            // ========================
            // Creating and testing Subject
            // ========================
            Subject subject1 = new Subject(); // No-arg constructor
            Console.WriteLine("Subject (No-Arg Constructor): " + subject1);

            subject1.SubjectCode = "CS202";
            subject1.SubjectName = "Advanced Programming";
            subject1.SubjectCost = 750.0;

            Console.WriteLine("Updated Subject: " + subject1 + "\n");

            Subject subject2 = new Subject("CS101", "Programming Basics", 500.0);
            Console.WriteLine("Subject (All-Arg Constructor): " + subject2 + "\n");

            // ========================
            // Creating and testing Enrolment
            // ========================
            Enrolment enrolment1 = new Enrolment(); // No-arg constructor
            Console.WriteLine("Enrollment (No-Arg Constructor): " + enrolment1);

            enrolment1.EnrolledSubject = subject1;
            enrolment1.DateEnrolled = new DateTime(2024, 6, 1);
            enrolment1.Grade = "B+";
            enrolment1.Semester = "Semester 2";

            Console.WriteLine("Updated Enrollment: " + enrolment1 + "\n");

            Enrolment enrolment2 = new Enrolment(
                subject2,
                new DateTime(2024, 3, 1),
                "A",
                "Semester 1");

            Console.WriteLine("Enrollment (All-Arg Constructor): " + enrolment2 + "\n");

            // ========================
            // Creating and testing Person
            // ========================
            Person person1 = new Person(); // No-arg constructor
            Console.WriteLine("Person (No-Arg Constructor): " + person1);

            person1.PersonName = "Bob Smith";
            person1.PersonEmail = "bob@example.com";
            person1.PersonPhoneNumber = "987654321";
            person1.PersonAddress = address1;

            Console.WriteLine("Updated Person: " + person1 + "\n");

            Person person2 = new Person("Alice Brown", "alice@example.com", "123456789", address2);
            Console.WriteLine("Person (All-Arg Constructor): " + person2 + "\n");

            // ========================
            // Creating and testing Student
            // ========================
            Student student1 = new Student(); // No-arg constructor
            Console.WriteLine("Student (No-Arg Constructor): " + student1);

            student1.StudentID = "S54321";
            student1.StudentProgram = "Engineering";
            student1.DateRegistered = new DateTime(2024, 5, 10);
            student1.Enrolment = enrolment1;

            Console.WriteLine("Updated Student: " + student1 + "\n");

            Student student2 = new Student(
                "John Doe",
                "john@example.com",
                "987654321",
                address2,
                "S12345",
                "Computer Science",
                new DateTime(2024, 2, 15),
                enrolment2);

            Console.WriteLine("Student (All-Arg Constructor): " + student2 + "\n");

            // ========================
            // Testing Equals, GetHashCode, and Operator Overloading
            // ========================

            Student studentA = new Student("John Doe", "john@example.com", "987654321", new Address(), "S12345", "Computer Science", new DateTime(2024, 2, 15), new Enrolment());
            Student studentB = new Student("John Doe", "john@example.com", "987654321", new Address(), "S12345", "Computer Science", new DateTime(2024, 2, 15), new Enrolment());
            Student studentC = new Student("Jane Doe", "jane@example.com", "123456789", new Address(), "S54321", "Engineering", new DateTime(2024, 3, 20), new Enrolment());

            // **Test 1: Equals() method - Expected True**
            Console.WriteLine("Test 1: studentA.Equals(studentB)");
            Console.WriteLine("Expected: True | Actual: " + studentA.Equals(studentB));
            // Explanation: Both students have the same StudentID, so Equals() should return True.

            // **Test 2: Equals() method - Expected False**
            Console.WriteLine("\nTest 2: studentA.Equals(studentC)");
            Console.WriteLine("Expected: False | Actual: " + studentA.Equals(studentC));
            // Explanation: studentA and studentC have different StudentID values, so Equals() should return False.

            // **Test 3: GetHashCode() method - Expected Same Hash**
            Console.WriteLine("\nTest 3: HashCode Comparison (studentA vs studentB)");
            Console.WriteLine("Expected: True | Actual: " + (studentA.GetHashCode() == studentB.GetHashCode()));
            // Explanation: Since studentA and studentB are considered equal, they should have the same hash code.

            // **Test 4: GetHashCode() method - Expected Different Hash**
            Console.WriteLine("\nTest 4: HashCode Comparison (studentA vs studentC)");
            Console.WriteLine("Expected: False | Actual: " + (studentA.GetHashCode() == studentC.GetHashCode()));
            // Explanation: studentA and studentC have different StudentID values, so they should have different hash codes.

            // **Test 5: == Operator Overloading - Expected True**
            Console.WriteLine("\nTest 5: studentA == studentB");
            Console.WriteLine("Expected: True | Actual: " + (studentA == studentB));
            // Explanation: Since studentA and studentB are equal, == should return True.

            // **Test 6: == Operator Overloading - Expected False**
            Console.WriteLine("\nTest 6: studentA == studentC");
            Console.WriteLine("Expected: False | Actual: " + (studentA == studentC));
            // Explanation: studentA and studentC are different, so == should return False.
        }
    }
}
