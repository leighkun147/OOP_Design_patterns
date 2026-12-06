//special X-tics 
//1, the actual creator method  will have a parameter that takes from the outside and makes the  <<newing>> using switch/case code block.
//2, we will have interface, concrete classes, enum, factory class, and client


//interface that the classes  will implement 
public interface INotifier
{
    void Notify();
}
//classes 
public class PhoneNotification: INotifier
{
    public void Notify()
    {
        System.Console.WriteLine("PhoneNotification");
    }
}
public class SMSNotification:INotifier
{
    public void Notify()
    {
        System.Console.WriteLine("SMSNotification");
    }
}
public class EmailNotification : INotifier()
{
    public void Notify()
    {
        System.Console.WriteLine("Email notification");
    }
}

//enum of the options 

public enum NotificationMethod
{
    PhoneNotification, 
    EmailNotification, 
    SMSNotification
}

//factory class 
public class NotificationChannelFactory
{
    //creats an object of one of the three classes based on an input 
    //using  switch/case 
}
