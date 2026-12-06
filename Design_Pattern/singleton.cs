using System.ComponentModel;

public sealed class Singleton
{
    //class prop
    private static readonly Lazy<Singleton> _singleton= new (() => new Singleton());
     //getter for the singleton 
     public static Singleton Singleton
    {
        get
        {
            return _singleton.Value;
        }
    }
    //bathroom key 
    private static readonly List<string> _logs=new(); 
    private static readonly object _bathroomkey;
    
     //singleton constructor 
     private Singleton(){}

     //multi-threading safety 
    public void Log(string message)
    {
        //multithreading safe logging
        lock (_bathroomkey)
        {
            _logs.Add(message);
        }
    }
     public List<string> GetLog()
    {
        //multithreading safe getting of loggs 
        lock(_bathroomkey){
        return new List<string>(_logs);
        }
    }

}