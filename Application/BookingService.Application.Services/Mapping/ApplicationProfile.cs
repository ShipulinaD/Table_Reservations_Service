using AutoMapper;
using BookingService.Application.Models.Admins;
using BookingService.Application.Models.Cafes;
using BookingService.Application.Models.Reservations;
using BookingService.Application.Models.Tables;
using BookingService.Application.Models.Users;
using BookingService.Domain;
using BookingService.ValueObjects;

namespace BookingService.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<Name, string>().ConvertUsing(x => x.Value);
        CreateMap<Phone, string>().ConvertUsing(x => x.Value);
        CreateMap<Address, string>().ConvertUsing(x => x.Value);
        CreateMap<Seats, int>().ConvertUsing(x => x.Value);
        CreateMap<GuestsCount, int>().ConvertUsing(x => x.Value);

        CreateMap<User, UserModel>();

        CreateMap<Cafe, CafeModel>();

        CreateMap<Admin, AdminModel>()
            .ForCtorParam(nameof(AdminModel.CafeId), opt => opt.MapFrom(src => src.Cafe.Id))
            .ForCtorParam(nameof(AdminModel.CafeName), opt => opt.MapFrom(src => src.Cafe.Name.Value));

        CreateMap<Table, TableModel>()
            .ForCtorParam(nameof(TableModel.CafeId), opt => opt.MapFrom(src => src.Cafe.Id));

        CreateMap<Reservation, ReservationModel>()
            .ForCtorParam(nameof(ReservationModel.UserId), opt => opt.MapFrom(src => src.User.Id))
            .ForCtorParam(nameof(ReservationModel.UserName), opt => opt.MapFrom(src => src.User.Name.Value))
            .ForCtorParam(nameof(ReservationModel.CafeId), opt => opt.MapFrom(src => src.Table.Cafe.Id))
            .ForCtorParam(nameof(ReservationModel.CafeName), opt => opt.MapFrom(src => src.Table.Cafe.Name.Value))
            .ForCtorParam(nameof(ReservationModel.TableId), opt => opt.MapFrom(src => src.Table.Id))
            .ForCtorParam(nameof(ReservationModel.TableNumber), opt => opt.MapFrom(src => src.Table.Number))
            .ForCtorParam(nameof(ReservationModel.StartTime), opt => opt.MapFrom(src => src.TimeRange.StartTime))
            .ForCtorParam(nameof(ReservationModel.EndTime), opt => opt.MapFrom(src => src.TimeRange.EndTime))
            .ForCtorParam(nameof(ReservationModel.GuestsCount), opt => opt.MapFrom(src => src.GuestsCount.Value))
            .ForCtorParam(nameof(ReservationModel.Status), opt => opt.MapFrom(src => src.Status.ToString()))
            .ForCtorParam(nameof(ReservationModel.ProcessedByAdminId), opt => opt.MapFrom(src => src.ConfirmedBy == null ? (Guid?)null : src.ConfirmedBy.Id));
    }
}
