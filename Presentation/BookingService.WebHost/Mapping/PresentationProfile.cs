using AutoMapper;
using BookingService.Application.Models.Admins;
using BookingService.Application.Models.Cafes;
using BookingService.Application.Models.Reservations;
using BookingService.Application.Models.Tables;
using BookingService.Application.Models.Users;
using BookingService.WebHost.Requests.Reservations;
using BookingService.WebHost.Requests.Tables;
using BookingService.WebHost.Responses.Admins;
using BookingService.WebHost.Responses.Cafes;
using BookingService.WebHost.Responses.Reservations;
using BookingService.WebHost.Responses.Tables;
using BookingService.WebHost.Responses.Users;

namespace BookingService.WebHost.Mapping;

public class PresentationProfile : Profile
{
    public PresentationProfile()
    {
        CreateMap<UserModel, UserShortResponse>();
        CreateMap<UserModel, UserDetailedResponse>();

        CreateMap<AdminModel, AdminShortResponse>();
        CreateMap<AdminModel, AdminDetailedResponse>();

        CreateMap<CafeModel, CafeResponse>();

        CreateMap<TableModel, TableResponse>();
        CreateMap<CreateTableRequest, CreateTableModel>();

        CreateMap<ReservationModel, ReservationShortResponse>();
        CreateMap<ReservationModel, ReservationDetailedResponse>();
        CreateMap<CreateReservationRequest, CreateReservationModel>();
    }
}
