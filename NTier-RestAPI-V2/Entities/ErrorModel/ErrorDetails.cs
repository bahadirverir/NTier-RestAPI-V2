using System.Text.Json;
using System.Text.Json.Serialization;

namespace Entities.ErrorModel 
{ 
    public class ErrorDetails
    {
        [JsonPropertyName("StatusCode")]
        public int StatusCode { get; set; }

        [JsonPropertyName("Message")]
        public object? Message { get; set; }
        
        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
