namespace AssertConstraints;

public class ContainsHelper
{
    //Contains
    
    // Comparison with Other Helpers:
    //
    // Contains.Item(x)     -> Collection contains x (general collection membership)
    // Contains.Key(k)      -> Dictionary contains key k (dictionary key lookup)
    // Contains.Value(v)    -> Dictionary contains value v (dictionary value search)
    // Contains.Substring(s)-> String contains s (substring matching)
    // Does.Contain(x)      -> Smart containment (auto-routes based on type)
    // Has.Member(x)        -> Collection contains x (same as Contains.Item)
    
    
    //String Containment
    [Test]
    public void ContainsString()
    {
        //Substring method is used for strings in Contains class
        Assert.That("Hey", Contains.Substring("Hey"));
        Assert.That("Hey", Contains.Substring("HEY").IgnoreCase);//Ignores the case sensitivity
        Assert.That("Hey", Contains.Substring("HEY").Using(StringComparison.OrdinalIgnoreCase));//Using is used to specify a comparison way. For strings, you can only utilize StringComparison Enum structure. For Item and Value (from dictionaries) Using is available and can take IComparer<>
            //.IgnoreCase                 -Case-insensitive matching (Can be used in Strings and Collections)
            //.IgnoreWhiteSpace           -Ignore whitespace in item equality (!!!Can be only used with  collections and that means you have use Does.Contain(*string) instead of Contains.Substring to avoid explicitly specifying the type of the data as string and treat it as a collection, which allows you to utilize this modifier and the one below!!!)
            //.IgnoreLineEndingFormat     -Ignore line endings in item equality (!!!Can be only used with  collections!!!)
    }
    
    //Collection Containment
    [Test]
    public void ContainsCollection()
    {
        //Item method is used for Collections in Contains class
        int[] intArr = { 1, 2, 3 };
        List<string> stringList = new(){ "Hey", "Hasdasy", "Hdgfsdfey", "Hsfdgey", "Hwtewey", "Hrey" };
        Assert.That(intArr, Contains.Item(2).And.Contains(3));
        Assert.That(stringList, Contains.Item("Hey").And.Contains("Hrey"));
    }
    
    //Dictionary Containment
    [Test]
    public void ContainsDictionary()
    {
        //Key and Value methods are used for Collections in Contains class
        Dictionary<int, string> intStringEquavilents = new()
        {
            {1, "1"},
            {2, "2"},
            {3, "3"},
            {4, "4"},
            {5, "5"},
        };
        Assert.That(intStringEquavilents, Contains.Key(2).WithValue("2"));//We are also able to check the corresponding value of a Key
        Assert.That(intStringEquavilents, Contains.Value("2"));
    }
    
    //Smart Routing with Does.Contain
    //Does.Contain automatically routes to the appropriate constraint helper
    [Test]
    public void ContainsObject()
    {
        Assert.That("Hey", Does.Contain("HEY").IgnoreCase);
        
        int[] intArr = { 1, 2, 3 };
        List<string> stringList = new(){ "Hey", "Hasdasy", "Hdgfsdfey", "Hsfdgey", "Hwtewey", "Hrey" };
        Assert.That(intArr, Does.Contain(2).And.Contains(3));
        Assert.That(stringList, Does.Contain("Hey").And.Contains("Hrey"));
        
        Dictionary<int, string> intStringEquavilents = new()
        {
            {1, "1"},
            {2, "2"},
            {3, "3"},
            {4, "4"},
            {5, "5"},
        };
        Assert.That(intStringEquavilents, Does.ContainKey(2).WithValue("2"));
        Assert.That(intStringEquavilents, Does.ContainValue("2"));
    }
}