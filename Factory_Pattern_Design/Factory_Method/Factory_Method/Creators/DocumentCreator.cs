using  factorymethod.models; 

namespace Factorymethod.Creators; 

public abstract class DocumentCreator
{
    //static method which creates the document 
    public abstract Idocument Document(); 


}

public class PDFDocumentCreator : DocumentCreator
{
    public override  Idocument Document() => new PDFDocument();
}
public class HTMLDocumentCreator : DocumentCreator
{
    public override  Idocument Document() => new HTMlDocument();
}