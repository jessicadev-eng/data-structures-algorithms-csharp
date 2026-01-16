using System;
using NUnit.Framework;
using EnrolmentSystem;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;


namespace EnrolmentSystemTests
{
    [TestFixture]
    public class BinaryTreeTests
    {
        // Builds a binary tree with 7 Student objects to be used in all traversal tests
        private BinaryTree<Student> BuildBalancedTree()
        {
            var tree = new BinaryTree<Student>();

            // Add students in a specific order to create a non-linear tree structure
            tree.Add(TestData.Students[4]); // S006
            tree.Add(TestData.Students[1]); // S010
            tree.Add(TestData.Students[0]); // S004
            tree.Add(TestData.Students[6]); // S005
            tree.Add(TestData.Students[3]); // S001
            tree.Add(TestData.Students[2]); // S009
            tree.Add(TestData.Students[5]); // S002

            return tree;
        }

        [Test]
        public void Test_PreOrder()
        {
            try
            {
                // Arrange: Build the binary tree with known student data
                var tree = BuildBalancedTree();

                // Prepare to capture the console output from traversal
                var output = new StringWriter();
                Console.SetOut(output);

                // Act: Perform PreOrder traversal (Root → Left → Right)
                tree.TraversePreOrder(tree.Root);
                Console.WriteLine(); // Separador de línea como en el ejemplo del documento

                // Convert output into a list of StudentIDs
                var actual = output.ToString().Trim().Split(' ').ToList();

                // Expected StudentIDs based on PreOrder traversal of constructed tree
                var expected = new List<string> { "S006", "S004", "S001", "S002", "S005", "S010", "S009" };

                // Assert the result matches expected order
                CollectionAssert.AreEqual(expected, actual);
            }
            catch (Exception ex)
            {
                // Fail the test if an error occurs
                Assert.Fail("Exception in PreOrder test: " + ex.Message);
            }
        }

        [Test]
        public void Test_InOrder()
        {
            try
            {
                // Arrange: Build the binary tree
                var tree = BuildBalancedTree();

                // Capture console output
                var output = new StringWriter();
                Console.SetOut(output);

                // Act: Perform InOrder traversal (Left → Root → Right)
                tree.TraverseInOrder(tree.Root);
                Console.WriteLine();


                // Read the captured output
                var actual = output.ToString().Trim().Split(' ').ToList();

                // Expected order from InOrder traversal (gives sorted StudentIDs)
                var expected = new List<string> { "S001", "S002", "S004", "S005", "S006", "S009", "S010" };

                // Verify output matches expected sorted StudentIDs
                CollectionAssert.AreEqual(expected, actual);
            }
            catch (Exception ex)
            {
                Assert.Fail("Exception in InOrder test: " + ex.Message);
            }
        }

        [Test]
        public void Test_PostOrder()
        {
            try
            {
                // Arrange: Build the binary tree
                var tree = BuildBalancedTree();

                // Redirect output to capture traversal results
                var output = new StringWriter();
                Console.SetOut(output);

                // Act: Perform PostOrder traversal (Left → Right → Root)
                tree.TraversePostOrder(tree.Root);
                Console.WriteLine();

                // Split captured StudentIDs from output
                var actual = output.ToString().Trim().Split(' ').ToList();

                // Expected result of PostOrder traversal
                var expected = new List<string> { "S002", "S001", "S005", "S004", "S009", "S010", "S006" };

                // Assert traversal output matches expected order
                CollectionAssert.AreEqual(expected, actual);
            }
            catch (Exception ex)
            {
                Assert.Fail("Exception in PostOrder test: " + ex.Message);
            }
        }
    }
}