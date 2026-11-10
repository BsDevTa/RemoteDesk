using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.Messages;
public class ConnectionClosedMessage
{
    public Guid HostId { get; set; }
    public Guid ClosedByDeviceId { get; set; }

    public string Reason { get; set; } = string.Empty;
    public DateTime ClosedAt { get; set; }
}
