namespace abstractfactoryexample;

public abstract class ExportReport
{ 
    public abstract IHeader CreateHeader(string content);
    public abstract IBody CreateBody(string content);
    public abstract IFooter CreateFooter(string content);

    public abstract void Export(); 
}
