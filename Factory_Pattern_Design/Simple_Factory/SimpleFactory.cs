//special X-tics 
//1, the actual creator method  will have a parameter that takes from the outside and makes the  <<newing>> using switch/case code block.
//2, we will have interface, concrete classes, enum, factory class, and client


//interface that the classes  will implement 
using System.Collections;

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
public class EmailNotification:INotifier
{
    public void Notify()
    {
        System.Console.WriteLine("Email notification");
    }
}
public class FacebookNotification: INotifier
{
  public void Notify()
    {
        System.Console.WriteLine("facebook notification");
    }   
}

//enum of the options 

public enum NotificationMethod
{
    PhoneNotification, 
    EmailNotification, 
    SMSNotification, 
    FacebookNotification
}

//factory class 
public class NotificationChannelFactory
{
    //creats an object of one of the three classes based on an input 
    //using  switch/case 
    //a static  and its value is instanced here 
    public static INotifier Create(NotificationMethod method) => method switch
{
    NotificationMethod.PhoneNotification => new PhoneNotification(),
    NotificationMethod.SMSNotification   => new SMSNotification(),
    NotificationMethod.EmailNotification => new EmailNotification(),
    NotificationMethod.FacebookNotification => new  FacebookNotification(),
    _ => throw new NotSupportedException($"We don't support {method} now buddy.")
};
    }

//client program 
public class Program
{
    public static void Main(string[] args)
    {
        //test the factory 
        var notifier= NotificationChannelFactory.Create(NotificationMethod.FacebookNotification);
         notifier.Notify();

    }
}


//this satisfies OCP because if we need to add a new notification method 

//1, add a new notification method on the enum list 
//2, new class of tht notification method
//3, in the notification factory class add anew case block accordingly 
//3, DONE 