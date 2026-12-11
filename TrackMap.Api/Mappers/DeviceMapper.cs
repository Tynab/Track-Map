using TrackMap.Api.Entities;
using TrackMap.Common.Dtos.Device;
using TrackMap.Common.Enums;
using TrackMap.Common.Requests.Device;
using TrackMap.Common.Responses;
using TrackMap.Common.SeedWork;
using YANLib;
using static System.DateTime;
using static System.Guid;

namespace TrackMap.Api.Mappers;

public static class DeviceMapper
{
    public static Device ToEntity(this DeviceCreateRequest request)
    {
        var now = Now;

        return new Device
        {
            Id = NewGuid(),
            DeviceType = request.DeviceType.ToString(),
            DeviceOs = request.DeviceOs.ToString(),
            IpAddress = request.IpAddress,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            LastLogin = now,
            UserId = request.UserId,
            CreatedBy = request.CreatedBy,
            CreatedAt = now,
            IsActive = true
        };
    }

    public static DeviceResponse ToResponse(this Device device) => new()
    {
        Id = device.Id,
        DeviceType = device.DeviceType.IsWhiteSpaceOrNull() ? default : device.DeviceType.ToEnum<DeviceType>() ?? default,
        DeviceOs = device.DeviceOs.IsWhiteSpaceOrNull() ? default : device.DeviceOs.ToEnum<DeviceOs>() ?? default,
        IpAddress = device.IpAddress,
        Latitude = device.Latitude,
        Longitude = device.Longitude,
        LastLogin = device.LastLogin,
        CreatedBy = device.CreatedBy,
        CreatedAt = device.CreatedAt,
        UpdatedBy = device.UpdatedBy,
        UpdatedAt = device.UpdatedAt,
        Status = device.IsActive ? Status.Active : Status.Inactive,
        User = device.User?.ToDto()
    };

    public static DeviceDto ToDto(this Device device) => new()
    {
        Id = device.Id,
        DeviceType = device.DeviceType.IsWhiteSpaceOrNull() ? default : device.DeviceType.ToEnum<DeviceType>() ?? default,
        DeviceOs = device.DeviceOs.IsWhiteSpaceOrNull() ? default : device.DeviceOs.ToEnum<DeviceOs>() ?? default,
        IpAddress = device.IpAddress,
        Latitude = device.Latitude,
        Longitude = device.Longitude,
        LastLogin = device.LastLogin,
        CreatedBy = device.CreatedBy,
        CreatedAt = device.CreatedAt,
        UpdatedBy = device.UpdatedBy,
        UpdatedAt = device.UpdatedAt,
        Status = device.IsActive ? Status.Active : Status.Inactive
    };

    public static PagedList<DeviceResponse> ToResponse(this PagedList<Device> source) => new()
    {
        MetaData = source.MetaData,
        Items = source.Items?.Select(ToResponse).ToList()
    };
}
