# Keep somebody signed in
tags: login, session, cookie, httponly, samesite, secure, token, sign in, authentication, logout, expire
about: A random token in a protected cookie, with the session kept on the server.
status: compiled and checked with ASP.NET Core 10
---
```csharp
var sessions = new ConcurrentDictionary<string, DateTime>();          // token -> valid until (UTC)

app.MapPost("/login", async (HttpContext context) =>
{
	var form = await context.Request.ReadFormAsync();
	if (!PasswordIsRight(form["password"].ToString())) return Results.Unauthorized();
	var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
	sessions[token] = DateTime.UtcNow.AddHours(12);
	context.Response.Cookies.Append("session", token, new CookieOptions
	{
		HttpOnly = true,                                  // scripts can't read it
		Secure = context.Request.IsHttps,                 // only over HTTPS
		SameSite = SameSiteMode.Lax,                      // not sent by foreign pages' forms
		MaxAge = TimeSpan.FromHours(12)
	});
	return Results.Redirect("/");
});

bool IsSignedIn(HttpContext context) =>
	context.Request.Cookies.TryGetValue("session", out var token)
	&& sessions.TryGetValue(token, out var until) && until > DateTime.UtcNow;

app.MapGet("/private", (HttpContext context) => IsSignedIn(context) ? Results.Text("hello") : Results.Unauthorized());
```

- The check belongs on **every** private route on the server. Hiding a button in the page protects nothing.
- After a restart all sessions are gone. That is fine for a small tool; otherwise save hashes of the tokens.
- Behind a proxy IsHttps is false although the browser uses HTTPS: use UseForwardedHeaders.
- Count wrong logins per address and slow them down. Take expired sessions out now and then.
