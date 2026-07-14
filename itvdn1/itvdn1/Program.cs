namespace itvdn1;

class MyClassA
{
    private string a;

    public MyClassA(string a)
    {
        this.a = a;
    }

    public void Print()
    {
        Console.WriteLine(a);
    }
}

class MyClassB
{
    private string b;

    public MyClassB(string b)
    {
        this.b = b;
    }

    public void Print()
    {
        Console.WriteLine(b);
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        var classA = new MyClassA("pasha");
        var classB = new MyClassB("rox");

        classA.Print();
        classB.Print();
    }
}
