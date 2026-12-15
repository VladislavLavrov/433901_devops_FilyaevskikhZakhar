namespace DesulfurizationOptimizer.Models;

public class CalculationRecord
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public double IronMassTonnes { get; set; }
    public double InitialSulfurPercent { get; set; }
    public double TargetSulfurPercent { get; set; }
    public double TemperatureCelsius { get; set; }
    public double SulfurRemovedKg { get; set; }
    public double ReagentRequiredKg { get; set; }
    public double RemovalEfficiencyPercent { get; set; }
}
