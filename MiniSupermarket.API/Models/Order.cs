using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

[Table("Orders")]
public class Order
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OrderId { get; set; }

    [Required, StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string OrderCode { get; set; } = string.Empty;

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [Required, StringLength(50)]
    public string CashierUsername { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public int TotalItems { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal FinalAmount { get; set; }

    public int RewardPoints { get; set; }
    public Customer? Customer { get; set; }

    [JsonIgnore]
    public ICollection<OrderDetail> OrderDetails { get; } = new List<OrderDetail>();
}
