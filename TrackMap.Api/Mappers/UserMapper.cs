using TrackMap.Api.Entities;
using TrackMap.Common.Dtos.User;
using TrackMap.Common.Requests.User;
using TrackMap.Common.Responses;
using TrackMap.Common.SeedWork;
using YANLib;
using static System.DateTime;
using static System.Guid;

namespace TrackMap.Api.Mappers;

public static class UserMapper
{
    public static User ToEntity(this UserCreateRequest request) => new()
    {
        Id = NewGuid(),
        UserName = request.UserName,
        NormalizedUserName = request.UserName.IsWhiteSpaceOrNull() ? string.Empty : request.UserName.ToUpperInvariant(),
        Email = request.Email,
        NormalizedEmail = request.Email.IsWhiteSpaceOrNull() ? string.Empty : request.Email.ToUpperInvariant(),
        PhoneNumber = request.PhoneNumber,
        FullName = request.FullName,
        SecurityStamp = NewGuid().ToString(),
        CreatedBy = request.CreatedBy,
        CreatedAt = Now
    };

    public static UserResponse ToResponse(this User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        UserName = user.UserName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        CreatedBy = user.CreatedBy,
        CreatedAt = user.CreatedAt,
        UpdatedBy = user.UpdatedBy,
        UpdatedAt = user.UpdatedAt,
        Devices = user.Devices?.Select(DeviceMapper.ToDto).ToList()
    };

    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        UserName = user.UserName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        CreatedBy = user.CreatedBy,
        CreatedAt = user.CreatedAt,
        UpdatedBy = user.UpdatedBy,
        UpdatedAt = user.UpdatedAt
    };

    public static PagedList<UserResponse> ToResponse(this PagedList<User> source) => new()
    {
        MetaData = source.MetaData,
        Items = source.Items?.Select(ToResponse).ToList()
    };
}
