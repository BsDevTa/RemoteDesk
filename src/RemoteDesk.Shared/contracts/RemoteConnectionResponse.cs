using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.contracts;

public class RemoteConnectionResponse
{
    public bool Accepted { get; set; }

    public string? Message { get; set; }

    public Guid SessionId { get; set; }


}
