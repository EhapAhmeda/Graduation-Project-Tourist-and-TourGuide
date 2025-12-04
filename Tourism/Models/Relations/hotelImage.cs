
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Tourism.Models.Relations
{
    public class hotelImage
    {
        [Key]
        public int id { get; set; }
        [Required]
        public byte[] imageData { get; set; }
        public int serviceId { get; set; }
        public string serviceType { get; set; }
        [ForeignKey("Restaurant")]
        public int? restaurantId { get; set; }
        public Restaurant? Restaurant { get; set; }

    }
}
