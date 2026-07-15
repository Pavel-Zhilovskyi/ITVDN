namespace itvdnLes3;

internal class Program
{
    static void Main(string[] args)
    {
        Invoice invoice = new Invoice()
        {
            Date = DateTime.Parse("07/4/2026"),
            Number = "54-TK-12345",
            To = "Book house",
            From = "Microsoft",
            storeKeeperSurname = "Ivanov",
            forwarderSurname = "Petrov"
        };

        Console.WriteLine(invoice.Date);
        Console.WriteLine(invoice.Number);
        Console.WriteLine(invoice.To);
        Console.WriteLine(invoice.From);
        Console.WriteLine(invoice.storeKeeperSurname);
        Console.WriteLine(invoice.forwarderSurname);
    }
}

//class MyClass
//{
//    public MyClass()
//    {
//        Property = "Some value...";
//    }
//    public string Property { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        //MyClass instance = new MyClass() { Property = "Hello" };
//        //MyClass instance = new MyClass { Property = "Hello" };
//        MyClass instance = new() { Property = "Hello" };
//    }
//}

//public class WeatherObservation
//{
//    public DateTime RecordedAt { get; init; }
//    public decimal TemperatureInCelsius { get; init; }
//    public decimal PressureInMillibars{ get; init; }

//    public override string ToString() =>
//        $"At {RecordedAt:h:mm tt} on {RecordedAt:M/d/yyyy}: " +
//        $"Temp = {TemperatureInCelsius}, with {PressureInMillibars} pressure";
//}

//class Program
//{
//    static void Main()
//    {
//        var now = new WeatherObservation
//        {
//            RecordedAt = DateTime.Now,
//            TemperatureInCelsius = 20,
//            PressureInMillibars = 998.0m
//        };
//        Console.WriteLine(now);
//    }
//}