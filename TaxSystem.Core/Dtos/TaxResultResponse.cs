// TaxSystem.Core/Dtos/TaxResultResponse.cs
namespace TaxSystem.Core.Dtos;

public record TaxResultResponse(
    decimal GrossIncome,
    decimal TaxRate,
    decimal TaxAmount,
    decimal NetIncome,
    string Region,
    DateTime CalculatedAt
);