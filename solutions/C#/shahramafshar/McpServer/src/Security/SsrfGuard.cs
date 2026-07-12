using System.Net;
using System.Net.Sockets;
using System.Security;

namespace McpServer.Api.Security;

public static class SsrfGuard
{
	public static void Validate(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
			throw new SecurityException("Invalid URL");

		// Resolve DNS
		IPAddress[] addresses;
		try
		{
			addresses = Dns.GetHostAddresses(uri.Host);
		}
		catch
		{
			throw new SecurityException("DNS resolution failed");
		}

		foreach (var ip in addresses)
		{
			if (IsBlocked(ip))
				throw new SecurityException($"SSRF blocked: {ip}");
		}
	}

	private static bool IsBlocked(IPAddress ip)
	{
		// ✅ Covers 127.0.0.1 AND ::1
		if (IPAddress.IsLoopback(ip))
			return true;

		if (ip.AddressFamily == AddressFamily.InterNetwork)
		{
			var b = ip.GetAddressBytes();

			// 10.0.0.0/8
			if (b[0] == 10)
				return true;

			// 172.16.0.0/12
			if (b[0] == 172 && b[1] >= 16 && b[1] <= 31)
				return true;

			// 192.168.0.0/16
			if (b[0] == 192 && b[1] == 168)
				return true;

			// 169.254.0.0/16 (link-local)
			if (b[0] == 169 && b[1] == 254)
				return true;
		}

		if (ip.AddressFamily == AddressFamily.InterNetworkV6)
		{
			var b = ip.GetAddressBytes();

			// fc00::/7  (Unique local)
			if ((b[0] & 0xFE) == 0xFC)
				return true;

			// fe80::/10 (Link-local)
			if (b[0] == 0xFE && (b[1] & 0xC0) == 0x80)
				return true;
		}

		return false;
	}
}