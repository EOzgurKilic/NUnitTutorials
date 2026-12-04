using System;
using System.Collections.Generic;
using System.Text;
using Calculator;

namespace AssertConstraints
{
    public class PropertyCollectionEquivalentOrderedExactCount
    {
        [OneTimeSetUp]
        public void SetUp()
        {
            Calculator cal = new Calculator();
        }
        [OneTimeTearDown]
        public void TearDown()
        {
        }

        [Test]
        //Property Constraint
        //tests if an object has a property with the name givne as argument and if the value of that is equal to the specified value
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
            Assert.That(ppl1, Is.EquivalentTo(ppl2));
        }
    }
}
public class Person
{
    public string Name { get; set; }
    public object Age { get; set; }
}