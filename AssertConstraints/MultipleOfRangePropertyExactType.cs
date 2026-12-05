using Calculator;
namespace AssertConstraints;

public class MultipleOfRangePropertyExactType
{
    //MultipleOf Constraint (Çarpanı mı?)
    [Test]
    public void MultipleOfTest()
    {
        Assert.That(20, Is.MultipleOf(4));
        Assert.That(20, Is.Odd);//Equivalent of Is.MultipleOf(2);
        Assert.That(21, Is.Even);//Equivalent of Is.Not.MultipleOf(2);
    }
    
    //InstanceOfType Constraint
    //Checks if an instance is a type or a type derived from that so it is Inheritance-aware
    //Syntax
    //InstanceOf(Type expectedType)
    //InstanceOf<T>()
    [Test]
    public void InstanceOfTypeTest()
    {
        Calculate cal = new();
        Assert.That(20, Is.InstanceOf<int>());
        Assert.That(cal, Is.InstanceOf(typeof(Calculate)));
    }
    
    //TypeOf Constraint
    //Checks if an instance is a precise type by failing derived or base classes as well in comparison to InstanceOfType
    //Syntax
    //TypeOf(Type expectedType)
    //TypeOf<T>()
    [Test]
    public void TypeOfTest()
    {
        Calculate cal = new();
        Assert.That(20, Is.TypeOf<int>());
        Assert.That(cal, Is.TypeOf(typeof(Calculate)));
    }
    
    
    //Range Constraint
    //Syntax
    //Is.InRange(IComparable from, IComparable to)
    [Test]
    public void RangeTest()
    {
        Assert.That(21, Is.InRange(1,21));//(Inclusive)
        Assert.That(20, Is.InRange(1,21));
        //For exclusive bounds, use Is.GreaterThan().And.LessThen()
        
        var start = new DateTime(2020, 12, 12);
        var end = new DateTime(2021, 12, 12);
        Assert.That(new DateTime(2021, 20, 10), Is.InRange(start, end)); //Can be used with DateTime instances
    }
}