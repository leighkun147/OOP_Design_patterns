namespace abstractfactoryexample;

public sealed class PdfHeader(string content) : IHeader
{
    public string Render() => $"PDF header: {content}";
}

public sealed class PdfBody(string content) : IBody
{
    public string Render() => $"PDF body: {content}";
}

public sealed class PdfFooter(string content) : IFooter
{
    public string Render() => $"PDF footer: {content}";
}

public sealed class HtmlHeader(string content) : IHeader
{
    public string Render() => $"<header>{content}</header>";
}

public sealed class HtmlBody(string content) : IBody
{
    public string Render() => $"<main>{content}</main>";
}

public sealed class HtmlFooter(string content) : IFooter
{
    public string Render() => $"<footer>{content}</footer>";
}

public sealed class DocxHeader(string content) : IHeader
{
    public string Render() => $"DOCX heading: {content}";
}

public sealed class DocxBody(string content) : IBody
{
    public string Render() => $"DOCX paragraph: {content}";
}

public sealed class DocxFooter(string content) : IFooter
{
    public string Render() => $"DOCX footer: {content}";
}
