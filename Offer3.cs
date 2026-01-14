namespace Assessment_EverestEngineering;

public class Offer3 : IOffer
{
    public string Code => "OFR003";
    public double DiscountPercent => 0.05;
    public bool IsValid(double w, double d) => w >= 10 && w <= 150 && d >= 50 && d <= 250;
}