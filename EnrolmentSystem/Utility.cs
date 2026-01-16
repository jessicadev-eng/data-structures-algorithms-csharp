using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EnrolmentSystem
{
    public class Utility
    {
        /// <summary>
        /// Performs a sequential search through an array of any type <T>
        /// </summary>
        /// <typeparam name="T">The type of the elements in the array. T must implement IComparable</typeparam>
        /// <param name="myArray">The array to search through.</param>
        /// <param name="target">The value to search for</param>
        /// <returns>The index of the value if found; otherwise, -1.</returns>
        public static int LinearSearchArray<T>(T[]myArray, T target) where T : IComparable<T> // T is a generic type, meaning that the method can work with any data type
            //The 'target' parameter is the value to search for in the array. 
            //T must implement IComparable<T> so that the values can be compared using the CompareTo() method.
        {
            try
            {
                int i = 0; // Initialize index to zero
                bool found = false;   // Initialize a boolean to track if the value is found

                while (!found && i < myArray.Length) // While the value is not found and the index is within the array bounds
                {
                    // Compare the target value with the current element in the array
                    if (target.CompareTo(myArray[i]) == 0) // If they are equal (CompareTo returns 0)
                        found = true; // Mark as found
                    else
                        i++;  // Move to the next element
                }

                // If the index is within the array bounds, the value was found
                if (i < myArray.Length)
                    return i;  // Return the index of the found value
                else
                    return -1; // If not found, return -1
            }
            catch (Exception ex)
            {
                // Handle unexpected runtime errors and print message
                Console.WriteLine("Error during linear search: " + ex.Message);
                return -1;
            }
        }
        /// <summary>
        /// Performs a binary search through an array of any type <T>
        /// </summary>
        /// <typeparam name="T">The type of the elements in the array. T must implement IComparable</typeparam>
        /// <param name="myArray">The array to search through.</param>
        /// <param name="target">The value to search for</param>
        /// <returns>The index of the value if found; otherwise, -1.</returns>
        /*Start: Begin with a sorted list and identify the middle element. 
        Compare: Compare the target value with the middle element.
        If the target is equal to the middle element, the search is complete.
        If the target is less than the middle element, discard the right half of the list and search the left half. 
        If the target is greater than the middle element, discard the left half of the list and search the right half. 
        Repeat: Continue dividing the remaining portion of the list in half until the target is found or the list is empty. */
        public static int BinarySearchOfInt<T>(T[] myArray, T target) where T : IComparable<T>
        {
            try
            {
                // Initialize the lower bound of the search range
                int min = 0;

                // Initialize the upper bound of the search range
                int max = myArray.Length - 1;

                // Variable to store the middle index
                int mid;

                // Continue searching while the range is valid (min is less than or equal to max)
                do
                {
                    mid = (min + max) / 2;// Calculate the middle index of the current search range

                    int comparison = target.CompareTo(myArray[mid]); // Compare the target value with the value at the middle index

                    if (comparison == 0) // Value found, return index
                        return mid;

                    if (comparison > 0) // Value is greater → search in the right half, "bigger values"
                        min = mid + 1;
                    else // Value is smaller → search in the left half "smaller values"
                        max = mid - 1;

                } while (min <= max);// Continue until the range is invalid (min > max)

                return -1; // Value not found
            }
            catch (Exception ex)
            {
                // Handle runtime errors and print error message
                Console.WriteLine("Error during binary search: " + ex.Message);
                return -1;
            }
        }

        /// <summary>
        /// Using Bubble Sort to sort an array of any type <T> in ascending order 
        /// </summary>
        /// <typeparam name="T">The type of elements in the array. T must implement IComparable.</typeparam>
        /// <param name="myArray">The array to sort.</param>
        public static void BubbleSortAscending<T>(T[] myArray) where T : IComparable<T>
        {

            int length = myArray.Length; // Get the length of the array
            for (int i = 0; i < length - 1; i++)// Outer loop to repeat passes through the array
            {
                for (int j = 0; j < length - 1 - i; j++)// Inner loop to compare adjacent elements
                {
                    // Compare two adjacent elements
                    if (myArray[j].CompareTo(myArray[j + 1]) > 0)
                    {
                        // If the left element is greater than the right one, swap them
                        T temp = myArray[j];
                        myArray[j] = myArray[j + 1];// Move right element to the left
                        myArray[j + 1] = temp;// Move stored left element to the right
                    }
                }
            }
        }

        /// <summary>
        /// Using Bubble Sort to sort an array of any type <T> in descending order
        /// </summary>
        /// <typeparam name="T">The type of elements in the array. T must implement IComparable.</typeparam>
        /// <param name="myArray">The array to sort.</</param>
        public static void BubbleSortDescending<T>(T[] myArray) where T : IComparable<T>
        {
            int length = myArray.Length;
            for (int i = 0; i < length - 1; i++)
            {
                for (int j = 0; j < length - 1 - i; j++)
                {
                    // Compare two adjacent elements using CompareTo
                    if (myArray[j].CompareTo(myArray[j + 1]) < 0)
                    {
                        // If the left element is less than the right one, swap them
                        T temp = myArray[j]; // Store left element temporarily
                        myArray[j] = myArray[j + 1]; // Move right element to the left
                        myArray[j + 1] = temp;// Move stored left element to the right
                    }
                }
            }
        }

    }
}
