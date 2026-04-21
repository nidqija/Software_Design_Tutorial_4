    using System;
using System.Collections.Generic;

namespace DocumentSystem
{
    // 1. The Product Class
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

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title} | Logo: {HeaderLogo} | Styles: {string.Join(", ", Styles)}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- DATA SETUP ---
            // These would typically be loaded from a database or config file.
            string companyLogo = "company_logo.png";
            var defaultStyles = new List<string> { "Modern", "Bold" };

            // --- THE PROBLEM: MANUAL RECREATION ---

            // Creating the Monthly Report
            // We have to pass the logo and styles manually every single time.
            var doc1 = new Document("Monthly Report", companyLogo, defaultStyles);
            
            // Creating the Weekly Report
            var doc2 = new Document("Weekly Report", companyLogo, defaultStyles);


            var doc3 = new Document("Annual Report", companyLogo, defaultStyles);  

            // RISK: Because we passed the SAME list reference to both,
            // adding a style to doc2 will also change doc1!
            doc2.Styles.Add("Dark-Mode");
            doc3.Styles.Add("Classic");

            // Display Results
            Console.WriteLine("Notice how Doc1 accidentally got 'Dark-Mode' because they share the same list reference:");
            doc1.DisplayInfo();
            doc2.DisplayInfo();
            doc3.DisplayInfo();
        }
    }
}