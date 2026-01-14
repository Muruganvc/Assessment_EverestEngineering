namespace Assessment_EverestEngineering;

public interface IOffer
{
    string Code { get; }
    bool IsValid(double weight, double distance);
    double DiscountPercent { get; }
}