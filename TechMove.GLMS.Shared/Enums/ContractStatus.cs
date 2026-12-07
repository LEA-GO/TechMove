using System.Text.Json.Serialization;

namespace TechMove.GLMS.Shared.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ContractStatus
    {
        Draft = 0,
        Active = 1,
        Expired = 2,
        OnHold = 3
    }
}
