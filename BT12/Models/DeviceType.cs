using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class DeviceType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Tên { get; set; }

        [StringLength(500)]
        public string MôTả { get; set; }

        public ICollection<Device> ThiếtBị { get; set; }
    }
}