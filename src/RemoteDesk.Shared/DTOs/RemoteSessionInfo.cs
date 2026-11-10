using System;
using System.Collections.Generic;
using System.Text;

using RemoteDesk.Shared.Enums;  

namespace RemoteDesk.Shared.DTOs;

public class RemoteSessionInfo
{
    public Guid Id { get; set; }
    public Guid HostID { get; set; }
    
    public Guid ClientId { get; set; }

    public ConnectionStatus Status { get; set; }

    public DateTime StartedAt { get; set; }
    public DateTime? finishedAt { get; set; }


}
