namespace Rogue.Common.Models
{
    public class LoginSuccessResponse
    {
        public string Token { get; set; }

        public ApiResponseModel UserRepoApiResponseModel { get; set; }
    }
}
