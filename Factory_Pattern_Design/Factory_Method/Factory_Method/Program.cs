using System.Reflection.Metadata;
using  factorymethod.models; 

using Factorymethod.Creators; 
public class Program
{
    public static void Main(string[] args)
    {
        //program 
        DocumentCreator creator= new HTMLDocumentCreator();
        creator.Document();
    }
}