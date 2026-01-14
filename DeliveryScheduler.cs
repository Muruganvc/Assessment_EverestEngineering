namespace Assessment_EverestEngineering;

internal class DeliveryScheduler
{
    public void Schedule(List<Package> packages, List<Vehicle> vehicles)
    {
        var remaining = new List<Package>(packages);

        while (remaining.Any())
        {
            var vehicle = vehicles.OrderBy(v => v.AvailableAt).First();

            var shipment = remaining
                .OrderByDescending(p => p.Weight)
                .Aggregate(new List<Package>(), (list, p) =>
                {
                    if (list.Sum(x => x.Weight) + p.Weight <= vehicle.MaxWeight)
                        list.Add(p);
                    return list;
                });

            if (!shipment.Any()) break;

            remaining.RemoveAll(p => shipment.Contains(p));

            double maxDistance = shipment.Max(p => p.Distance);
            double tripTime = maxDistance / vehicle.Speed;

            foreach (var p in shipment)
                p.DeliveryTime = vehicle.AvailableAt + (p.Distance / vehicle.Speed);

            vehicle.AvailableAt += tripTime * 2;
        }
    }
}
