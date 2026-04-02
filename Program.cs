using System;

class Program
{
    public delegate void Notify(string message);

    static void Main()
    {
        //Creating delegate instance
        Notify notify = null;

        // Adding methods (Multicast Delegate)
        notify += SendEmail;
        notify += SendSMS;
        notify += SendWhatsApp;

        Console.WriteLine("---- Sending Notification (All Channels) ----");
        notify("Hello Ganesh!");

        //  Remove one method
        notify -= SendSMS;
        //Console.WriteLine("------REmoved sms channel--------------");
        Console.WriteLine("\n---- After Removing SMS ----");
        notify("Hello Again!");
    }
    public static void SendEmail(string message)
    {
        Console.WriteLine("Email Sent: " + message);
    }

    public static void SendSMS(string message)
    {
        Console.WriteLine("SMS Sent: " + message);
    }

    public static void SendWhatsApp(string message)
    {
        Console.WriteLine("WhatsApp Sent: " + message);
    }
}