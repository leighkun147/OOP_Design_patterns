//hidden dependency(bad practice)

//provider class 
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Versioning;

public sealed class Providerclass
{
    //creates an intance of it self 
    private static readonly decimal _provider=new Providerclass();
    //getter 
    public decimal provider
    {
        get
        {
            return _provider.value; 
        }
    }
    //constructor 
    public Providerclass(){}
    //service property 
    private readonly object _serivice;
    //method (serivice)
    public int Serivce()
    {
        return _serivice; 
    }
}
//class using the provider class 

public class Usesprovider
{
    //yields result using the data hidden inside the provider class 
    //creates an instance of the other class inside 
    public decimal provider_value = Providerclass.provider.value();
    public void   ServiceB
    {
        
    }
}

//dependency injection(Good practice)

public interface Iserver
{
    int Myservice(decimal input){}
}
 