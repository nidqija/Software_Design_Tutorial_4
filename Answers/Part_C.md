### Question 1: Singleton



a) Draw UM: diagram for Singleton pattern



![alt text](image-1.png)

![alt text](image-2.png)


b) Explain why using Singleton Pattern.

The Singleton Pattern is used to ensure that a class has only one instance and provides a global point of access to that instance. This is particularly useful when exactly one object is needed to coordinate actions across the system. For example, it can be used for managing a connection to a database, logging, or configuration settings where having multiple instances could lead to inconsistent behavior or resource conflicts.


c) Write a C# sample for Singleton pattern

code before singleton pattern

```csharp

using System;
using System.Collections.Generic;

// ─────────────────────────────────────────
// UserSession — NO Singleton (broken)
// Each caller does: new UserSession()
// ─────────────────────────────────────────
public class UserSession
{
    public string Username { get; set; }
    public List<string> CartItems { get; set; }
    public int LoyaltyPoints { get; set; }

    public UserSession()
    {
        CartItems = new List<string>();
        Console.WriteLine(">>> NEW UserSession object created!");
    }

    public void Login(string username)
    {
        Username = username;
        Console.WriteLine($"Logged in as: {Username}");
    }

    public void AddToCart(string item)
    {
        CartItems.Add(item);
        Console.WriteLine($"Added '{item}' to cart. Total items: {CartItems.Count}");
    }

    public void AddLoyaltyPoints(int points)
    {
        LoyaltyPoints += points;
        Console.WriteLine($"Loyalty points updated: {LoyaltyPoints}");
    }
}

// ─────────────────────────────────────────
// OrderScreen — creates its OWN session
// ─────────────────────────────────────────
public class OrderScreen
{
    private UserSession _session;

    public OrderScreen()
    {
        _session = new UserSession(); // creates a brand new object
    }

    public void Load()
    {
        _session.Login("ali@email.com");
        _session.AddToCart("Latte");
        _session.AddToCart("Muffin");
        Console.WriteLine($"[OrderScreen] Cart has {_session.CartItems.Count} item(s).");
    }
}

// ─────────────────────────────────────────
// PaymentScreen — creates its OWN session
// ─────────────────────────────────────────
public class PaymentScreen
{
    private UserSession _session;

    public PaymentScreen()
    {
        _session = new UserSession(); // creates a DIFFERENT new object
    }

    public void Load()
    {
        Console.WriteLine($"[PaymentScreen] Charging user: '{_session.Username}'");
        Console.WriteLine($"[PaymentScreen] Cart has {_session.CartItems.Count} item(s).");
        // Username is null, cart is empty — knows nothing about OrderScreen's session!
    }
}

// ─────────────────────────────────────────
// LoyaltyScreen — creates its OWN session
// ─────────────────────────────────────────
public class LoyaltyScreen
{
    private UserSession _session;

    public LoyaltyScreen()
    {
        _session = new UserSession(); // yet ANOTHER new object
    }

    public void Load()
    {
        _session.AddLoyaltyPoints(50);
        Console.WriteLine($"[LoyaltyScreen] Points for '{_session.Username}': {_session.LoyaltyPoints}");
        // Username is null — completely disconnected from the login in OrderScreen!
    }
}

// ─────────────────────────────────────────
// Program entry point
// ─────────────────────────────────────────
class Program
{
    static void Main()
    {
        Console.WriteLine("===== WITHOUT SINGLETON (broken) =====\n");

        var orderScreen   = new OrderScreen();
        var paymentScreen = new PaymentScreen();
        var loyaltyScreen = new LoyaltyScreen();

        orderScreen.Load();
        Console.WriteLine();

        paymentScreen.Load();
        Console.WriteLine();

        loyaltyScreen.Load();
    }
}


```


code after singleton pattern

```csharp
using System;
using System.Collections.Generic;

// ─────────────────────────────────────────
// UserSession — WITH Singleton (fixed)
// Only one instance ever exists
// ─────────────────────────────────────────
public sealed class UserSession
{
    private static readonly Lazy<UserSession> _instance =
        new Lazy<UserSession>(() => new UserSession());

    public string Username { get; set; }
    public List<string> CartItems { get; set; }
    public int LoyaltyPoints { get; set; }

    // Private constructor — no one can do "new UserSession()" outside
    private UserSession()
    {
        CartItems = new List<string>();
        Console.WriteLine(">>> UserSession instance created (only once!)");
    }

    // The one and only access point
    public static UserSession Instance => _instance.Value;

    public void Login(string username)
    {
        Username = username;
        Console.WriteLine($"Logged in as: {Username}");
    }

    public void AddToCart(string item)
    {
        CartItems.Add(item);
        Console.WriteLine($"Added '{item}' to cart. Total items: {CartItems.Count}");
    }

    public void AddLoyaltyPoints(int points)
    {
        LoyaltyPoints += points;
        Console.WriteLine($"Loyalty points updated: {LoyaltyPoints}");
    }
}

// ─────────────────────────────────────────
// OrderScreen — uses shared singleton
// ─────────────────────────────────────────
public class OrderScreen
{
    private UserSession _session => UserSession.Instance;

    public void Load()
    {
        _session.Login("ali@email.com");
        _session.AddToCart("Latte");
        _session.AddToCart("Muffin");
        Console.WriteLine($"[OrderScreen] Cart has {_session.CartItems.Count} item(s).");
    }
}

// ─────────────────────────────────────────
// PaymentScreen — uses the SAME singleton
// ─────────────────────────────────────────
public class PaymentScreen
{
    private UserSession _session => UserSession.Instance;

    public void Load()
    {
        Console.WriteLine($"[PaymentScreen] Charging user: '{_session.Username}'");
        Console.WriteLine($"[PaymentScreen] Cart has {_session.CartItems.Count} item(s).");

        _session.AddLoyaltyPoints(100);
    }
}

// ─────────────────────────────────────────
// LoyaltyScreen — uses the SAME singleton
// ─────────────────────────────────────────
public class LoyaltyScreen
{
    private UserSession _session => UserSession.Instance;

    public void Load()
    {
        Console.WriteLine($"[LoyaltyScreen] Points for '{_session.Username}': {_session.LoyaltyPoints}");
        Console.WriteLine($"[LoyaltyScreen] Cart preview: {string.Join(", ", _session.CartItems)}");
    }
}

// ─────────────────────────────────────────
// Program entry point
// ─────────────────────────────────────────
class Program
{
    static void Main()
    {
        Console.WriteLine("===== WITH SINGLETON (fixed) =====\n");

        var orderScreen   = new OrderScreen();
        var paymentScreen = new PaymentScreen();
        var loyaltyScreen = new LoyaltyScreen();

        orderScreen.Load();
        Console.WriteLine();

        paymentScreen.Load();
        Console.WriteLine();

        loyaltyScreen.Load();

        Console.WriteLine();
        Console.WriteLine($"Same instance? {ReferenceEquals(UserSession.Instance, UserSession.Instance)}");
    }
}
```

a) Draw UM: diagram for Factory Pattern

![alt text](image-3.png)


b) Explain why using Factory Pattern.

The Factory Pattern is used to create objects without exposing the instantiation logic to the client and to refer to the newly created object using a common interface. This pattern promotes loose coupling by eliminating the need for the client to know about the specific classes that are being instantiated. It allows for greater flexibility and scalability, as new types of objects can be added without modifying existing code, adhering to the Open/Closed Principle. Additionally, it can help manage and centralize object creation, making it easier to maintain and test the codebase.

&nbsp;


c) Write a C# sample for Factory Pattern.


code before factory pattern

```csharp

using System;

// ─────────────────────────────────────────
// NO Factory — broken / naive version
// Client manually decides & constructs
// every concrete class itself
// ─────────────────────────────────────────

// Concrete classes — no shared interface
// ─────────────────────────────────────────
public class EmailNotification
{
    public void SendEmail(string message)
        => Console.WriteLine($"[Email]  Sending: \"{message}\"");
}

public class SmsNotification
{
    public void SendSms(string message)
        => Console.WriteLine($"[SMS]    Sending: \"{message}\"");
}

public class PushNotification
{
    public void SendPush(string message)
        => Console.WriteLine($"[Push]   Sending: \"{message}\"");
}

// ─────────────────────────────────────────
// Client — does everything manually
// Knows about EVERY concrete class
// ─────────────────────────────────────────
class Program
{
    static void Main()
    {
        Console.WriteLine("===== WITHOUT FACTORY (broken) =====\n");

        // Hardcoded type checks scattered everywhere
        // Client must know how to construct each class
        // and which method name to call on each one

        string[] channels = { "email", "sms", "push" };

        foreach (var channel in channels)
        {
            if (channel == "email")
            {
                // Client directly instantiates — tightly coupled
                var email = new EmailNotification();
                email.SendEmail("Your order has been shipped!");  // different method name!
            }
            else if (channel == "sms")
            {
                var sms = new SmsNotification();
                sms.SendSms("Your order has been shipped!");      // different method name!
            }
            else if (channel == "push")
            {
                var push = new PushNotification();
                push.SendPush("Your order has been shipped!");    // different method name!
            }
            else
            {
                Console.WriteLine($"Unknown channel: {channel}");
            }
        }

        Console.WriteLine();

        // Runtime decision — same mess repeated in a different screen/service
        string userPreference = "sms";

        if (userPreference == "email")
        {
            var email = new EmailNotification();
            email.SendEmail("Your OTP is 482910");
        }
        else if (userPreference == "sms")
        {
            var sms = new SmsNotification();
            sms.SendSms("Your OTP is 482910");
        }
        else if (userPreference == "push")
        {
            var push = new PushNotification();
            push.SendPush("Your OTP is 482910");
        }

        Console.WriteLine();
        Console.WriteLine("--- Problems with this approach ---");
        Console.WriteLine("1. Every call site repeats the same if/else block.");
        Console.WriteLine("2. Each class has a different method name (SendEmail vs SendSms vs SendPush).");
        Console.WriteLine("3. Adding WhatsAppNotification means editing EVERY if/else block in the codebase.");
        Console.WriteLine("4. Client is tightly coupled to all 3 concrete classes.");
        Console.WriteLine("5. Cannot swap implementations at runtime cleanly.");
    }
}

```


code after factory pattern

```csharp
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
```