using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public class Person
    {
        /*We do not need this if we create getters and setters with the new method
        private string name;
        private string email;
        private string phoneNumber;*/

        // Property Assessor Method for name
        public string PersonName { get; set; }

        // Property Assessor Method for email
        public string PersonEmail { get; set; }

        // Property Assessor Method for phoneNumber
        public string PersonPhoneNumber { get; set; }

        // Property Assessor Method for address
        public Address PersonAddress { get; set; }

        //Constants for defaults
        public const string DEF_NAME = "No name provided";
        public const string DEF_EMAIL = "No email provided";
        public const string DEF_PHONENUMBER = "No phone number provided";



        //Constructors
        //  Constructor (no args) - called when new object is created not knowing the values for name, email and phone number
        public Person() : this(DEF_NAME, DEF_EMAIL, DEF_PHONENUMBER, new Address())
        {
            //call all-arg - default values will be used for name, email and phone number
        }

        //  Constructor (all args) - called when new object created knowing the values for name, email and phone number
        public Person(string name, string email, string phoneNumber, Address address)
        {
            PersonName = name;   // assign 'name' (via Assessor method)
            PersonEmail = email;   // assign 'email' (via Assessor method)
            PersonPhoneNumber = phoneNumber; // assign 'phoneNumber' (via Assessor method)
            PersonAddress = address; // assign 'Address' (via Assessor method)
        }

        //ToString
        public override string ToString()       // *** Note - OVERRIDE ***
        {
            return "Person Name: " + PersonName + " Person Email: " + PersonEmail + " Person Phone Number: " + PersonPhoneNumber + " Address Details: " + PersonAddress; // returned via Accessor method (not var)
        }

    }


}
