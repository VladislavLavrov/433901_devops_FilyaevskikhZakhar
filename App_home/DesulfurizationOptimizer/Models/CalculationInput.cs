using System.ComponentModel.DataAnnotations;

namespace DesulfurizationOptimizer.Models;

public class CalculationInput
{
    [Display(Name = "Масса чугуна, т")]
    [Range(1, 500, ErrorMessage = "Введите массу от 1 до 500 т.")]
    public double IronMassTonnes { get; set; } = 100;

    [Display(Name = "Начальное содержание серы, %")]
    [Range(0.001, 1, ErrorMessage = "Значение должно быть от 0,001 до 1 %.")]
    public double InitialSulfurPercent { get; set; } = 0.035;

    [Display(Name = "Целевое содержание серы, %")]
    [Range(0.0001, 1, ErrorMessage = "Значение должно быть больше нуля.")]
    public double TargetSulfurPercent { get; set; } = 0.010;

    [Display(Name = "Чистота реагента, %")]
    [Range(50, 100, ErrorMessage = "Чистота должна быть от 50 до 100 %.")]
    public double ReagentPurityPercent { get; set; } = 90;

    [Display(Name = "Коэффициент использования реагента, %")]
    [Range(10, 100, ErrorMessage = "Коэффициент должен быть от 10 до 100 %.")]
    public double ReagentUtilizationPercent { get; set; } = 65;

    [Display(Name = "Удельный расход реагента, кг/кг удаляемой серы")]
    [Range(0.1, 10, ErrorMessage = "Введите значение от 0,1 до 10.")]
    public double ReagentFactor { get; set; } = 2.5;

    [Display(Name = "Температура чугуна, °C")]
    [Range(1200, 1500, ErrorMessage = "Введите температуру от 1200 до 1500 °C.")]
    public int TemperatureCelsius { get; set; } = 1400;
}
