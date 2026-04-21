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