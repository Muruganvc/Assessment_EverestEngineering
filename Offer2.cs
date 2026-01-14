namespace Assessment_EverestEngineering;

public class Offer2 : IOffer
{
    public string Code => "OFR002";
    public double DiscountPercent => 0.07;
    public bool IsValid(double w, double d) => w >= 100 && w <= 250 && d >= 50 && d <= 150;
}
