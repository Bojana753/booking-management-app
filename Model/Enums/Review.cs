using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Documents;

namespace BookingApp.Resources.Data
{
    public class Review
    {
        public string TourName { get; set; }
        public string UserName { get; set; }
        public string Date { get; set; }
        public string Text { get; set; }

        public int Knowledge { get; set; }
        public int LanguageRating { get; set; }
        public int Experience { get; set; }

        public List<string> Images { get; set; } = new List<string>();

        public override string ToString()
        {
            return $"[{Date}] {UserName} on {TourName} - Knowledge: {Knowledge}, Language: {LanguageRating}, Experience: {Experience}: {Text}";
        }
    }
}
