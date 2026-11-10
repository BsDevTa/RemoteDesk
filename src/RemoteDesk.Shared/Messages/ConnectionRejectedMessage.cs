using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.Messages;

public class ConnectionRejectedMessage
{
    public Guid HostId { get; set; }
    public Guid ClientId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime RejectedAt { get; set; }
}

