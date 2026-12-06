namespace abstractfactoryexample;

public interface IReportFactory
{
    IHeader CreateHeader(string content);
    IBody CreateBody(string content);
    IFooter CreateFooter(string content);
}
