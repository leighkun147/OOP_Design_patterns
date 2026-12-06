namespace abstractfactoryexample;

public abstract class ExportReport
{ 
    public abstract Header CreateHeader(string content);
    public abstract Body CreateBody(string content);
    public abstract Footer CreateFooter(string content);

    public abstract void Export(); 
}
