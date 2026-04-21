#### PART B (30 minutes) – Assignment Related
##### Group Work

---


###### Builder Pattern:
---
1. Introduce the Builder pattern, which separates the construction of a complex object
from its representation, allowing the same construction process to create different
representations.

&nbsp;

- ANSWER : The Builder pattern is a design pattern that allows for the step-by-step construction of complex objects. It separates the construction process from the final representation, enabling the same construction process to create different representations of an object. This is particularly useful when creating objects that require multiple steps or configurations, as it promotes code reusability and maintainability. The Builder pattern typically involves a Director class that orchestrates the building process and a Builder interface that defines the methods for creating different parts of the object. Concrete Builder classes implement this interface to create specific representations of the object.

&nbsp;

- for example : Imagine a Computer object. To create a basic version, you might only need a CPU and RAM. But for a high-end version, you need a GPU, liquid cooling, multiple SSDs, and RGB lighting.

&nbsp;

- Without the Builder pattern, you would either have:

&nbsp;

- A massive constructor: 
new Computer("Intel", "16GB", "Nvidia", true, true, "500GB", ...) 
(Hard to read and error-prone).

&nbsp;

- Too many constructors: One for every possible combination of parts.

&nbsp;

---

2. Use a real-world example such as a build/customers your own laptop online shop.

&nbsp;

- ANSWER : When you buy a laptop online, you aren't just picking a box off a shelf; you are often using a Builder Pattern interface. The website guides you through a step-by-step customization process, and only at the very end is the specific "Laptop" object finalized for production.

&nbsp;

- The Workflow
Instead of the shop having 1,000 pre-built combinations in their warehouse, they provide a "Configurator."

- Step 1: Choose your Processor (i5, i7, i9).

- Step 2: Choose your RAM (8GB, 16GB, 32GB).

- Step 3: Add optional extras (Touchscreen, Backlit Keyboard, Extra Battery).

- The Result: You click "Add to Cart," which triggers the Build() function.

&nbsp;

##### code example :

1. code before builder pattern (complex constructor)
```csharp


public class Laptop
{
    public string CPU { get; set; }
    public int RAM { get; set; }
    public string Storage { get; set; }
    public bool HasTouchscreen { get; set; }
    public bool HasRGB { get; set; }

    public Laptop(string cpu, int ram, string storage, bool hasTouchscreen, bool hasRGB)
    {
        CPU = cpu;
        RAM = ram;
        Storage = storage;
        HasTouchscreen = hasTouchscreen;
        HasRGB = hasRGB;
    }

    public Laptop() { }

    
}

var laptop = new Laptop("Intel i7", 16, "512GB SSD", true, false);

Console.WriteLine($"CPU: {laptop.CPU}, RAM: {laptop.RAM}GB, Storage: {laptop.Storage}, Touchscreen: {laptop.HasTouchscreen}, RGB: {laptop.HasRGB}");



```
the product
```csharp
public class Laptop
{
    public string CPU { get; set; }
    public int RAM { get; set; }
    public string Storage { get; set; }
    public bool HasTouchscreen { get; set; }
    public bool HasRGB { get; set; }
}
```

the builder
```csharp
public class LaptopBuilder
{
    private Laptop _laptop = new Laptop();

    public LaptopBuilder SetProcessor(string cpu) {
        _laptop.CPU = cpu;
        return this;
    }

    public LaptopBuilder SetMemory(int gb) {
        _laptop.RAM = gb;
        return this;
    }

    public LaptopBuilder AddTouchscreen() {
        _laptop.HasTouchscreen = true;
        return this;
    }

    public Laptop Build() => _laptop;
}

```

the client

```csharp
var laptop = new LaptopBuilder()
    .SetProcessor("Intel i7")
    .SetMemory(16)
    .AddTouchscreen()
    .Build();

Console.WriteLine($"CPU: {laptop.CPU}, RAM: {laptop.RAM}GB, Storage: {laptop.Storage}, Touchscreen: {laptop.HasTouchscreen}, RGB: {laptop.HasRGB}");

```

---
&nbsp;

3. Discuss how Builder enhances code readability and manageability, especially for
complex object creation.

- ANSWER : 
The Builder pattern enhances code readability and manageability by providing a clear and fluent interface for constructing complex objects. Instead of having a constructor with many parameters, which can be confusing and error-prone, the Builder pattern allows you to set properties in a more intuitive way. Each method in the builder can be named to reflect its purpose, making it easier for developers to understand what each step does. Additionally, the Builder pattern promotes separation of concerns, as the construction logic is encapsulated within the builder class, keeping the client code clean and focused on using the object rather than how it is created. This leads to improved maintainability, as changes to the construction process only affect the builder class, without impacting the client code that uses it.
---

###### Prototype Pattern:

1. Explain the Prototype pattern, which creates new objects by copying an existing object,
known as the prototype.

- ANSWER : The Prototype pattern is a design pattern that allows for the creation of new objects by copying an existing object, known as the prototype. This pattern is particularly useful when the process of creating a new object is expensive or complex. Instead of creating a new object from scratch, you can clone an existing object and then modify it as needed. The Prototype pattern typically involves a Prototype interface that defines a method for cloning objects, and concrete classes that implement this interface to provide specific cloning behavior. This approach promotes flexibility and efficiency in object creation, as it allows for the reuse of existing objects while still enabling customization.

&nbsp;
- Example : Imagine you have a complex object like a "Document" that contains various properties such as title, content, author, and formatting. Creating a new document from scratch can be time-consuming, especially if it requires setting up all the properties and configurations. With the Prototype pattern, you can create a new document by cloning an existing one and then modifying only the necessary properties, such as changing the title or content, while keeping the rest of the structure intact.

![alt text](image-5.png)


#### code example before prototype pattern (complex constructor)
```csharp
public class Document
{
    public string Title { get; set; }
    public string HeaderLogo { get; set; }
    public List<string> Styles { get; set; }

    public Document(string title, string logo, List<string> styles)
    {
        this.Title = title;
        this.HeaderLogo = logo;
        this.Styles = styles;
    }
}

// CLIENT CODE
// Every time we want a "Report", we have to know exactly how to build it.
// This is repetitive and error-prone.
var styles = new List<string> { "Modern", "Bold" };
var doc1 = new Document("Monthly Report", "company_logo.png", styles);
var doc2 = new Document("Weekly Report", "company_logo.png", styles);

Console.WriteLine($"Doc1: {doc1.Title}, Logo: {doc1.HeaderLogo}, Styles: {string.Join(", ", doc1.Styles)}");
Console.WriteLine($"Doc2: {doc2.Title}, Logo: {doc2.HeaderLogo}, Styles: {string.Join(", ", doc2.Styles)}");
```
- this code is not only repetitive but also tightly coupled to the specific way we create documents. If we want to change the structure of the Document class, we would have to update all the places where we create new Document instances.

![alt text](image-4.png)

##### code example after prototype pattern
```csharp
using System;
using System.Collections.Generic;

// 1. The Interface
public interface IDocument
{
    IDocument Clone();
    void PrintInfo();
}

// 2. The Concrete Prototype
public class Report : IDocument
{
    public string Title { get; set; }
    public string HeaderLogo { get; set; }
    public List<string> Styles { get; set; }

    public Report(string title, string logo)
    {
        // Expensive "Setup" logic
        this.Title = title;
        this.HeaderLogo = logo;
        this.Styles = new List<string> { "Modern", "Bold-Headers" };
        Console.WriteLine("--- Heavy Template Loaded from Disk ---");
    }

    // This is the "Magic" part
    public IDocument Clone()
    {
        // 1. Create a shallow copy (copies strings/ints)
        var clone = (Report)this.MemberwiseClone();
        
        // 2. Create a deep copy for the List (so clones don't share the same list memory)
        clone.Styles = new List<string>(this.Styles);
        
        return clone;
    }

    public void PrintInfo() => Console.WriteLine($"Report: {Title} | Styles: {string.Join(", ", Styles)}");
}

// 3. Client Usage
class Program
{
    static void Main()
    {
        // We create the "Master" template ONCE
        Report masterTemplate = new Report("Standard Template", "logo.png");

        // When we need new ones, we just Clone. 
        // No need to pass logos or re-load styles!
        Report userDoc1 = (Report)masterTemplate.Clone();
        userDoc1.Title = "January Sales";

        Report userDoc2 = (Report)masterTemplate.Clone();
        userDoc2.Title = "February Sales";
        userDoc2.Styles.Add("Dark-Mode"); // Only affects doc2!

        userDoc1.PrintInfo();
        userDoc2.PrintInfo();
    }
}
```





2. Use examples such as a template for creating email drafts or cloning of virtual
machines.

code example before prototype pattern (complex constructor)
```csharp
using System;
using System.Collections.Generic;

public class EmailDraft
{
    public string Subject { get; set; }
    public string Body { get; set; }
    public string Footer { get; set; }
    public string HeaderLogo { get; set; }

    public EmailDraft(string subject, string body, string logo, string footer)
    {
        // Every time 'new' is called, we are performing these assignments
        // and potentially heavy operations.
        this.Subject = subject;
        this.Body = body;
        this.HeaderLogo = logo;
        this.Footer = footer;
    }

    public void Send(string recipient)
    {
        Console.WriteLine($"Sending '{Subject}' to {recipient}...");
    }
}

class Program
{
    static void Main()
    {
        // --- DATA SETUP ---
        // These strings might normally come from a database or a file.
        string welcomeBody = "Hi [Name], welcome to our tech community!";
        string logoData = "base64_heavy_logo_data_5MB"; 
        string legalFooter = "© 2026 TechCorp | Privacy Policy | Unsubscribe";

        // --- THE PROBLEM AREA ---
        
        // Sending to Alice
        // We have to pass EVERY piece of data manually.
        var email1 = new EmailDraft("Welcome!", welcomeBody, logoData, legalFooter);
        email1.Send("Alice");

        // Sending to Bob
        // We have to repeat the entire process. If the logo changes or 
        // the footer updates, we have to find every place we called 'new EmailDraft'.
        var email2 = new EmailDraft("Welcome!", welcomeBody, logoData, legalFooter);
        email2.Send("Bob");

        // Sending a different type (Password Reset)
        // Now the client code is getting cluttered with different strings for different types.
        var email3 = new EmailDraft("Reset Your Password", "Click here...", logoData, legalFooter);
        email3.Send("Charlie");
    }
}


```

code example after prototype pattern
```csharp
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
    }
}
```


&nbsp;


3. Discuss the benefits of Prototype in reducing the overhead of creating complex objects
and promoting flexibility in object creation.

&nbsp;

- ANSWER : The Prototype pattern offers several benefits in reducing the overhead of creating complex objects and promoting flexibility in object creation. First, it allows for the creation of new objects without the need for a costly initialization process, as cloning an existing object is typically faster than creating a new one from scratch. This is particularly advantageous when dealing with objects that require significant resources or time to initialize. Second, the Prototype pattern promotes flexibility by enabling the creation of new objects based on existing ones, allowing for easy customization and variation without modifying the original prototype. This can lead to increased code reuse and a more efficient development process, as developers can create new instances by simply cloning and modifying existing prototypes rather than writing new code for each variation. Overall, the Prototype pattern helps to streamline object creation while maintaining flexibility and efficiency in software design.
