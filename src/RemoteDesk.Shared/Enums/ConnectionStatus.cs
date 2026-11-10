using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteDesk.Shared.Enums;
public enum ConnectionStatus   
{
    Disconnected = 0,
    Connecting = 1,
    Connected = 2,
    Reconnecting = 3,
    Failed = 4
}
