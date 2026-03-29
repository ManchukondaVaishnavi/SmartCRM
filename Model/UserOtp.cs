using System.ComponentModel.DataAnnotations;
namespace SmartCRM.Api.Models
{
	public class UserOtp
	{
		[Key]
		public int OtpId { get; set; }
		public string Email { get; set; }
		public string OtpCode { get; set; } = null!;
		public DateTime Expiry { get; set; }
		public bool IsUsed { get; set; } = false;
	}
}