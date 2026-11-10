using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.Messages;

public class ConnectionRequestMessage
{
    public Guid HostId { get; set; }
    public Guid ClientId { get; set; }
    public Guid RequestId { get; set; }
    public DateTime RequestedAt { get; set; }

}
