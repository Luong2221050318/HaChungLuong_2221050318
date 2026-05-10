using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Tên { get; set; }

        [StringLength(200)]
        public string ĐịaChỉ { get; set; }

        [Phone]
        public string ĐiệnThoại { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public ICollection<ImportSlip> PhiếuNhập { get; set; }
    }
}