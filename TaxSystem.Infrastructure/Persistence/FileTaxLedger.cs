using TaxSystem.Core.Interfaces;

namespace TaxSystem.Infrastructure.Persistence;

public class FileTaxLedger : ITaxLedger
{
    public void RecordTransaction(string logMessage)
    {
        // In production, this would write to Postgres via EF Core.
        // For now, we simulate an enterprise audit trailing log.
        Console.WriteLine($"[AUDIT LEDGER] {DateTime.UtcNow}: {logMessage}");
    }
}
