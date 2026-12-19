using CateringSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Data;

/// <summary>
/// Deterministic lookup seed data applied via EF Core HasData migrations.
/// </summary>
public static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Starters" },
            new Category { CategoryId = 2, CategoryName = "Main Course" },
            new Category { CategoryId = 3, CategoryName = "Breads & Rice" },
            new Category { CategoryId = 4, CategoryName = "Desserts" },
            new Category { CategoryId = 5, CategoryName = "Beverages" }
        );

        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem
            {
                MenuItemId = 1,
                CategoryId = 1,
                ItemName = "Paneer Tikka",
                Description = "Char-grilled cottage cheese cubes marinated in spiced yogurt, bell peppers, and aromatic herbs.",
                Price = 180.00m,
                ImagePath = "/images/menu/paneer-tikka.jpg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 2,
                CategoryId = 1,
                ItemName = "Veg Spring Rolls",
                Description = "Crisp golden pastry rolls stuffed with julienned garden vegetables and toasted sesame.",
                Price = 140.00m,
                ImagePath = "/images/menu/spring-rolls.svg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 3,
                CategoryId = 2,
                ItemName = "Dal Makhani",
                Description = "Whole black lentils slow-simmered overnight with tomatoes, butter, and velvety cream.",
                Price = 210.00m,
                ImagePath = "/images/menu/dal-makhani.jpg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 4,
                CategoryId = 2,
                ItemName = "Shahi Paneer",
                Description = "Soft paneer medallions simmered in a rich cashew, saffron, and cardamom tomato gravy.",
                Price = 260.00m,
                ImagePath = "/images/menu/shahi-paneer.svg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 5,
                CategoryId = 2,
                ItemName = "Mix Veg Curry",
                Description = "Seasonal farm-fresh vegetables tossed in a homestyle roasted onion and coriander masala.",
                Price = 190.00m,
                ImagePath = "/images/menu/mix-veg.svg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 6,
                CategoryId = 3,
                ItemName = "Butter Naan",
                Description = "Hand-stretched tandoor-baked flatbread brushed generously with clarified butter.",
                Price = 45.00m,
                ImagePath = "/images/menu/butter-naan.svg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 7,
                CategoryId = 3,
                ItemName = "Veg Biryani",
                Description = "Long-grain aged basmati rice layered with spiced vegetables, mint, and saffron steam.",
                Price = 230.00m,
                ImagePath = "/images/menu/veg-biryani.jpg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 8,
                CategoryId = 4,
                ItemName = "Gulab Jamun",
                Description = "Warm milk-solid dumplings steeped in rose and green-cardamom sugar syrup.",
                Price = 80.00m,
                ImagePath = "/images/menu/gulab-jamun.jpg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 9,
                CategoryId = 4,
                ItemName = "Rasmalai",
                Description = "Delicate chhena patties soaked in chilled saffron milk garnished with pistachios.",
                Price = 110.00m,
                ImagePath = "/images/menu/rasmalai.svg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 10,
                CategoryId = 5,
                ItemName = "Masala Chai",
                Description = "Freshly brewed Assam tea infused with crushed ginger, cardamom, and whole spices.",
                Price = 30.00m,
                ImagePath = "/images/menu/masala-chai.svg",
                IsAvailable = true
            },
            new MenuItem
            {
                MenuItemId = 11,
                CategoryId = 5,
                ItemName = "Sweet Lassi",
                Description = "Traditional churned yogurt cooler finished with rose water and toasted almond slivers.",
                Price = 70.00m,
                ImagePath = "/images/menu/sweet-lassi.svg",
                IsAvailable = true
            }
        );

        modelBuilder.Entity<Package>().HasData(
            new Package
            {
                PackageId = 1,
                PackageName = "Silver",
                Description = "2 Starters, 2 Main Course Dishes, 1 Dal Preparation, Assorted Breads & Jeera Rice, 1 Dessert, Welcome Beverage, Buffet Setup & Service Staff",
                Price = 450.00m,
                MinGuests = 50,
                MaxGuests = 150,
                IsActive = true
            },
            new Package
            {
                PackageId = 2,
                PackageName = "Gold",
                Description = "4 Starters, 3 Main Course Dishes, Dal Makhani, Assorted Tandoori Breads, Veg Biryani & Pulao, 2 Desserts, 2 Welcome Beverages, 1 Live Chaat Counter, Uniformed Service Team",
                Price = 750.00m,
                MinGuests = 100,
                MaxGuests = 300,
                IsActive = true
            },
            new Package
            {
                PackageId = 3,
                PackageName = "Platinum",
                Description = "6 Artisanal Starters, 4 Signature Main Course Dishes, Dal Makhani & Kadhi, Full Bread & Dum Biryani Bar, 3 Royal Desserts, Mocktail & Masala Chai Bar, 3 Live Counters, Dedicated Event Supervisor & Full Table Service",
                Price = 1200.00m,
                MinGuests = 200,
                MaxGuests = 1000,
                IsActive = true
            }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                ServiceId = 1,
                ServiceName = "Wedding catering",
                Description = "Grand multi-course wedding banquets, sangeet dinners, and reception hospitality crafted with royal presentation.",
                ImagePath = "/images/services/wedding-catering.jpg",
                IsActive = true
            },
            new Service
            {
                ServiceId = 2,
                ServiceName = "Corporate events",
                Description = "Punctual, refined buffet and boxed-meal catering for conferences, annual galas, and executive offsites.",
                ImagePath = "/images/services/corporate-events.jpg",
                IsActive = true
            },
            new Service
            {
                ServiceId = 3,
                ServiceName = "Birthday and house parties",
                Description = "Warm, customizable menus for milestone birthdays, anniversaries, and intimate home celebrations.",
                ImagePath = "/images/services/house-parties.jpg",
                IsActive = true
            },
            new Service
            {
                ServiceId = 4,
                ServiceName = "Live counters",
                Description = "Interactive chef-manned chaat, tandoor, dosa, and dessert stations prepared fresh for your guests.",
                ImagePath = "/images/services/live-counters.jpg",
                IsActive = true
            }
        );
    }
}
