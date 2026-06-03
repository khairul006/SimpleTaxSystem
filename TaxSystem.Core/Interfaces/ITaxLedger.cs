namespace TaxSystem.Core.Interfaces;

public interface ITaxLedger
{
    void RecordTransaction(string logMessage);
}