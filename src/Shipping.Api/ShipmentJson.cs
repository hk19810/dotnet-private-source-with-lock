using Newtonsoft.Json;

namespace Shipping.Api;

public static class ShipmentJson
{
    public static string Write(object shipment) => JsonConvert.SerializeObject(shipment);

    public static T? Read<T>(string json) => JsonConvert.DeserializeObject<T>(json);
}
