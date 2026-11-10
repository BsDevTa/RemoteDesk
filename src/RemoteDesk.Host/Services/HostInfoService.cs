using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.NetworkInformation;
using System.Linq;
using System.Net.Sockets;

namespace RemoteDesk.Host.Services;

public class HostInfoService
{
   public string GetMachineName()
    {
        return Environment.MachineName;
    }




    public string GetLocalIpv4Addresses()
    {
        var addresses = new List<string>();

        var networkInterfaces =
            NetworkInterface.GetAllNetworkInterfaces();

        foreach (var adapter in networkInterfaces)
        {
            if (adapter.OperationalStatus != OperationalStatus.Up)
            {
                continue;
            }

            try
            {
                var ipv4Addresses = adapter
                    .GetIPProperties()
                    .UnicastAddresses
                    .Where(ip =>
                        ip.Address.AddressFamily == AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(ip.Address) &&
                        !ip.Address.ToString().StartsWith("169.254."))
                    .Select(ip => ip.Address.ToString());

                addresses.AddRange(ipv4Addresses);
            }
            catch (NetworkInformationException)
            {
                continue;
            }
        }

        var uniqueAddresses = addresses.Distinct().ToList();

        if (uniqueAddresses.Count == 0)
        {
            return "Nenhum IPv4 local encontrado";
        }

        return string.Join(" | ", uniqueAddresses);
    }





}