namespace abstractfactoryexample;

public class Footer : Ifooter
{
    private  string? _footer;
    public Footer(string? content="")
    {
        _footer=content;
    } 
      public void SetFooter(string? content="")
    {
        _footer=content;
    } 
}
public class Header : Iheader
{
    private  string? _header;
     public  Header(string? content="")
    {
        _header=content;
    } 
      public void SetHeader(string? content="")
    {
        _header=content;
    } 
}
public class Body : Ibody
{
    private  string? _body;
    public Body(string? content="")
    {
        _body=content;
    } 
      public void SetBody(string? content="")
    {
        _body=content;
    } 
}