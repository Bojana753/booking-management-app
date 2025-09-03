using BookingApp.Resources.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BookingApp.Data
{
    public class ReviewRepository
    {
        private readonly string _filePath;

        public ReviewRepository(string filePath = "reviews.json")
        {
            _filePath = filePath;

          
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

       
        public List<Review> GetAllReviews()
        {
            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
            }
            catch
            {
                return new List<Review>();
            }
        }

     
        public void AddReview(Review review)
        {
            var reviews = GetAllReviews();
            reviews.Add(review);
            SaveReviewsToFile(reviews);
        }

  
        public void DeleteReview(Review review)
        {
            var reviews = GetAllReviews();
            reviews.Remove(review);
            SaveReviewsToFile(reviews);
        }

       
        private void SaveReviewsToFile(List<Review> reviews)
        {
            string json = JsonSerializer.Serialize(reviews, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

     
        public List<Review> GetReviewsByTour(string tourName)
        {
            var reviews = GetAllReviews();
            return reviews.FindAll(r => r.TourName.Equals(tourName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
