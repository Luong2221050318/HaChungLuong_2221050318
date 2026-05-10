using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models
{
    public class Device
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Tên { get; set; }

        [StringLength(500)]
        public string MôTả { get; set; }

        public int LoạiThiếtBịId { get; set; }
        public DeviceType LoạiThiếtBị { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Giá { get; set; }

        public int SốLượngTồn { get; set; }

        public ICollection<ImportSlipDetail> ChiTiếtPhiếuNhập { get; set; }
        public ICollection<ExportSlipDetail> ChiTiếtPhiếuXuất { get; set; }
    }
}