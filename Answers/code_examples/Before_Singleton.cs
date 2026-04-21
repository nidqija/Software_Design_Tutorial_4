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