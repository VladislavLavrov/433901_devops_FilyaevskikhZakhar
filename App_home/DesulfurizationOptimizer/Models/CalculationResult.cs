namespace DesulfurizationOptimizer.Models;

public class CalculationResult
{
    public CalculationInput Input { get; set; } = new();
    public double SulfurRemovedKg { get; set; }
    public double RemovalEfficiencyPercent { get; set; }
    public double ReagentRequiredKg { get; set; }
    public double ReagentPerTonneKg { get; set; }
    public double FinalSulfurMassKg { get; set; }
    public string Assessment { get; set; } = "";
    public bool SavedToDatabase { get; set; }
}
