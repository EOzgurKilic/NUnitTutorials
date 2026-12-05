namespace AssertConstraints;

public class StartsEndsWithGreaterLessEqual
{
    //StartsWith Constraint
    [Test]
    public void StartsWith()
    {
        Assert.That("Hey", Does.StartWith("He"));
    }
    
    //EndsWith Constraint
    [Test]
    public void EndsWith()
    {
        Assert.That("Hey", Does.EndWith("ey"));
    }
    
    //GreaterThan Constraint
    [Test]
    public void GreaterThan()
    {
        Assert.That(5, Is.GreaterThan(4));
        Assert.That(5, Is.GreaterThanOrEqualTo(5));
        Assert.That(-5, Is.Positive);//Equals Is.GreaterThan(0)
        
        //Can be used with DateTime
        Assert.That(DateTime.Now, Is.GreaterThan(DateTime.Today));
    }
    
    //LessThan Constraint
    [Test]
    public void LessThan()
    {
        Assert.That(5, Is.LessThan(6));
        Assert.That(5, Is.LessThanOrEqualTo(5));
        Assert.That(-5, Is.Negative);//Equals Is.LessThan(0)
    }
}