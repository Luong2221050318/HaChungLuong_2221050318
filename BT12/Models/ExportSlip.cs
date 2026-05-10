using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class ExportSlip
    {
        public int Id { get; set; }

        [Required]
        public DateTime NgàyXuất { get; set; }

        [StringLength(100)]
        public string TênKháchHàng { get; set; }

        [StringLength(500)]
        public string GhiChú { get; set; }

        public ICollection<ExportSlipDetail> ChiTiếtPhiếuXuất { get; set; }
    }
}