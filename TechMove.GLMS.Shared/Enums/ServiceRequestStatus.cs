using System.Text.Json.Serialization;

namespace TechMove.GLMS.Shared.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ServiceRequestStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Completed = 3
    }
}
