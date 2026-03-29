namespace SmartCRM.Api.DtoModels
{
	public class VerifyOtpDto
	{
		public string Email { get; set; } = string.Empty;
		public string Otp { get; set; } = null!;
	}
}