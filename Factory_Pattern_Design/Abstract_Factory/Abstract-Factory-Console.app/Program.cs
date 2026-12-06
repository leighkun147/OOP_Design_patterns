using abstractfactoryexample;

public class Program
{
    public static void Main(string[] args)
    {
        IReportFactory factory = new HtmlReportFactory();

        IHeader header = factory.CreateHeader("Quarterly report");
        IBody body = factory.CreateBody("Revenue increased by 12%.");
        IFooter footer = factory.CreateFooter("Confidential");

        Console.WriteLine(header.Render());
        Console.WriteLine(body.Render());
        Console.WriteLine(footer.Render());
    }
}