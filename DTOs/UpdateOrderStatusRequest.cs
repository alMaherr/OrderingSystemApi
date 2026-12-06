using System.ComponentModel.DataAnnotations;

namespace OrderingSystemApi.DTOs;

public class UpdateOrderStatusRequest
{
    [Required]
    [RegularExpression("^(Pending|Preparing|Completed)$")]
    public string Status { get; set; } = string.Empty;
}