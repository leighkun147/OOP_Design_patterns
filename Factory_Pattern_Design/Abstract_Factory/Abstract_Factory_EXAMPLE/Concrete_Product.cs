namespace abstractfactoryexample;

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