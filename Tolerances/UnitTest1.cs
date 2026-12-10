namespace Tolerances
{
    public class Tests
    {
        [OneTimeSetUp]
        public void Setup()
        {
        }

        //Tolerances
        //Used to pass a test if the actual value is within a specified tolerance range of the expected value.
        
        [Test]
        public void Test1()
        {
            Assert.That(6, Is.EqualTo(5).Within(1));
            Assert.That(7, Is.EqualTo(5).Within(100).Percent);
            Assert.That(new TimeSpan(0,1,0), Is.EqualTo(new TimeSpan(0,2,0)).Within(120).Seconds);
        }


        //Time sets
        [Test]
        public void TimeVals() {
            DateTime dt1 = new DateTime(2027, 1, 1, 12, 0, 0);
            DateTime dt2 = new DateTime(2026, 1, 1, 12, 0, 0);
            DateTime dt3 = new DateTime(2026, 2, 1, 12, 0, 0);
            DateTime dt4 = new DateTime(2026, 1, 2, 12, 0, 0);
            DateTime dt5 = new DateTime(2026, 1, 1, 12, 1, 0);

            Assert.That(dt1, Is.EqualTo(dt2).Within(500).Days);
            Assert.That(dt1, Is.EqualTo(dt3).Within(32).Days);
            Assert.That(dt1, Is.EqualTo(dt4).Within(50).Hours);
            Assert.That(dt1, Is.EqualTo(dt5).Within(70).Minutes);
        }
    


        //Arrays, Collections, Dictionaries, and Tuples
        [Test]
        public void Test2() {
            double[] expected = new double[] { 1.0, 2.0, 3.0 };
            double[] actual = new double[] { 1.2, 2.2, 3.2 };
            Assert.That(actual, Is.EqualTo(expected).Within(0.5)); //Compares the corresponding elements of the two arrays and passes if each pair of elements is within the specified tolerance.


            //Dictionaries
            //In dictionaries, identical keys' values are compared, and the test passes if the differences between values for each key are within the specified tolerance.
            Dictionary<string, int> map1 = new Dictionary<string, int> { ["apple"] = 10, ["banana"] = 20 };
            Dictionary<string, int> map2 = new Dictionary<string, int> { ["banana"] = 25, ["apple"] = 15 };
            Assert.That(map1, Is.EqualTo(map2).Within(10));

            //Tuples
            //Numeric types are compared with the tolerance while non-numeric types are expected the same.
            var tup = (5, "five");
            var tup2 = (7, "five");
            Assert.That(tup, Is.EqualTo(tup2).Within(5));


            //When you use UsingPropertiesComparer, the comparison is done based on the properties of the objects that can take tolerances and the rest is ignored.

            //Unordered collections cannot be compared with tolerances through those constrains especially for comparing such collections.
            //Instead, you should sort the collections first and then compare them with tolerances.


            //Comparison constraints like GreaterThan, LessThan, etc. support tolerances.
            Assert.That(5, Is.GreaterThanOrEqualTo(6).Within(1)); //This will pass because 5 is greater than 6 - 1 (which is 5).
        }
    }
}
