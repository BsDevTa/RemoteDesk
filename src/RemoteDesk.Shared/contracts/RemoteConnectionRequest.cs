using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.contracts;

public class RemoteConnectionRequest
{
    public Guid HostId { get; set; }
    
    public Guid ClientId { get; set; }

    public DateTime RequestedAt { get; set; }
}
