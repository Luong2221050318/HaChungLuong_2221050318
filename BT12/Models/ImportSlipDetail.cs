using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models
{
    public class ImportSlipDetail
    {
        public int Id { get; set; }

        public int PhiếuNhậpId { get; set; }
        public ImportSlip PhiếuNhập { get; set; }

        public int ThiếtBịId { get; set; }
        public Device ThiếtBị { get; set; }

        public int SốLượng { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ĐơnGiá { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThànhTiền => SốLượng * ĐơnGiá;
    }
}