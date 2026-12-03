<div align="center">

<a href="https://payam-resan.com">
  <img src=".github/assets/logo.svg" width="64" height="64" alt="Payam Resan">
</a>

<h1>C# examples for the Payam Resan SMS web service</h1>

Talk to the <a href="https://payam-resan.com"><b>Payam Resan SMS panel</b></a> from C#<br>
One runnable file per API method, with no dependencies

[![API](https://img.shields.io/badge/API-V3%20%2B%20V4-0a7cbd)](https://payam-resan.com)
[![.NET](https://img.shields.io/badge/.NET-10-512bd4)](https://dotnet.microsoft.com)
[![Dependencies](https://img.shields.io/badge/dependencies-none-2ea44f)](#quick-start)
[![License](https://img.shields.io/badge/license-MIT-6e7781)](LICENSE)

<a href="README.md">فارسی</a> · <b>English</b>

</div>

<sub>Looking for another language? The same examples exist for the others at
[github.com/Mojeshahr](https://github.com/Mojeshahr).</sub>

---

## Quick start

```bash
git clone https://github.com/Mojeshahr/csharp-sms-webservice.git
cd csharp-sms-webservice

export PAYAM_RESAN_API_KEY='123456-XXXXXXXXXXXXXXX'
export PAYAM_RESAN_SENDER='30004040'

dotnet run examples/v3/account-info.cs
```

No NuGet package and no project file. Each example is a .NET 10 file-based app
using only `HttpClient` and `System.Text.Json`, both part of the framework.

Start with `account-info.cs`. It sends nothing, spends no credit, and if it
answers then both the key and the connection are fine.

The V4 examples live in `examples/v4/` and use the `uapi/v4` endpoints. Start
with the corresponding account check:

```bash
dotnet run examples/v4/get-account-info.cs
```

## Before sending anything real

There is a sandbox server that answers exactly like production but sends no
message and spends no credit. For V3, swap `V3` for `V3SandBox` in the URL; for
V4, use `uapi/v4/sandbox`. The one exception is `TokenList`, which the V3
sandbox does not implement.

## The methods

| Example | Method | What it does |
|---|---|---|
| [account-info.cs](examples/v3/account-info.cs) | `AccountInfo` | Credit and active lines |
| [send.cs](examples/v3/send.cs) | `Send` | Simple send over `GET` |
| [send-bulk.cs](examples/v3/send-bulk.cs) | `SendBulk` | One text to many recipients, with tracking ids |
| [send-multiple.cs](examples/v3/send-multiple.cs) | `SendMultiple` | A separate text per recipient |
| [token-list.cs](examples/v3/token-list.cs) | `TokenList` | The account's templates |
| [send-token-single.cs](examples/v3/send-token-single.cs) | `SendTokenSingle` | Send a template to one number |
| [send-token-single-get.cs](examples/v3/send-token-single-get.cs) | `SendTokenSingle` | The same, over `GET` |
| [send-token-single-concat-param.cs](examples/v3/send-token-single-concat-param.cs) | `SendTokenSingleConcatParam` | Template values in one semicolon-separated `p` string |
| [send-token-single-concat-param-get.cs](examples/v3/send-token-single-concat-param-get.cs) | `SendTokenSingleConcatParam` | The same, over `GET` |
| [send-token-multi.cs](examples/v3/send-token-multi.cs) | `SendTokenMulti` | One template, many recipients |
| [status-by-id.cs](examples/v3/status-by-id.cs) | `StatusById` | Status by the service's id |
| [status-by-user-trace-id.cs](examples/v3/status-by-user-trace-id.cs) | `StatusByUserTraceId` | Status by your own id |
| [get-inbox.cs](examples/v3/get-inbox.cs) | `GetInbox` | Messages people sent to your lines |

### V4

V4 adds campaigns, phonebook operations, and voice OTP alongside sending and
delivery status. Every example sends the `source-app: fsc-csharp` header.

| Group | Examples |
|---|---|
| Account and inbox | [get-account-info.cs](examples/v4/get-account-info.cs), [get-inbox.cs](examples/v4/get-inbox.cs), [get-token.cs](examples/v4/get-token.cs) |
| Sending | [send.cs](examples/v4/send.cs), [send-bulk.cs](examples/v4/send-bulk.cs), [send-multiple.cs](examples/v4/send-multiple.cs) |
| OTP and templates | [send-otp.cs](examples/v4/send-otp.cs), [send-voice-otp.cs](examples/v4/send-voice-otp.cs), [send-token-single.cs](examples/v4/send-token-single.cs), [send-token-multi.cs](examples/v4/send-token-multi.cs) |
| Status | [status-by-id.cs](examples/v4/status-by-id.cs), [status-by-user-trace-id.cs](examples/v4/status-by-user-trace-id.cs) |
| Campaigns | [campaign-draft.cs](examples/v4/campaign-draft.cs), [campaign-submit.cs](examples/v4/campaign-submit.cs), [campaign-get.cs](examples/v4/campaign-get.cs), [campaign-search.cs](examples/v4/campaign-search.cs), [campaign-recipients.cs](examples/v4/campaign-recipients.cs), [campaign-draft-finalize.cs](examples/v4/campaign-draft-finalize.cs) |
| Phonebook | [phonebook-groups.cs](examples/v4/phonebook-groups.cs), [phonebook-group.cs](examples/v4/phonebook-group.cs), [phonebook-group-with-contacts.cs](examples/v4/phonebook-group-with-contacts.cs), [phonebook-contacts.cs](examples/v4/phonebook-contacts.cs), [phonebook-contacts-remove.cs](examples/v4/phonebook-contacts-remove.cs) |

## On an older .NET

File-based apps arrived in .NET 10. On anything earlier, paste the body of an
example into your own project. The code itself is unchanged, because it needs
nothing beyond the base class library.

## Using this in your own project

Every example is deliberately free of any dependency on this repository, so
copying the body into your own service is enough. If you would rather work with
typed classes than with `JsonNode`, change only the response-reading part; the
request shape is the same:

```csharp
public record SendResult(long Id, long? UserTraceId);
public record SendResponse(bool Success, int? ErrorCode, string? Error, SendResult[]? Result);
```

An installable NuGet package is planned and will be published in its own
repository.

## Things that will save you time

**`EnsureSuccessStatusCode` proves nothing here.** The service answers `200` to
everything, including a wrong key. Decide on the `Success` field. Every example
here does.

**Build the body with `JsonObject`, not an anonymous type.** A .NET 10
file-based app runs with reflection-based serialization disabled, so
`PostAsJsonAsync` with an anonymous type fails at runtime rather than at compile
time.

**Recipient numbers carry no leading zero.** Use `9121112222`, or
`989121112222` with the country code. A number that does not start with `9` or
`989` returns error code `13`.

**Do not encode the text twice.** In `send.cs`, `FormUrlEncodedContent` already
does it once. Call `UrlEncode` beforehand and the message arrives full of
`%D8`.

**Send a unique `UserTraceId` per recipient.** After a timeout it is the only
way to learn whether the message was registered.

## Key safety

The key is a secret. It does not belong in a code repository, in browser
JavaScript, or in a mobile app bundle. It belongs in an environment variable,
which is where every example here reads it from.

If a key leaks, issue a new one from the panel. A deleted key never comes back.

## Layout

| Path | What it holds |
|---|---|
| `examples/v3/` | One self-contained example per service operation |
| `examples/v4/` | Self-contained V4 examples, including campaigns and phonebook operations |
| `.env.example` | The environment variables the examples read |

The `v3` in the path is deliberate. A new service version means a new
`examples/v<n>/`, with the existing folder left alone.

## Documentation and support

The full guide to the web service is at
[docs.payam-resan.com](https://docs.payam-resan.com), and the machine-readable
OpenAPI description is in
[sms-webservice-spec](https://github.com/Mojeshahr/sms-webservice-spec).

Question or bug? [Open an issue](https://github.com/Mojeshahr/csharp-sms-webservice/issues)
or contact [support](https://payam-resan.com).

## License

Released under the MIT license. Full text in [`LICENSE`](LICENSE).

<br>
<div align="center">
  <sub>
    <img src=".github/assets/logo.svg" width="16" height="16" alt="" align="top">
    &nbsp;<b>Payam Resan SMS Panel - Moje Shahr</b>&nbsp;
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset=".github/assets/mojeshahr-dark.svg">
      <img src=".github/assets/mojeshahr-light.svg" width="16" height="16" alt="" align="top">
    </picture>
  </sub>
  <br>
  <sub>
    <a href="https://payam-resan.com">payam-resan.com</a>
    &nbsp;·&nbsp;
    <a href="https://mojeshahr.ir">mojeshahr.ir</a>
  </sub>
</div>
