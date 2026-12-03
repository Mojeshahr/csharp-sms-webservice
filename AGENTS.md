# Working with this repository

You are looking at runnable C# examples for the **Payam Resan** SMS web service
(`www.payam-resan.com`, API V3), an Iranian SMS provider. Someone is probably
asking you to add SMS to their project.

Copy the example that matches the method, adapt it, and keep the rules below.
They are not style preferences — each one is a bug that this service or this
runtime produces if you ignore it.

## Start here

```bash
export PAYAM_RESAN_API_KEY='123456-XXXXXXXXXXXXXXX'
dotnet run examples/v3/account-info.cs
```

`account-info.cs` sends nothing, spends no credit, and answers even on a zero
balance, so run it first to prove the key and the connection work.

No NuGet package and no project file: each example is a .NET 10 file-based app
using only `HttpClient` and `System.Text.Json`, both in the base class library.
File-based apps arrived in .NET 10 — on anything earlier, paste the body of an
example into the user's own project. The code itself is unchanged, because it
needs nothing beyond the BCL.

## Rule 1: never build the JSON with an anonymous type

This one costs an afternoon if you meet it the hard way, because it compiles
cleanly and fails at runtime. A file-based app runs with reflection-based
serialization **disabled**:

```csharp
// throws: Reflection-based serialization has been disabled for this application
await http.PostAsJsonAsync(url, new { ApiKey = key });
```

Build the payload with `JsonObject` instead:

```csharp
var payload = new JsonObject
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["Sender"] = long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!),
};
```

There is a second trap inside the first. A collection initializer on `JsonArray`
calls `Add<T>`, which goes down the same reflection path for a primitive:

```csharp
["Ids"] = new JsonArray { 9903211L, 9903212L }                       // throws
["Ids"] = new JsonArray(JsonValue.Create(9903211L), JsonValue.Create(9903212L))  // works
```

An array of `JsonObject` is fine either way, because those are already nodes.

## Rule 2: numbers are `long`, and the `L` is load-bearing

A ten-digit Iranian mobile number overflows `int`. So does a message id.

```csharp
["Destination"] = 9121112222L,
["UserTraceId"] = 1001L,
```

Drop the `L` and it will not compile, which is the good outcome. The bad outcome
is using `int` in a typed model of the response and truncating an id you later
need for a delivery report. In the GET examples everything is a `string` in a
`Dictionary<string, string>` instead.

## Rule 3: `Success`, never the HTTP status

Normal V3 operations return `200`; the two `SendTokenSingleConcatParam`
operations also document `429` and `default` responses. A non-2xx response
may not have the normal envelope. `EnsureSuccessStatusCode()` therefore proves
nothing, and
it appears nowhere in this repository on purpose.

```csharp
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

foreach (var message in response["Result"]!.AsArray())
{
    Console.WriteLine($"{message!["UserTraceId"]} => شناسه {message["Id"]}");
}
```

Note the deliberate two-phase nullability: `?.` before the gate, `!` after it.
Before the check the body may be anything; after it the envelope is known good.
`ErrorCode` is only meaningful when `Success` is false.

`account-info.cs` is the one file where `Result` is an object rather than an
array: `response["Result"]!["Credit"]`.

## Rule 4: the key never leaves the server

`PAYAM_RESAN_API_KEY` comes from the environment. Never write it into source and
never ship it in a client. If the user's code runs in a browser, a WPF app the
user installs, or a mobile app, this repository is the wrong half of the design:
the client must call **their** backend, and their backend runs this. Say so
rather than making it work.

## Rule 5: pick the right method

| The user wants | Use | File |
|---|---|---|
| one text to many people | `SendBulk` | `send-bulk.cs` |
| a different text per person | `SendMultiple` | `send-multiple.cs` |
| a template with semicolon parameters | `SendTokenSingleConcatParam` | `send-token-single-concat-param` example |
| a one-time password or code | `SendTokenSingle` | `send-token-single.cs` |
| a template to many people | `SendTokenMulti` | `send-token-multi.cs` |
| delivery status | `StatusByUserTraceId` | `status-by-user-trace-id.cs` |
| balance and sender lines | `AccountInfo` | `account-info.cs` |

**A one-time password goes through a template**, not free text — that is the
usual route for OTP, and the template fixes the sender line, which is why
`SendTokenSingle` takes no `Sender`. `token-list.cs` lists the account's
templates; `Status` `2` means approved and sendable, `1` awaiting review, `3`
rejected.

**Prefer `SendBulk` over `Send`.** `Send` is a `GET`: the key ends up in the
URL, the web server access log and the `Referer` header. Same for
`send-token-single-get.cs`.

## Rule 6: encode the query exactly once

`send.cs` uses `FormUrlEncodedContent` as a query-string builder, not as a POST
body:

```csharp
var url = "https://www.payam-resan.com/api/V3/Send?"
    + await new FormUrlEncodedContent(query).ReadAsStringAsync();
```

It encodes exactly once. Call `UrlEncode` on the text beforehand and the message
arrives full of `%D8`.

For POST bodies the encoding is handled by one line, identical everywhere:
`new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")`.
Persian text needs nothing else.

## Rule 7: phone numbers have no leading zero

The service wants `9121112222` or `989121112222`. Users type `09121112222` or
`+989121112222`. Normalise before sending, or you get error `13`.

Ninety-nine recipients per request is the ceiling for `SendBulk`,
`SendMultiple` and `SendTokenMulti`.

## Rule 8: always send a `UserTraceId`

Use the user's own database id. After a timeout or error `100`, resending blind
may send twice — `StatusByUserTraceId` is the only safe way to learn whether the
message was registered. `StatusCode == 8` there means the id is not in the
account, so it is safe to send again.

`SendTokenSingle` is the exception: it has no such input, so its `UserTraceId`
comes back null. If a trace id is needed for an OTP, use `SendTokenMulti` with a
single recipient.

## Rule 9: know which errors are worth retrying

These never succeed on retry — fix the cause; retrying only burns the rate limit
until the account hits error `20`:

`1`, `2`, `3`, `6`, `8`, `9`, `10`, `11`, `12`, `13`, `14`, `19`

`19` is an empty balance; `10` means the caller's IP is not on the account's
allowlist. Treat any unknown code the way you treat `100`: unclear outcome,
check with `StatusByUserTraceId` before resending.

## Rule 10: delivery status is a poll, not a callback

Status codes `0`, `1`, `2`, `3` and `10` mean still in flight — query again
later, and not more often than every few minutes. Everything else is final.
Branch on `StatusCode`, never on the `Status` text, which is Persian prose meant
for humans and can change.

## Rule 11: `GetInbox` consumes what it returns

Each `GetInbox` call retrieves the current entire inbox and permanently removes
the returned messages. A later call cannot retrieve them again. Never wire it to a
controller action: every request consumes unread messages permanently. It
belongs in a hosted service or scheduled job that writes straight to storage.

The sender field is called `Form`, not `From`. That is the service's spelling.

## Using typed models instead of `JsonNode`

The examples use `JsonNode` because it needs no reflection and no type
declarations, which keeps each file readable on its own. In a real project a
record is nicer, and only the response-reading part changes:

```csharp
public record SendResult(long Id, long? UserTraceId);
public record SendResponse(bool Success, int? ErrorCode, string? Error, SendResult[]? Result);
```

Keep `long` for ids and keep `Result` nullable — it is null on every failure.
Note that deserializing into records needs source-generated serialization in a
file-based app; in a normal project with a `.csproj` it just works.

## `HttpClient` lifetime

The examples do `using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };`
because each one is a single-shot script. Do not copy that into a long-running
service — there, inject `HttpClient` from `IHttpClientFactory` and keep the
30-second timeout.

## Testing without spending credit

Replace `V3` with `V3SandBox` in the URL. No message is sent and no credit is
spent. `TokenList` is not implemented there.

The sandbox is a simulator, not a mirror of the account: credit is always
`1234567`, sender lines are invented, and **it accepts any key**. Success there
proves nothing about the user's real key.

## Where the authoritative answers are

- Method reference and error tables: <https://docs.payam-resan.com>
- Machine-readable OpenAPI: <https://github.com/Mojeshahr/sms-webservice-spec>

If the spec and these examples ever disagree, the spec wins — report it as a bug
rather than guessing.
