// TaxSystem.Core/Dtos/CalculateTaxRequest.cs
using System.ComponentModel.DataAnnotations;

namespace TaxSystem.Core.Dtos;

public record CalculateTaxRequest(
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Gross income must be greater than zero.")]
    decimal GrossIncome,

    [Required]
    [RegularExpression("^(MY|SG|US)$", ErrorMessage = "Supported regions are only MY, SG, or US.")]
    string Region
);