using System;
using System.Collections.Generic;

namespace DocumentSystem
{
    // 1. The Prototype Interface
    // This allows us to treat different types of documents uniformly.
    public interface IDocument
    {
        IDocument Clone();
        void DisplayInfo();
    }

    // 2. The Concrete Prototype
    public class Document : IDocument
    {
        public string Title { get; set; }
        public string HeaderLogo { get; set; }
        public List<string> Styles { get; set; }

        public Document(string title, string logo, List<string> styles)
        {
            // Constructor used for the initial "Master" setup
            this.Title = title;
            this.HeaderLogo = logo;
            this.Styles = styles;
        }

        // The Magic: Cloning logic
        public IDocument Clone()
        {
            // MemberwiseClone creates a "Shallow Copy" (copies the strings)
            Document clone = (Document)this.MemberwiseClone();

            // DEEP COPY: We create a brand new list and copy the items over.
            // This ensures each clone has its own independent style list.
            clone.Styles = new List<string>(this.Styles);

            return clone;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title} | Logo: {HeaderLogo} | Styles: {string.Join(", ", Styles)}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // STEP 1: Setup a "Master Template"
            // This happens once (e.g., when the app starts)
            var initialStyles = new List<string> { "Modern", "Bold" };
            Document reportMaster = new Document("Standard Report", "company_logo.png", initialStyles);

            // STEP 2: Use the Prototype to create new documents
            // We don't need to know the logo or initial styles anymore!
            
            // Create the Monthly Report
            Document doc1 = (Document)reportMaster.Clone();
            doc1.Title = "Monthly Report";

            // Create the Weekly Report
            Document doc2 = (Document)reportMaster.Clone();
            doc2.Title = "Weekly Report";
            
            // Now, adding a style to doc2 DOES NOT affect doc1
            doc2.Styles.Add("Dark-Mode");

            // Display Results
            Console.WriteLine("Each document is now independent thanks to Deep Cloning:");
            doc1.DisplayInfo();
            doc2.DisplayInfo();
        }
    }
}