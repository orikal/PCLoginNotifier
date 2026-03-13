using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

public static class SystemInfoService
{
    public static string GetUserName()
    {
        return Environment.UserName;
    }

    public static string GetMachineName()
    {
        return Environment.MachineName;
    }

    public static string GetCurrentTime()
    {
        return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public static string GetLocalIpAddress()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());

            var ip = host.AddressList
                .FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork &&
                                     !IPAddress.IsLoopback(x));

            return ip?.ToString() ?? "Local IP not found";
        }
        catch
        {
            return "Failed to get local IP";
        }
    }
}