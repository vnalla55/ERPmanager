using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class QuickBooksTokenResponse
    {
        [JsonProperty("x_refresh_token_expires_in")]
        public int RefreshTokenExpiresIn { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }
}
