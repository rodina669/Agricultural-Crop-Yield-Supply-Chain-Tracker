
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CropManagement.DAL.Entities
{
    public class Distribution : AdminConfiguration
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.01, 100000000, ErrorMessage = "Quantity must be greater than zero")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        [MaxLength(40)]
        public string ImageName { get; set; } = "truck.jpg";

        [ForeignKey("HarvestRecord")]
        public int HarvestRecordId { get; set; }

        public HarvestRecord HarvestRecord { get; set; } = null!;

        [ForeignKey("Distributor")]
        public int DistributorId { get; set; }

        public Distributor Distributor { get; set; } = null!;

    }
}
