using Microsoft.EntityFrameworkCore;
using ProductReview.Models;

namespace ProductReview.Data;

// Sample data inserted when the database is created (HasData).
// Do not change this data: your results are checked against it.
//
// Summary of the sample reviews (average rating / number of reviews):
//   1 Wireless Mouse              4.33 / 3
//   2 Mechanical Keyboard         4.75 / 4
//   3 USB-C Hub                   2.50 / 2
//   4 Noise-Cancelling Headphones 4.67 / 3
//   5 27-inch Monitor             3.50 / 2
//   6 Laptop Stand                4.00 / 1
//   7 1080p Webcam                2.00 / 3
//   8 Desk Lamp, 9 Portable SSD 1TB, 10 Office Chair: no reviews
public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Wireless Mouse", Category = "Electronics", Price = 249.90m, Description = "Compact wireless mouse with a USB receiver." },
            new Product { Id = 2, Name = "Mechanical Keyboard", Category = "Electronics", Price = 1299.00m, Description = "Full-size keyboard with brown switches." },
            new Product { Id = 3, Name = "USB-C Hub", Category = "Accessories", Price = 549.50m, Description = "7-in-1 hub with HDMI, USB-A and card reader." },
            new Product { Id = 4, Name = "Noise-Cancelling Headphones", Category = "Audio", Price = 2899.00m, Description = "Over-ear Bluetooth headphones with active noise cancelling." },
            new Product { Id = 5, Name = "27-inch Monitor", Category = "Electronics", Price = 6499.00m, Description = "27-inch QHD IPS monitor." },
            new Product { Id = 6, Name = "Laptop Stand", Category = "Accessories", Price = 399.00m, Description = "Adjustable aluminium laptop stand." },
            new Product { Id = 7, Name = "1080p Webcam", Category = "Electronics", Price = 899.00m, Description = "Full HD webcam with a built-in microphone." },
            new Product { Id = 8, Name = "Desk Lamp", Category = "Home Office", Price = 329.00m, Description = "LED desk lamp with three brightness levels." },
            new Product { Id = 9, Name = "Portable SSD 1TB", Category = "Storage", Price = 2199.00m, Description = "USB-C portable solid-state drive." },
            new Product { Id = 10, Name = "Office Chair", Category = "Home Office", Price = 4599.00m, Description = "Ergonomic office chair with lumbar support." }
        );

        // Products 8, 9 and 10 have no reviews on purpose.
        modelBuilder.Entity<Review>().HasData(
            new Review { Id = 1, ProductId = 1, VisitorName = "Ayşe", Rating = 5, Text = "Light and responsive. The battery lasts for weeks.", CreatedAt = new DateTime(2026, 10, 3, 14, 20, 0) },
            new Review { Id = 2, ProductId = 1, VisitorName = "Mehmet", Rating = 4, Text = "Works well, but the scroll wheel is a bit loud.", CreatedAt = new DateTime(2026, 10, 7, 9, 5, 0) },
            new Review { Id = 3, ProductId = 1, VisitorName = "Can", Rating = 4, Text = "Good value for the price.", CreatedAt = new DateTime(2026, 10, 15, 18, 40, 0) },

            new Review { Id = 4, ProductId = 2, VisitorName = "Zeynep", Rating = 5, Text = "Great typing feel. I use it every day for coding.", CreatedAt = new DateTime(2026, 9, 28, 11, 0, 0) },
            new Review { Id = 5, ProductId = 2, VisitorName = "Emre", Rating = 5, Text = "Solid build quality.", CreatedAt = new DateTime(2026, 10, 2, 16, 30, 0) },
            new Review { Id = 6, ProductId = 2, VisitorName = "Elif", Rating = 4, Text = "Nice keyboard, a little noisy for the office.", CreatedAt = new DateTime(2026, 10, 11, 10, 15, 0) },
            new Review { Id = 7, ProductId = 2, VisitorName = "Burak", Rating = 5, Text = "Best keyboard I have owned.", CreatedAt = new DateTime(2026, 10, 20, 21, 45, 0) },

            new Review { Id = 8, ProductId = 3, VisitorName = "Deniz", Rating = 3, Text = "Does the job, but it gets warm.", CreatedAt = new DateTime(2026, 10, 1, 13, 10, 0) },
            new Review { Id = 9, ProductId = 3, VisitorName = "Selin", Rating = 2, Text = "The HDMI port stopped working after a month.", CreatedAt = new DateTime(2026, 10, 18, 8, 50, 0) },

            new Review { Id = 10, ProductId = 4, VisitorName = "Ali", Rating = 5, Text = "Noise cancelling is excellent on the bus.", CreatedAt = new DateTime(2026, 9, 25, 19, 0, 0) },
            new Review { Id = 11, ProductId = 4, VisitorName = "Merve", Rating = 4, Text = "Comfortable, but the case is bulky.", CreatedAt = new DateTime(2026, 10, 9, 12, 25, 0) },
            new Review { Id = 12, ProductId = 4, VisitorName = "Kerem", Rating = 5, Text = "Clear sound and long battery life.", CreatedAt = new DateTime(2026, 10, 22, 17, 35, 0) },

            new Review { Id = 13, ProductId = 5, VisitorName = "Ece", Rating = 4, Text = "Sharp picture and good colours.", CreatedAt = new DateTime(2026, 10, 5, 15, 0, 0) },
            new Review { Id = 14, ProductId = 5, VisitorName = "Onur", Rating = 3, Text = "The stand does not adjust in height.", CreatedAt = new DateTime(2026, 10, 14, 20, 10, 0) },

            new Review { Id = 15, ProductId = 6, VisitorName = "Cem", Rating = 4, Text = "Sturdy and easy to carry.", CreatedAt = new DateTime(2026, 10, 12, 9, 30, 0) },

            new Review { Id = 16, ProductId = 7, VisitorName = "Gizem", Rating = 2, Text = "The image is grainy in low light.", CreatedAt = new DateTime(2026, 10, 4, 22, 0, 0) },
            new Review { Id = 17, ProductId = 7, VisitorName = "Hakan", Rating = 3, Text = "Okay for video calls.", CreatedAt = new DateTime(2026, 10, 16, 14, 45, 0) },
            new Review { Id = 18, ProductId = 7, VisitorName = "Derya", Rating = 1, Text = "The microphone picks up a lot of noise.", CreatedAt = new DateTime(2026, 10, 24, 11, 20, 0) }
        );
    }
}
