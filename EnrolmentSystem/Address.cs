using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public class Address
    {
        // Property Assessor Method for address number
        public int StreetNum { get; set; }

        // Property Assessor Method for address name
        public string StreetName { get; set; }

        // Property Assessor Method for address suburb
        public string Suburb { get; set; }

        // Property Assessor Method for address post code
        public string Postcode { get; set; }

        // Property Assessor Method for address state
        public string State { get; set; }

        // Constants for default values
        public const int DEF_STREET_NUMBER = 0;
        public const string DEF_STREET_NAME = "No address name provided";
        public const string DEF_SUBURB = "No suburb provided";
        public const string DEF_POSTCODE = "No postcode provided";
        public const string DEF_STATE = "No state provided";


        //Constructors
        //  Constructor (no args) - called when new object is created not knowing the values for  address number, address name, address suburb, address post code, address state
        public Address(): this(DEF_STREET_NUMBER, DEF_STREET_NAME, DEF_SUBURB, DEF_POSTCODE, DEF_STATE)
        {
            //call all-arg - default values will be used for  address number, address name, address suburb, address post code, address state
        }
        //  Constructor (all args) - called when new object created knowing the values for address number, address name, address suburb, address post code, address state
        public Address(int streetNum, string streetName, string suburb, string postcode, string state)
        {
            StreetNum = streetNum;
            StreetName = streetName;
            Suburb = suburb;
            Postcode = postcode;
            State = state;
        }

        //ToString method
        public override string ToString()
        {
            return "Street Number: " + StreetNum + " Street Name: " + StreetName + " Suburb: " + Suburb + " Postcode: " + Postcode + " State: " + State;
        }
    }
}
