namespace Assessment_EverestEngineering;

internal class Vehicle(double speed, double maxWeight)
{
    public double Speed { get; } = speed;
    public double MaxWeight { get; } = maxWeight;
    public double AvailableAt { get; set; } = 0;
}
