using DesulfurizationOptimizer.Models;

namespace DesulfurizationOptimizer.Services;

/// <summary>
/// Simplified educational material-balance model. Coefficients are assumptions
/// for demonstrating the software workflow, not an industrial process model.
/// </summary>
public static class DesulfurizationCalculator
{
    public static CalculationResult Calculate(CalculationInput input)
    {
        if (input.TargetSulfurPercent >= input.InitialSulfurPercent)
            throw new ArgumentException("Целевое содержание серы должно быть меньше начального.");

        // 1 t = 1000 kg; sulfur percentage is converted to a mass fraction.
        var ironMassKg = input.IronMassTonnes * 1000.0;
        var sulfurRemovedKg = ironMassKg * (input.InitialSulfurPercent - input.TargetSulfurPercent) / 100.0;
        var removalEfficiency = (input.InitialSulfurPercent - input.TargetSulfurPercent)
                                / input.InitialSulfurPercent * 100.0;
        var purity = input.ReagentPurityPercent / 100.0;
        var utilization = input.ReagentUtilizationPercent / 100.0;
        var reagentKg = sulfurRemovedKg * input.ReagentFactor / (purity * utilization);
        var finalSulfurMassKg = ironMassKg * input.TargetSulfurPercent / 100.0;

        var assessment = removalEfficiency >= 70
            ? "Высокая степень удаления серы по заданным исходным данным."
            : removalEfficiency >= 40
                ? "Средняя степень удаления серы. Проверьте целевой показатель и параметры процесса."
                : "Низкая степень удаления серы. Требуется пересмотр целевого содержания серы.";

        return new CalculationResult
        {
            Input = input,
            SulfurRemovedKg = sulfurRemovedKg,
            RemovalEfficiencyPercent = removalEfficiency,
            ReagentRequiredKg = reagentKg,
            ReagentPerTonneKg = reagentKg / input.IronMassTonnes,
            FinalSulfurMassKg = finalSulfurMassKg,
            Assessment = assessment
        };
    }
}
