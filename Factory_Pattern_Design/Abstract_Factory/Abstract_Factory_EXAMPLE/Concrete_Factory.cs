namespace abstractfactoryexample;
 
 //factory 1 
 //here is where we have an instance of the concrete products.
public class  PDFexport : ExportReport
{
    
    public override void Export()
    {
       System.Console.WriteLine("pdf report exported");;
    }
}

//factory 2 
public class  HTMLexport : ExportReport
{

        public override void Export()
    {
       System.Console.WriteLine("HTML report exported");;
    }
}
public class  DOCXexport : ExportReport
{
    public override void Export()
    {
       System.Console.WriteLine("DOCX report exported");;
    }
}
