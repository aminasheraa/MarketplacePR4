using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketplacePR4
{
    public class TempProductDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public int StockQuantity { get; set; }
        public int PackageCount { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class TempCategoryDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public class TempReviewDTO
    {
        public int ID { get; set; }
        public DateTime Date { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public string UserName { get; set; }
    }

    public static class Session
    {
        public static string Token { get; set; } = "temp-token";
        public static string Name { get; set; } = "Тестовый Пользователь";
        public static string Login { get; set; } = "test";
        public static string Role { get; set; } = "Пользователь";

        public static bool IsLoggedIn => true;   // временно: всегда «вошёл»
        public static bool IsAdmin => false;
    }
}