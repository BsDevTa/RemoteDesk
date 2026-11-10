using System;
using System.Collections.Generic;
using System.Text;
using RemoteDesk.Shared.Enums;

namespace RemoteDesk.Shared.DTOs;
    public class DeviceInfo
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DeviceType Type { get; set; }
    public string OperatingSystem { get; set; } = string.Empty;
    public DateTime LastSeenAt { get; set; }


}
