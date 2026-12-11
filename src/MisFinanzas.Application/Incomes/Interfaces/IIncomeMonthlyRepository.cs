using MisFinanzas.Domain.Incomes;

namespace MisFinanzas.Application.Incomes.Interfaces
{
    /// <summary>Contrato de acceso a datos para los registros mensuales de ingreso.</summary>
    public interface IIncomeMonthlyRepository
    {
        /// <summary>Devuelve los Id de los ingresos que YA tienen registro activo para ese mes.</summary>
        Task<List<int>> GetExistingIncomeIdsForMonthAsync(string month);

        /// <summary>Agrega un nuevo registro mensual.</summary>
        Task AddAsync(IncomeMonthly monthly);

        /// <summary>Guarda los cambios pendientes.</summary>
        Task SaveChangesAsync();
        Task<IncomeMonthly?> GetByIncomeAndMonthAsync(int incomeId, string month);
        Task AddReceiptAsync(IncomeReceipt receipt);
        Task<IncomeReceipt?> GetActiveReceiptAsync(int incomeMonthlyId);

        /// <summary>Trae los registros mensuales de ingreso de un mes, con su ingreso y su recepción activa.</summary>
        Task<List<IncomeMonthly>> GetMonthWithDetailsAsync(string month, string userId);

        /// <summary>
        /// Desactiva TODAS las ocurrencias aún no reales (Pendiente) de un ingreso, de cualquier mes.
        /// No toca las recibidas. Para la desactivación en cascada (RN-19).
        /// </summary>
        Task<int> DeactivateAllNonRealAsync(int incomeId);

        /// <summary>Devuelve todas las ocurrencias activas de un ingreso (de cualquier mes).</summary>
        Task<List<IncomeMonthly>> GetActiveByIncomeAsync(int incomeId);

    }
}