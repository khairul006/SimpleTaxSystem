// TaxSystem.Infrastructure/Services/TaxService.cs
using TaxSystem.Core.Dtos;
using TaxSystem.Core.Interfaces;

namespace TaxSystem.Infrastructure.Services;

public class TaxService : ITaxService
{
    private readonly ITaxLedger _ledger;

    // Multi-level Constructor Dependency Injection
    public TaxService(ITaxLedger ledger)
    {
        _ledger = ledger;
    }

    public TaxResultResponse CalculateTax(CalculateTaxRequest request)
    {
        // Enterprise Rule Simulation
        decimal rate = request.Region switch
        {
            "MY" => 0.24m, // 24% Corporate tax
            "SG" => 0.17m, // 17% Flat tax
            "US" => 0.21m, // 21% Federal tax
            _ => 0.00m
        };

        decimal taxAmount = request.GrossIncome * rate;
        decimal netIncome = request.GrossIncome - taxAmount;

        var result = new TaxResultResponse(
            request.GrossIncome,
            rate,
            taxAmount,
            netIncome,
            request.Region,
            DateTime.UtcNow
        );

        // Save trace audit log
        _ledger.RecordTransaction($"Calculated {rate:P} tax for {request.Region} on volume {request.GrossIncome}");

        return result;
    }
}