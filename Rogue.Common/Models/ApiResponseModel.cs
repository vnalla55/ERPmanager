using Newtonsoft.Json;
using System.Net;

namespace Rogue.Common.Models
{
    public class ApiResponseModel
    {
        public ApiResponseModel()
        {
            Code = (int)HttpStatusCode.OK;
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public dynamic Data { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int Code { get; set; }
    }
}
