using System;
using System.Collections.Generic;
using System.Text;
using Calculator;

namespace AssertConstraints
{
    public class PropertyCollectionEquivalentOrderedExactCount
    {
        Calculate cal;
        [OneTimeSetUp]
        public void SetUp()
        {
            cal = new Calculate();
        }
        [OneTimeTearDown]
        public void TearDown()
        {
        }

        [Test]
        //Property Constraint
        //tests if an object has a property with the name given as argument and if the value of that is equal to the specified value
        public void PropertyCheck()
        {
            //If no constraint follows Has.Property(), it becomes a PropertyExistsConstraint.

            //Default Usage
            Assert.That(" ", Has.Property("Length").EqualTo(1));
            Assert.That(cal, Has.Property("PropertyInt").EqualTo(0));

            //ShortCut ones
            Assert.That(new List<int> { 1,2,3}, Has.Count.EqualTo(3));
            Assert.That(new int[1] {1}, Has.Length.EqualTo(1));

            /*
            Has.Length       // Equivalent to Has.Property("Length")
            Has.Count        // Equivalent to Has.Property("Count")
            Has.Message      // Equivalent to Has.Property("Message") for exceptions
            Has.InnerException // Equivalent to Has.Property("InnerException") for exceptions
             */
        }

        [Test]
        //Collection Equivalent Constraint
        //Checks if two collections have the same elements, regardless of order.
        public void CollectionEquivalent()
        {
            int[] arr1 = { 1, 2, 3 };
            List<int> arr2 = new List<int> { 3, 2, 1 };
            Assert.That(arr1, Is.EquivalentTo(arr2));

            //It checks the properties of the object properties in the collection regardless of the order too
            var ppl1 = new Person[2] { new Person { Name = "John", Age = 30 }, new Person { Name = "Jane", Age = 25 } };
            var ppl2 = new Person[2] { new Person { Name = "Jane", Age = 25 }, new Person { Name = "John", Age = 30} };
            Assert.That(ppl1, Is.EquivalentTo(ppl2).UsingPropertiesComparer());
        }


        //CollectionOrdered Constraint
        //Checks if an IEnumerable is ordered.
        [Test]
        public void CollectionOrdered()
        {
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = { 3, 2, 1 };
            string[] alphabetical = { "apple", "banana", "cherry" };
            Assert.That(arr1, Is.Ordered);//default check is ascending order
            Assert.That(arr1, Is.Ordered.Ascending);
            Assert.That(arr2, Is.Ordered.Descending);
            Assert.That(alphabetical, Is.Ordered); //default check for strings is alphabetical order.

            //Property-based ordering
            var ppl = new Person[3] {new Person { Name = "ad", Age = 35} ,new Person { Name = "Jaded", Age = 25 }, new Person { Name = "Jane", Age = 30 } };
            Assert.That(ppl, Is.Ordered.By("Name").Then.By("Age"));
        }


        //ExactCount Constraint
        //Checks if an IEnumerable contains exactly the specified number of elements that meet a given constraint.
        [Test]
        public void ExactCountTest()
        {
            int[] arr1 = { 1, 2, 3, 4, 5 };
            Assert.That(arr1, Has.Exactly(2).GreaterThan(3));
            Assert.That(arr1, Has.Exactly(3).LessThan(4));
            Assert.That(arr1, Has.Exactly(5).Items);
        }


        //AllItems Constraint
        //Applies a constraint to all elements in an IEnumerable, succeding only if all elements satisfy the constraint.
        [Test]
        public void AllItemsTest()
        {
            int[] arr1 = { 1, 2, 3, 4, 5 };
            Assert.That(arr1, Has.All.GreaterThanOrEqualTo(0));
        }
    }
}
public class Person
{
    public string Name { get; set; }
    public object Age { get; set; }
}