namespace Assessment_EverestEngineering;

internal class CostCalculator
{
    private readonly Dictionary<string, IOffer> _offers;

    public CostCalculator()
    {
        _offers = new IOffer[]
        {
            new Offer1(),
            new Offer2(),
            new Offer3()
        }.ToDictionary(o => o.Code);
    }

    public void Calculate(Package p, double baseCost)
    {
        double cost = baseCost + (p.Weight * 10) + (p.Distance * 5);
        double discount = 0;

        if (_offers.TryGetValue(p.OfferCode, out IOffer? value) &&
value.IsValid(p.Weight, p.Distance))
        {
            discount = cost * value.DiscountPercent;
        }

        p.Discount = discount;
        p.TotalCost = cost - discount;
    }
}
