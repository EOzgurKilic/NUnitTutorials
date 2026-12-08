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
    }
}
