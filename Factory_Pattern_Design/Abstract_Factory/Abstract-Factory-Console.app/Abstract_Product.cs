namespace abstractfactoryexample;

public interface Iheader
{
    void SetHeader(string? content="");
}
public interface Ibody
{
    void SetBody(string? content="");
}
public interface Ifooter
{
    void SetFooter(string? content="");
}
