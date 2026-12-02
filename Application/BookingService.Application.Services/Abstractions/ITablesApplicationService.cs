using BookingService.Application.Models.Tables;

namespace BookingService.Application.Services.Abstractions;

public interface ITablesApplicationService
{
    Task<IEnumerable<TableModel>> GetCafeTablesAsync(Guid cafeId, CancellationToken cancellationToken);

    Task<TableModel?> GetTableByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<TableModel>> GetAvailableTablesAsync(FindTablesModel query, CancellationToken cancellationToken);

    Task<TableModel?> CreateTableAsync(CreateTableModel tableInformation, CancellationToken cancellationToken);

    Task<TableModel> UpdateTableAsync(UpdateTableModel tableInformation, CancellationToken cancellationToken);

    Task DeleteTableAsync(Guid tableId, Guid adminId, CancellationToken cancellationToken);
}
