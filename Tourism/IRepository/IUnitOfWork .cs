using Tourism.Models.Relations;
using Tourism.Models;
using Microsoft.EntityFrameworkCore;
using Tourism.ViewModel;
using System.Threading.Tasks;

namespace Tourism.IRepository
{
    public interface IUnitOfWork
    {
        IRepository<Tourist> Tourists { get; }
        IRepository<Merchant> Merchants { get; }
        IRepository<Hotel> Hotels { get; }
        IRepository<TourGuide> TourGuides { get; }
        IRepository<Restaurant> Restaurants { get; }
        IRepository<Product> Products { get; }
        IRepository<Trip> Trips { get; }
        IRepository<Meal> Meals { get; }
        IRepository<Table> Tables { get; }
        IRepository<Room> Rooms { get; }
        IRepository<ServiceRequest> ServiceRequests { get; }
        IRepository<VerificationRequest> VerificationRequests { get; }
        IRepository<InboxMsg> InboxMessages { get; }
        IRepository<Image> Images { get; }

        IRepository<hotelImage> HotelImages { get; }
        IRepository<CartProduct> Cart { get; }
        IRepository<FavouriteProduct>? Favourites { get; }
        IRepository<TouristRestaurant> TouristRestaurants { get; }
        IRepository<TouristRoom> TouristRooms { get; }
        IRepository<CreditCard> CreditCards { get; }

        Task<int> SaveAsync();

        CreditCard GetCC(CreditCard cc);
        Task<CreditCard> GetCCByCardNumberAsync(string cardNumber);
        CreditCard GetCCByCardNumber(string cardNumber);

        void AttachCreditCardAsUnchanged(CreditCard cc);
        void SetCreditCardStateToUnchanged(CreditCard cc);
    }
}
