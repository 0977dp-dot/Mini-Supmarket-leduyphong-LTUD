using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

[Table("Customers")]
public class Customer
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống!")]
    [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
    [Column(TypeName = "varchar(15)")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
    public string? Address { get; set; }

    [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải từ 0 đến 1.000.000!")]
    public int RewardPoints { get; set; }

    [StringLength(50, ErrorMessage = "Hạng thành viên không được vượt quá 50 ký tự!")]
    public string MembershipRank { get; set; } = "Chuẩn";
}
