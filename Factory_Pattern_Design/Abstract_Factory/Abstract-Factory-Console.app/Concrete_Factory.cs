namespace abstractfactoryexample;
 
 //factory 1 
 //here is where we have an instance of the concrete products.
public class  PDFexport : ExportReport
{ 
    //prepares the header+footer+body in private 

    public override Header CreateHeader(string content) => new Header(content);
    public override Body CreateBody(string content) => new Body(content);
    public override Footer CreateFooter(string content) => new Footer(content);
    public override void Export()
    {
       System.Console.WriteLine("pdf report exported");;
    }
}

//factory 2 
public class  HTMLexport : ExportReport
{
    public override Header CreateHeader(string content) => new Header(content);
    public override Body CreateBody(string content) => new Body(content);
    public override Footer CreateFooter(string content) => new Footer(content);

    public override void Export()
    {
       System.Console.WriteLine("HTML report exported");;
    }
}
public class  DOCXexport : ExportReport
{

    public override Header CreateHeader(string content) => new Header(content);
    public override Body CreateBody(string content) => new Body(content);
    public override Footer CreateFooter(string content) => new Footer(content);

    public override void Export()
    {
       System.Console.WriteLine("DOCX report exported");;
    }
}
