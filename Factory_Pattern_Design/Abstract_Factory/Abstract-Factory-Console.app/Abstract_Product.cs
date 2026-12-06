namespace abstractfactoryexample;

public interface IHeader
{
    void SetHeader(string? content="");
}
public interface IBody
{
    void SetBody(string? content="");
}
public interface IFooter
{
    void SetFooter(string? content="");
}
