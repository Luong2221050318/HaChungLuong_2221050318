using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class ImportSlip
    {
        public int Id { get; set; }

        [Required]
        public DateTime NgàyNhập { get; set; }

        public int NhàCungCấpId { get; set; }
        public Supplier NhàCungCấp { get; set; }

        [StringLength(500)]
        public string GhiChú { get; set; }

        public ICollection<ImportSlipDetail> ChiTiếtPhiếuNhập { get; set; }
    }
}