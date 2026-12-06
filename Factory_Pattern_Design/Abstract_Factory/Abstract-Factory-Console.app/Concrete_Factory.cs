namespace abstractfactoryexample;

public sealed class PdfReportFactory : IReportFactory
{
    public IHeader CreateHeader(string content) => new PdfHeader(content);
    public IBody CreateBody(string content) => new PdfBody(content);
    public IFooter CreateFooter(string content) => new PdfFooter(content);
}

public sealed class HtmlReportFactory : IReportFactory
{
    public IHeader CreateHeader(string content) => new HtmlHeader(content);
    public IBody CreateBody(string content) => new HtmlBody(content);
    public IFooter CreateFooter(string content) => new HtmlFooter(content);
}

public sealed class DocxReportFactory : IReportFactory
{
    public IHeader CreateHeader(string content) => new DocxHeader(content);
    public IBody CreateBody(string content) => new DocxBody(content);
    public IFooter CreateFooter(string content) => new DocxFooter(content);
}
