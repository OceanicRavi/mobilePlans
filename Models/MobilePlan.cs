namespace TwoDegrees.MobilePlans.API.Models;

public class MobilePlan
{
    public int Id { get; set; }
    public string Name { get; set; }

    public decimal Price { get; set; }

    public int DataInGB { get; set; }

    public int Minutes { get; set; }

    public bool IsUnlimited { get; set; }

}