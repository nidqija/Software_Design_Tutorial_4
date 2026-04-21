using System;

// ─────────────────────────────────────────
// Step 1: Common interface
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
// ─────────────────────────────────────────
public static class NotificationFactory
{
    public static INotification Create(string type)
    {
        return type.Trim().ToLower() switch
        {
            "email" => new EmailNotification(),
            "sms"   => new SmsNotification(),
            "push"  => new PushNotification(),
            _       => throw new ArgumentException($"Unknown notification type: '{type}'")
        };
    }

    public static void PrintAvailableTypes()
    {
        Console.WriteLine("  Available channels: email, sms, push");
    }
}

// ─────────────────────────────────────────
// Step 4: Client with user input
// ─────────────────────────────────────────
class Program
{
    static void Main()
    {
        Console.WriteLine("===== NOTIFICATION SYSTEM (with Factory) =====\n");

        bool running = true;

        while (running)
        {
            Console.WriteLine("─────────────────────────────────────");
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("  1. Send a notification");
            Console.WriteLine("  2. Exit");
            Console.Write("\nEnter choice (1 or 2): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SendNotificationFlow();
                    break;

                case "2":
                    running = false;
                    Console.WriteLine("\nGoodbye!");
                    break;

                default:
                    Console.WriteLine("\n[!] Invalid choice. Please enter 1 or 2.\n");
                    break;
            }
        }
    }

    static void SendNotificationFlow()
    {
        // ── Step A: Ask for channel type ──
        Console.WriteLine();
        NotificationFactory.PrintAvailableTypes();
        Console.Write("Enter notification channel: ");
        string channelInput = Console.ReadLine();

        // ── Step B: Try to create via factory ──
        INotification notification;

        try
        {
            notification = NotificationFactory.Create(channelInput);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n[!] Error: {ex.Message}");
            Console.WriteLine("[!] Please choose a valid channel.\n");
            return;
        }

        // ── Step C: Ask for message ──
        Console.Write("Enter your message: ");
        string message = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("\n[!] Message cannot be empty.\n");
            return;
        }

        // ── Step D: Send via the interface — client never touches concrete class ──
        Console.WriteLine();
        notification.Send(message);
        Console.WriteLine("[✓] Notification sent successfully!\n");
    }
}