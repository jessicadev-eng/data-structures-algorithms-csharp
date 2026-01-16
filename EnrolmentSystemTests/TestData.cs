using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnrolmentSystem;


namespace EnrolmentSystemTests
{
    public class TestData
    {
        public static readonly Student[] Students = new Student[]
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
}
