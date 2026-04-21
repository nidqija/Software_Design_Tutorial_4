using System;
using System.Collections.Generic;

// 1. The Prototype Interface
public interface IEmailPrototype
{
    IEmailPrototype Clone();
    void Send(string recipientName);
}

// 2. The Concrete Prototype
public class EmailTemplate : IEmailPrototype
{
    public string Subject { get; set; }
    public string Body { get; set; }
    public string Footer { get; set; }
    public string HeaderLogoBase64 { get; set; } // Represents a "heavy" asset

    public EmailTemplate(string subject, string body, string logo)
    {
        // Imagine this constructor simulates a slow database/disk hit
        Console.WriteLine($"[SYSTEM] Loading Template: '{subject}' and processing high-res logo...");
        this.Subject = subject;
        this.Body = body;
        this.HeaderLogoBase64 = logo;
        this.Footer = "© 2026 TechCorp Global | Unsubscribe | Privacy Policy";
    }

    // The Prototype Magic
    public IEmailPrototype Clone()
    {
        // MemberwiseClone creates a fast, bitwise copy of the object in RAM
        return (IEmailPrototype)this.MemberwiseClone();
    }

    public void Send(string recipientName)
    {
        string personalizedBody = Body.Replace("[Name]", recipientName);
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"TO: {recipientName}");
        Console.WriteLine($"SUBJECT: {Subject}");
        Console.WriteLine($"BODY: {personalizedBody}");
        Console.WriteLine($"FOOTER: {Footer}");
        Console.WriteLine("--------------------------------------------------\n");
    }
}

// 3. The Prototype Registry (Template Manager)
public class EmailRegistry
{
    private Dictionary<string, IEmailPrototype> _templates = new();

    public void AddTemplate(string key, IEmailPrototype template) 
        => _templates[key] = template;

    public IEmailPrototype GetNewDraft(string key) 
        => _templates[key].Clone();
}


// 4. Client Code
class Program
{
    static void Main()
    {
        EmailRegistry registry = new EmailRegistry();

        // Initialize Master Templates ONCE (e.g., at App Startup)
        registry.AddTemplate("Welcome", new EmailTemplate(
            "Welcome to the Platform!", 
            "Hi [Name], we're glad you're here.", 
            "base64_heavy_logo_data"
        ));

        registry.AddTemplate("ResetPassword", new EmailTemplate(
            "Password Reset Request", 
            "Hi [Name], click here to reset your password.", 
            "base64_heavy_logo_data"
        ));

          registry.AddTemplate("Goodbye!", new EmailTemplate(
            "Goodbye!", 
            "Hi [Name], we're sorry to see you go.", 
            "base64_heavy_logo_data"
        ));



        // --- LATER IN THE APP ---

        // User A joins: Clone the welcome template
        var welcomeDraft = registry.GetNewDraft("Welcome");
        welcomeDraft.Send("Alice");

        // User B joins: Clone the same master template
        // No "Heavy" constructor logic runs this time!
        var welcomeDraft2 = registry.GetNewDraft("Welcome");
        welcomeDraft2.Send("Bob");

        // Admin triggers a password reset
        var resetDraft = registry.GetNewDraft("ResetPassword");
        resetDraft.Send("Charlie");

        var goodbyeDraft = registry.GetNewDraft("Goodbye!");
        goodbyeDraft.Send("Dave");
    }
}