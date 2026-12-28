# Find the server in the local network by itself
tags: udp, broadcast, discovery, lan, find server, auto connect, udpclient, local ip, announce, zero config
about: The server calls out its address by UDP. What may be in that message and what never.
status: compiled and checked with .NET 10
---
```csharp
record Announcement(string App, string Scheme, int Port);

static async Task AnnounceAsync(int serverPort, CancellationToken token)
{
	using var udp = new UdpClient { EnableBroadcast = true };
	var bytes = JsonSerializer.SerializeToUtf8Bytes(new Announcement("MyServer", "http", serverPort));
	while (!token.IsCancellationRequested)
	{
		try { await udp.SendAsync(bytes, bytes.Length, new IPEndPoint(IPAddress.Broadcast, 5059)); }
		catch (SocketException) { }                                   // no network right now
		await Task.Delay(TimeSpan.FromSeconds(3), token);
	}
}

static async Task<string?> FindAsync(TimeSpan patience)
{
	using var udp = new UdpClient(AddressFamily.InterNetwork);
	udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
	udp.Client.Bind(new IPEndPoint(IPAddress.Any, 5059));
	using var limit = new CancellationTokenSource(patience);
	try
	{
		while (true)
		{
			var message = await udp.ReceiveAsync(limit.Token);
			Announcement? found = null;
			try { found = JsonSerializer.Deserialize<Announcement>(message.Buffer); } catch (JsonException) { }
			if (found?.App == "MyServer") return $"{found.Scheme}://{message.RemoteEndPoint.Address}:{found.Port}";
		}
	}
	catch (OperationCanceledException) { return null; }
}
```

- Everybody in the network reads this, also guests on the Wi-Fi. **Never put a key, a password or a user name in it.** The user types the key once, or pairs with a code.
- Take the address from the sender (RemoteEndPoint). A PC has several addresses (VPN, virtual machines), and the server often picks the wrong one.
- Anybody can send such a message too. Don't send your key to a server only because it says the right name.
- UDP gives no receipt. For a command, wait for an answer and say when none came.
- Broadcasts stop at the router. Other networks need a typed address.
