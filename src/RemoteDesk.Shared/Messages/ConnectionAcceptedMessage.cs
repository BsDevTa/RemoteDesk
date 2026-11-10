using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.Messages;
public class ConnectionAcceptedMessage
{
    public Guid HostId { get; set; }
    public Guid ClientId { get; set; }
    public Guid SessionId { get; set; }
    public DateTime AcceptedAt { get; set; }
}