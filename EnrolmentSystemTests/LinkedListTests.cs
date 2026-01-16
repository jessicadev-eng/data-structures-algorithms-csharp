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
    public class LinkedListTests
    {

        [Test]
        public void Test_AddFirst_StudentIsAtHead()
        {
            try
            {
                // Create a new singly linked list of Student objects
                var myLinkedList = new EnrolmentSystem.LinkedList<Student>();

                // Get a student from test data to add to the head
                Student student = TestData.Students[3];//"John Doe", "john@example.com", "123456789", new Address(), "S001", "Engineering", DateTime.Now, new Enrolment())

                // Add student to the beginning of the list
                myLinkedList.AddFirst(student);

                // Create an enumerator to iterate over the list
                var enumerator = myLinkedList.GetEnumerator(); //Starts at the fisrt node

                // Move to the first element in the list
                enumerator.MoveNext(); //move to the fisrt node (head)

                // Get the current student
                Student first = enumerator.Current; //get the node

                // Verify that the first student is the one added at the head
                Assert.AreEqual(student.StudentID, first.StudentID, "The student added to Head should appear first when enumerating.");
            }
            catch (Exception ex)
            {
                // If any exception occurs, fail the test and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }

        [Test]
        public void Test_AddLast_StudentIsAtTail()
        {
            try
            {
                // Create a new singly linked list of Student objects
                var myLinkedList = new EnrolmentSystem.LinkedList<Student>();

                // Get a student from test data to add to the tail
                Student student = TestData.Students[3]; //"John Doe", "john@example.com", "123456789", new Address(), "S001", "Engineering", DateTime.Now, new Enrolment())

                // Add the student to the end of the list
                myLinkedList.AddLast(student);

                // Create an enumerator to iterate over the list
                var enumerator = myLinkedList.GetEnumerator();

                // Loop through the list to reach the last element
                Student last = null;
                while (enumerator.MoveNext())
                {
                    last = enumerator.Current;
                }

                // Verify that the last student is the one we added
                Assert.AreEqual(student.StudentID, last.StudentID, "The student added to Tail should appear last when enumerating.");
            }
            catch (Exception ex)
            {
                // If any exception occurs, fail the test and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }
        
        [Test]
        public void Test_Contains_StudentFound()
        {
            try
            {
                // Create a new singly linked list of Student objects
                var myLinkedList = new EnrolmentSystem.LinkedList<Student>();

                // Get a student from test data
                Student student = TestData.Students[3]; // John Doe

                // Add the student to the list
                myLinkedList.AddFirst(student);

                // Check if the student exists in the list
                bool exists = myLinkedList.Contains(student);

                // Assert that the student is found
                Assert.IsTrue(exists, "The student should be found in the list.");
            }
            catch (Exception ex)
            {
                // If any exception occurs, fail the test and show the error message
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }

        [Test]
        public void Test_RemoveFirstStudent()
        {
            try
            {
                // Create a new singly linked list of Student objects
                var myLinkedList = new EnrolmentSystem.LinkedList<Student>();

                // Get two students from test data
                Student student1 = TestData.Students[3]; // John Doe - will be removed
                Student student2 = TestData.Students[4]; // Sarah Tayler - should remain

                // Add both students to the list
                myLinkedList.AddFirst(student2); // will become second
                myLinkedList.AddFirst(student1); // will become head

                // Remove the first student (student1)
                myLinkedList.RemoveFirst();

                // Check if student1 is still in the list (should NOT be)
                bool exists = myLinkedList.Contains(student1);

                // Verify that student1 was removed
                Assert.IsFalse(exists, "The student at the head should have been removed.");

                // Optional: verify student2 is now at the head
                var enumerator = myLinkedList.GetEnumerator();
                enumerator.MoveNext();
                Student current = enumerator.Current;
                Assert.AreEqual(student2.StudentID, current.StudentID, "The second student should now be at the head.");
            }
            catch (Exception ex)
            {
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }

        [Test]
        public void Test_RemoveLastStudent()
        {
            try
            {
                // Create a new singly linked list of Student objects
                var myLinkedList = new EnrolmentSystem.LinkedList<Student>();

                // Get two students from test data
                Student student1 = TestData.Students[3]; // John Doe - should stay
                Student student2 = TestData.Students[4]; // Sarah Tayler - will be removed

                // Add both students to the list
                myLinkedList.AddFirst(student2); // will become second
                myLinkedList.AddFirst(student1); // will become head

                // Remove the last student (student2)
                myLinkedList.RemoveLast();

                // Check if student2 is still in the list (should NOT be)
                bool exists = myLinkedList.Contains(student2);

                // Verify that student2 was removed
                Assert.IsFalse(exists, "The student at the tail should have been removed.");

                // Optional: check that student1 is still present
                Assert.IsTrue(myLinkedList.Contains(student1), "The student at the head should still be in the list.");
            }
            catch (Exception ex)
            {
                Assert.Fail("Exception occurred: " + ex.Message);
            }
        }
    }
}
