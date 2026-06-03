// TaxSystem.Core/Interfaces/ITaxService.cs
using TaxSystem.Core.Dtos;

namespace TaxSystem.Core.Interfaces;

public interface ITaxService
{
    TaxResultResponse CalculateTax(CalculateTaxRequest request);
}