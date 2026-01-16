using System;
using NUnit.Framework;
using EnrolmentSystem;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace EnrolmentSystemTests
{
    [TestFixture] // Marks this class as a test fixture for NUnit
    public class UtilityTests
    {
        // Array of Student objects to use in the tests
        private Student[] students;

        // This method will run before each test to initialize the array of students
        [SetUp]
        public void Setup()
        {
            // Initialize the array in RANDOM order (not sorted by StudentID)
            students = new Student[]
            {
                new Student("Emily White", "emily@example.com", "345678901", new Address(), "S004", "Biology", DateTime.Now, new Enrolment()),
                new Student("Jessica Orange", "jessica@example.com", "678901234", new Address(), "S010", "Music", DateTime.Now, new Enrolment()),
                new Student("Daniel Purple", "daniel@example.com", "890123456", new Address(), "S009", "Literature", DateTime.Now, new Enrolment()),
                new Student("John Doe", "john@example.com", "123456789", new Address(), "S001", "Engineering", DateTime.Now, new Enrolment()),
                new Student("Sarah Tayler", "sarah@example.com", "567890123", new Address(), "S006", "Chemistry", DateTime.Now, new Enrolment()),
                new Student("Jane Smith", "jane@example.com", "987654321", new Address(), "S002", "Computer Science", DateTime.Now, new Enrolment()),
                new Student("Michael Black", "michael@example.com", "789012345", new Address(), "S005", "Physics", DateTime.Now, new Enrolment()),
                new Student("David Blue", "david@example.com", "901234567", new Address(), "S007", "History", DateTime.Now, new Enrolment()),
                new Student("Olivia Baker", "olivia@example.com", "456789012", new Address(), "S008", "Art", DateTime.Now, new Enrolment()),
                new Student("Alice Brown", "alice@example.com", "234567890", new Address(), "S003", "Mathematics", DateTime.Now, new Enrolment())
            };
        }

        // ----------------------------- LINEAR SEARCH TESTS -----------------------------

        [Test]
        public void TestLinearSearch_Found()
        {
            // Search for a known student (students[3] should exist)
            int index = Utility.LinearSearchArray(students, students[3]);
            Assert.AreEqual(3, index); // Expected index should be 3
        }

        [Test]
        public void TestLinearSearch_NotFound()
        {
            // Search for a student that does NOT exist
            Student unknownStudent = new Student("Unknown", "unknown@example.com", "000000000", new Address(), "S999", "Unknown", DateTime.Now, new Enrolment());
            int index = Utility.LinearSearchArray(students, unknownStudent);
            Assert.AreEqual(-1, index); // Expected to return -1 (not found)
        }

        // ----------------------------- BINARY SEARCH TESTS -----------------------------

        [Test]
        public void TestBinarySearch_Found()
        {
            // Sort the array before binary search
            Utility.BubbleSortAscending(students);

            // Search for a known student using the actual object from the sorted array
            Student studentToFind = students.First(s => s.StudentID == "S007");

            int index = Utility.BinarySearchOfInt(students, studentToFind);

            Assert.AreEqual(6, index); // Confirm the exact position
            Assert.AreEqual("S007", students[index].StudentID); // Confirm correct student
        }

        [Test]
        public void TestBinarySearch_NotFound()
        {
            // Sort the array before binary search
            Utility.BubbleSortAscending(students);

            // Search for a student that does NOT exist
            Student unknownStudent = new Student("Unknown", "unknown@example.com", "000000000", new Address(), "S999", "Unknown", DateTime.Now, new Enrolment());
            int index = Utility.BinarySearchOfInt(students, unknownStudent);
            Assert.AreEqual(-1, index); // Expected to return -1 (not found)
        }

        // ----------------------------- SORT TESTS -----------------------------

        [Test]
        public void TestSortAscending()
        {
            // Sort the array in ascending order by StudentID
            Utility.BubbleSortAscending(students);

            // Define the expected correct order of StudentID values
            string[] expectedStudentIdOrder = new string[]
            {"S001", "S002", "S003", "S004", "S005","S006", "S007", "S008", "S009", "S010"};

            // Get the StudentID values from the sorted array
            string[] actualStudentIdOrder = students.Select(student => student.StudentID).ToArray();

            // Compare the two arrays to ensure sorting was correct
            CollectionAssert.AreEqual(expectedStudentIdOrder, actualStudentIdOrder);
        }

        [Test]
        public void TestSortDescending()
        {
            // Sort the array in descending order by StudentID
            Utility.BubbleSortDescending(students);

            // Define the expected correct descending order of StudentID values
            string[] expectedStudentIdOrder = new string[]
            { "S010", "S009", "S008", "S007", "S006","S005", "S004", "S003", "S002", "S001"};

            // Get the StudentID values from the sorted array
            string[] actualStudentIdOrder = students.Select(student => student.StudentID).ToArray();

            // Compare the two arrays to ensure sorting was correct
            CollectionAssert.AreEqual(expectedStudentIdOrder, actualStudentIdOrder);
        }

    }
}
