using System;
using System.Collections.Generic;
using System.Text;
using Calculator;

namespace AssertConstraints
{
    internal class SomeItemsAnyOfThrows
    {
        Calculate cal;
        [OneTimeSetUp]
        public void Setup()
        {
            cal = new Calculate();
        }
        [OneTimeTearDown]
        public void TearDown()
        {

        }

        //SomeItems Constraint
        //Checks if any elements of an IEnumerable satisfy the given contraint.
        [Test]
        public void SomeItemsTest()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            Assert.That(numbers, Has.Some.GreaterThan(4));
            Assert.That(numbers, Has.Some.EqualTo(3));
            //Has.Member(), Contains.Item(), and Does.Contain() are all equivalent to Has.Some.EqualTo().
        }


        //AnyOf Constraint
        //Checks if a value is any of a given set of values.
        [Test]
        public void AnyOfTest()
        {
            int number = 3;
            Assert.That(number, Is.AnyOf(1, 2, 3));
            Assert.That("Red", Is.AnyOf("RED", "gdfg", "sd").IgnoreCase);
        }


        //Throws Constraint
        //Checks if a delegate throws an exception of a given type.
        [Test]
        public void ThrowsTest()
        {
            Assert.That(() => new Exception(), Throws.TypeOf<Exception>());
            Assert.That(() => new Exception(), Throws.InstanceOf<Exception>());
            Assert.That(() => 10, Throws.Nothing);
        }
    }
}
