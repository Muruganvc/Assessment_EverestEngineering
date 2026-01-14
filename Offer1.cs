namespace Assessment_EverestEngineering;

public class Offer1 : IOffer
{
    public string Code => "OFR001";
    public double DiscountPercent => 0.10;
    public bool IsValid(double w, double d) => w >= 70 && w <= 200 && d < 200;
}