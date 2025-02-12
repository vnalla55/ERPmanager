namespace Rogue.Common.Models
{
    public class ResetPasswordViewModel
    {
        public string NewPassword { get; set; }

        public string ConfirmPassword { get; set; }
        public bool IsChangePassword { get; set; }
        public string EncryptString { get; set; } //TOKEN Sended In Link That Need to Pass

    }
}
