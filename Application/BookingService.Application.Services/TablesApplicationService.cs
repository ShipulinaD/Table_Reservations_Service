using AutoMapper;
using BookingService.Application.Models.Tables;
using BookingService.Application.Services.Abstractions;
using BookingService.Application.Services.Helpers;
using BookingService.Domain.Repositories.Abstractions;
using BookingService.ValueObjects;

namespace BookingService.Application.Services;

public class TablesApplicationService(
    ITableRepository tableRepository,
    ICafeRepository cafeRepository,
    IUserRepository userRepository,
    IAdminRepository adminRepository,
    IMapper mapper) : ITablesApplicationService
{
    public async Task<IEnumerable<TableModel>> GetCafeTablesAsync(Guid cafeId, CancellationToken cancellationToken = default)
    {
        await cafeRepository.GetRequiredAsync(cafeId, cancellationToken);
        var tables = await tableRepository.GetTablesByCafeIdAsync(cafeId, cancellationToken);
        return tables.Select(mapper.Map<TableModel>);
    }

    public async Task<TableModel?> GetTableByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var table = await tableRepository.GetByIdAsync(id, cancellationToken);
        return table is null ? null : mapper.Map<TableModel>(table);
    }

    public async Task<IEnumerable<TableModel>> GetAvailableTablesAsync(FindTablesModel query, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(query.UserId, cancellationToken);
        var cafe = await cafeRepository.GetRequiredAsync(query.CafeId, cancellationToken);

        var tables = user.ViewAvailableTables(
            cafe,
            new TimeRange(query.StartTime.ToUtc(), query.EndTime.ToUtc()),
            new GuestsCount(query.GuestsCount));

        return tables.Select(mapper.Map<TableModel>).ToList();
    }

    public async Task<TableModel?> CreateTableAsync(CreateTableModel tableInformation, CancellationToken cancellationToken = default)
    {
        var admin = await adminRepository.GetRequiredAsync(tableInformation.AdminId, cancellationToken);

        var table = admin.AddTable(tableInformation.Number, new Seats(tableInformation.Seats));

        var createdTable = await tableRepository.AddAsync(table, cancellationToken);
        return createdTable is null ? null : mapper.Map<TableModel>(createdTable);
    }

    public async Task<TableModel> UpdateTableAsync(UpdateTableModel tableInformation, CancellationToken cancellationToken = default)
    {
        var admin = await adminRepository.GetRequiredAsync(tableInformation.AdminId, cancellationToken);
        var table = await tableRepository.GetRequiredAsync(tableInformation.Id, cancellationToken);

        if (admin.ChangeTableSeats(table, new Seats(tableInformation.Seats)))
            await tableRepository.UpdateAsync(table, cancellationToken);

        return mapper.Map<TableModel>(table);
    }

    public async Task DeleteTableAsync(Guid tableId, Guid adminId, CancellationToken cancellationToken = default)
    {
        var admin = await adminRepository.GetRequiredAsync(adminId, cancellationToken);
        var table = await tableRepository.GetRequiredAsync(tableId, cancellationToken);

        admin.RemoveTable(table);

        await tableRepository.DeleteAsync(table, cancellationToken);
    }
}
