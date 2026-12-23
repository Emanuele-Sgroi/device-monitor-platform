using System.ComponentModel.DataAnnotations;

namespace DeviceMonitor.Application.Sites;

public record CreateSiteRequest(
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(20)] string Code,
    [Required, MaxLength(100)] string City,
    [Required, MaxLength(300)] string Address);