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
    public  class DoublyLinkedListTests
    {
        [Test]
        public void Test_AddFirst_StudentIsAtHead()
        {
            try
            {
                // Create a new instance of the DoublyLinkedList to store Student objects
                var myDoublyLinkedList = new EnrolmentSystem.DoublyLinkedList<Student>();

                // Get a test student from the shared test data
                Student student = TestData.Students[2]; //"Daniel Purple", "daniel@example.com", "890123456", new Address(), "S009", "Literature", DateTime.Now, new Enrolment())

                // Add the student to the head of the list
                myDoublyLinkedList.AddFirst(student);

                // Create an enumerator to walk through the list from the head
                var enumerator = myDoublyLinkedList.GetEnumerator();

                // Move to the first node (head)
                enumerator.MoveNext();

                // Store the first student in the list
                Student first = enumerator.Current;

                // Check that the first student is the one we added to the head
                Assert.AreEqual(student.StudentID, first.StudentID, "Student added to head should be first in the list.");
            }
            catch (Exception ex)
            {
                // If any error occurs during the test, mark it as failed and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }

        [Test]
        public void Test_AddLast_StudentIsAtTail()
        {
            try
            {
                // Create a new instance of the DoublyLinkedList to store Student objects
                var myDoublyLinkedList = new EnrolmentSystem.DoublyLinkedList<Student>();

                // Get a test student from the shared test data
                Student student = TestData.Students[5]; // ("Jane Smith", "jane@example.com", "987654321", new Address(), "S002", "Computer Science", DateTime.Now, new Enrolment())

                // Add the student to the tail of the list
                myDoublyLinkedList.AddLast(student);

                // Create an enumerator to walk through the list from the head
                var enumerator = myDoublyLinkedList.GetEnumerator();

                // Traverse through the entire list to reach the last node
                Student last = null;
                while (enumerator.MoveNext())
                {
                    last = enumerator.Current; // store current as last seen student
                }

                // Check that the last student is the one we added to the tail
                Assert.AreEqual(student.StudentID, last.StudentID, "Student added to tail should be last in the list.");
            }
            catch (Exception ex)
            {
                // If any error occurs during the test, mark it as failed and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }

        [Test]
        public void Test_Contains_StudentFound()
        {
            try
            {
                // Create a new instance of the DoublyLinkedList to store Student objects
                var myDoublyLinkedList = new EnrolmentSystem.DoublyLinkedList<Student>();

                // Get a test student from the shared test data
                Student student = TestData.Students[1]; // ("Jessica Orange", "jessica@example.com", "678901234", new Address(), "S010", "Music", DateTime.Now, new Enrolment()),

                // Add the student to the list
                myDoublyLinkedList.AddFirst(student);

                // Check if the student exists in the list
                bool exists = myDoublyLinkedList.Contains(student);

                // The result should be true because the student was added
                Assert.IsTrue(exists, "Student should be found in the list.");
            }
            catch (Exception ex)
            {
                // If any error occurs during the test, mark it as failed and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }
        [Test]
        public void Test_RemoveFirstStudent()
        {
            try
            {
                // Create a new instance of the DoublyLinkedList to store Student objects
                var myDoublyLinkedList = new EnrolmentSystem.DoublyLinkedList<Student>();

                // Get two students from the test data
                Student student1 = TestData.Students[0]; // ("Emily White", "emily@example.com", "345678901", new Address(), "S004", "Biology", DateTime.Now, new Enrolment()), will be removed
                Student student2 = TestData.Students[9]; // ("Alice Brown", "alice@example.com", "234567890", new Address(), "S003", "Mathematics", DateTime.Now, new Enrolment()) should remain

                // Add both students: student2 second, student1 first (will be at head)
                myDoublyLinkedList.AddFirst(student2); // will be after head
                myDoublyLinkedList.AddFirst(student1); // will be head

                // Remove the first student from the list
                myDoublyLinkedList.RemoveFirst();

                // Check that student1 is no longer in the list
                bool exists = myDoublyLinkedList.Contains(student1);
                Assert.IsFalse(exists, "The student at the head should have been removed.");

                // Optional: verify that student2 is now at the head
                var enumerator = myDoublyLinkedList.GetEnumerator();
                enumerator.MoveNext();
                Student current = enumerator.Current;
                Assert.AreEqual(student2.StudentID, current.StudentID, "The second student should now be at the head.");
            }
            catch (Exception ex)
            {
                // If any error occurs during the test, mark it as failed and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }
        [Test]
        public void Test_RemoveLast_StudentIsRemoved()
        {
            try
            {
                // Create a new instance of the DoublyLinkedList to store Student objects
                var myDoublyLinkedList = new EnrolmentSystem.DoublyLinkedList<Student>();

                // Get two students from the test data
                Student student1 = TestData.Students[0]; // ("Emily White", "emily@example.com", "345678901", new Address(), "S004", "Biology", DateTime.Now, new Enrolment()), will remain
                Student student2 = TestData.Students[9]; // ("Alice Brown", "alice@example.com", "234567890", new Address(), "S003", "Mathematics", DateTime.Now, new Enrolment()) - will be removed (tail)

                // Add both students in order so that student2 is at the tail
                myDoublyLinkedList.AddLast(student1); // head
                myDoublyLinkedList.AddLast(student2); // tail

                // Remove the last student (tail)
                myDoublyLinkedList.RemoveLast();

                // Check that student2 was removed from the list
                bool exists = myDoublyLinkedList.Contains(student2);
                Assert.IsFalse(exists, "The student at the tail should have been removed.");

                // Optional: check that student1 is still in the list
                Assert.IsTrue(myDoublyLinkedList.Contains(student1), "The head student should still be in the list.");
            }
            catch (Exception ex)
            {
                // If any error occurs during the test, mark it as failed and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }



    }
}
