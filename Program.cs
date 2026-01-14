// See https://aka.ms/new-console-template for more information
using Assessment_EverestEngineering;

Console.WriteLine("Hello, World!");
 

Console.WriteLine("=== Courier Service Application ===");
Console.WriteLine();

Console.Write("Enter base delivery cost: ");
double baseCost = double.Parse(Console.ReadLine()!);

Console.Write("Enter number of packages: ");
int packageCount = int.Parse(Console.ReadLine()!);

var packages = new List<Package>();

Console.WriteLine();
Console.WriteLine("Enter package details");
Console.WriteLine("----------------------");

for (int i = 1; i <= packageCount; i++)
{
    Console.WriteLine($"Package {i}:");

    Console.Write("  Enter Package ID: ");
    string id = Console.ReadLine()!;

    Console.Write("  Enter Package Weight (kg): ");
    double weight = double.Parse(Console.ReadLine()!);

    Console.Write("  Enter Delivery Distance (km): ");
    double distance = double.Parse(Console.ReadLine()!);

    Console.Write("  Enter Offer Code (or NA): ");
    string offerCode = Console.ReadLine()!;

    packages.Add(new Package(id, weight, distance, offerCode));
    Console.WriteLine();
}

Console.WriteLine("Vehicle Details");
Console.WriteLine("----------------");

Console.Write("Enter number of vehicles: ");
int vehicleCount = int.Parse(Console.ReadLine()!);

Console.Write("Enter vehicle max speed (km/hr): ");
double speed = double.Parse(Console.ReadLine()!);

Console.Write("Enter vehicle max carriable weight (kg): ");
double maxWeight = double.Parse(Console.ReadLine()!);

var vehicles = Enumerable.Range(1, vehicleCount)
    .Select(_ => new Vehicle(speed, maxWeight))
    .ToList();

Console.WriteLine();
Console.WriteLine("Processing delivery cost and time...");
Console.WriteLine();

var calculator = new CostCalculator();
foreach (var pkg in packages)
{
    calculator.Calculate(pkg, baseCost);
}

var scheduler = new DeliveryScheduler();
scheduler.Schedule(packages, vehicles);

Console.WriteLine("=== Delivery Summary ===");
Console.WriteLine("PKG_ID   DISCOUNT   TOTAL_COST   DELIVERY_TIME");

foreach (var pkg in packages)
{
    Console.WriteLine(
        $"{pkg.Id,-7} {pkg.Discount,9:0} {pkg.TotalCost,12:0} {pkg.DeliveryTime,15:0.00}"
    );
}

Console.WriteLine();
Console.WriteLine("=== Completed Successfully ===");
