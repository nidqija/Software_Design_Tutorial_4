using System;

// ─────────────────────────────────────────
// Step 1: Define the common interface
// ─────────────────────────────────────────
public interface INotification
{
    void Send(string message);
}

// ─────────────────────────────────────────
// Step 2: Concrete implementations
// ─────────────────────────────────────────
public class EmailNotification : INotification
{
    public void Send(string message)
        => Console.WriteLine($"[Email]  Sending: \"{message}\"");
}

public class SmsNotification : INotification
{
    public void Send(string message)
        => Console.WriteLine($"[SMS]    Sending: \"{message}\"");
}

public class PushNotification : INotification
{
    public void Send(string message)
        => Console.WriteLine($"[Push]   Sending: \"{message}\"");
}

// ─────────────────────────────────────────
// Step 3: The Factory
// The ONLY place that says "new"
// ─────────────────────────────────────────
public static class NotificationFactory
{
    public static INotification Create(string type)
    {
        return type.ToLower() switch
        {
            "email" => new EmailNotification(),
            "sms"   => new SmsNotification(),
            "push"  => new PushNotification(),
            _       => throw new ArgumentException($"Unknown notification type: '{type}'")
        };
    }
}

// ─────────────────────────────────────────
// Step 4: Client — knows nothing about
//         concrete classes, only INotification
// ─────────────────────────────────────────
class Program
{
    static void Main()
    {
        string[] channels = { "email", "sms", "push" };

        foreach (var channel in channels)
        {
            INotification notification = NotificationFactory.Create(channel);
            notification.Send("Your order has been shipped!");
        }

        Console.WriteLine();

        // Runtime decision — type comes from outside (config, DB, user input)
        string userPreference = "sms";
        INotification preferred = NotificationFactory.Create(userPreference);
        preferred.Send("Your OTP is 482910");
    }
}