using System.ComponentModel.DataAnnotations;

namespace ShinomontazhProfi.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required] public string Client { get; set; }
        [Required] public string Phone { get; set; }
        [Required] public string Car { get; set; }
        public string Services { get; set; }
        public string Products { get; set; }
        public string Master { get; set; }
        public decimal Sum { get; set; }
        public DateTime Date { get; set; }
    }
}
