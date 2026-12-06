//abstract factory 
//5 elements 
//1, abstract factory //the main factory interface EG: ICOUNTRY 
//2, concrete factory :- realclasses inheriting the abstract factory  
//3, abstract product(interface) :- 
//4, concrete product 
//5, client 

//REPORT EXPORTER 
//it can export reports in both pdf, html and docx 
//generates compatible Header, Body, and Footer components tailored to each. 

//abstract factory 
using System.Security.Cryptography;

public abstract class ExportReport
{
    public abstract void Export(); 
}

//concrete factories 
//they will use the concrete products 

//factory 1 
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

    //instanciate header class 
    //instanciate footer and body classes 
    private string header = new Header.value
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


//abstract product 

public interface Iheader
{
    void Header();
}
public interface Ibody
{
    void Body();
}
public interface Ifooter
{
    void Footer(string content);
}

//concrete product 

public class Footer : Ifooter
{
    private  string _footer;
      public void Footer(string content="")
    {
        _footer=content;
    } 
}
public class Header : Iheader
{
    private  string _header;
      public void Header(string content="")
    {
        _header=content;
    } 
}
public class Body : Ifooter
{
    private  string _body;
      public void Body(string content="")
    {
        _body=content;
    } 
}