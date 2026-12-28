# Uploads that are too big
tags: upload, 413, request body too large, maxrequestbodysize, file upload, iformfile, big file, multipart, limit, chunk
about: Raise the limit where it is needed, keep it low elsewhere, and answer 413 properly.
status: compiled and checked with ASP.NET Core 10
---
```csharp
app.MapPost("/api/picture", async (HttpContext context) =>
{
	var limit = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
	if (limit is { IsReadOnly: false }) limit.MaxRequestBodySize = MaxPicture + 64 * 1024;     // before reading

	IFormCollection form;
	try { form = await context.Request.ReadFormAsync(context.RequestAborted); }
	catch (Exception ex) when (ex is BadHttpRequestException or InvalidDataException)
	{
		return Results.Json(new { error = "The picture is bigger than 4 MB." }, statusCode: 413);
	}
	var file = form.Files.GetFile("picture");
	if (file is null || file.Length == 0) return Results.BadRequest(new { error = "No picture." });

	var name = Guid.NewGuid().ToString("N") + ".img";                                          // not file.FileName
	await using var target = File.Create(Path.Combine(Path.GetTempPath(), name));
	await file.CopyToAsync(target, context.RequestAborted);
	return Results.Ok(new { name });
});
```

- Kestrel's default is 30 MB for the body, and forms have a second limit of 128 MB (FormOptions.MultipartBodyLengthLimit). Big uploads need both.
- A proxy in front has its own limit. 413 that never reaches your code comes from there.
- Files over 100 MB: send them in pieces of a few MB, so a lost connection doesn't start from zero.
- Write to a temp name and rename when it is complete. Clean up the pieces nobody finished.
