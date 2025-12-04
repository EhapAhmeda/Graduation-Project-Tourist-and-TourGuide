using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tourism.Models;
using Tourism.Models.Relations;
using Tourism.ViewModel;

namespace Tourism.IRepository
{
    public interface ITouristRepository
    {
        // ---------- Tourist lookups ----------
        Tourist GetByEmail(string email);
        Task<Tourist?> GetTouristByEmailAsync(string email);

        // ---------- Earnings / analytics ----------
        double TotalEearningsRestaurants();
        double TotalEearningsProducts();
        double TotalEearningsHotels();
        double TotalEearningsTrips();

        decimal MonthlyEarningsProducts(int month, int merchantId);
        int GetSumAmountProducts(int days, int merchantId);
        double GetSumPriceProducts(int days, int merchantId);

        // ---------- Cart (sync + async where available) ----------
        bool AddToCart(int productId, int touristId);
        Task<bool> AddToCartAsync(int productId, int touristId);

        Task<TouristCart?> GetCartItemAsync(int touristId, int tripId);
        Task<TouristCart?> GetCartItemByIdAsync(int cartItemId);
        Task<List<TouristCart>> GetCartAsync(int touristId);
        Task<IEnumerable<TouristCart>> GetCartItemsWithTripAsync(string userId);
        Task AddCartItemAsync(TouristCart item);
        Task UpdateCartItemAsync(TouristCart item);
        Task SaveCartAsync(int touristId, List<TouristCart> items);
        Task<int> GetCartCountAsync(int touristId);
        Task<(int quantity, decimal cartTotal)> ChangeCartQuantityAsync(int touristId, int tripId, int delta);
        Task<decimal> GetCartTotalAsync(int touristId);
        Task ClearCartAsync(int touristId);
        Task RemoveCartItemAsync(TouristCart cartItem);
        Task RemoveCartItemsAsync(IEnumerable<TouristCart> items);
        void RemoveFromCart(int productId, int touristId);

        // ---------- Purchase / Transaction operations ----------
        Task TransactionAsync(CreditCard cardFromRequest, decimal money, string operation, int id);
        void transaction(CreditCard cardFromRequest, decimal money, string operation, int id);

        Task BuyProductAsync(int touristId, bool buyCredit, CreditCard? cc, ProductViewModel product);
        void BuyProduct(int touristId, bool buyCredit, CreditCard? cc, ProductViewModel product);

        // ---------- Booking ----------
        Task AddBookingAsync(PaymentTripBooking booking);

        // ---------- Credit Card ----------
        Task<CreditCard?> GetCreditCardAsync(string number, string cvv, string holder, string expiry);
        Task UpdateCreditCardAsync(CreditCard card);
        CreditCard GetByCardNumber(string cardNumber);
        Task<CreditCard> GetByCardNumberAsync(string cardNumber);

        // ---------- Transactions support ----------
        bool SupportsTransactions { get; }
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();

        // ---------- Misc / utilities ----------
        Task SaveChangesAsync();
        Task SaveAsync();

        // ---------- New helpers ----------
        Task CreditTourGuideAsync(int tourGuideId, decimal amount);
    }
}
