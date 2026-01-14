namespace Assessment_EverestEngineering;

internal class Package(string id, double weight, double distance, string offer)
{
    public string Id { get; } = id;
    public double Weight { get; } = weight;
    public double Distance { get; } = distance;
    public string OfferCode { get; } = offer;

    public double Discount { get; set; }
    public double TotalCost { get; set; }
    public double DeliveryTime { get; set; }
}
