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