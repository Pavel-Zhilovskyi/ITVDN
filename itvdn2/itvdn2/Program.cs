using itvdn2Class1;

namespace itvdn2;

internal class Program
{
    static void Main(string[] args)
    {
        var class1 = new MyClass1();
        itvdn2Class2.MyClass2 class2 = new itvdn2Class2.MyClass2();

        class1.Print();
        class2.Print();
    }
}