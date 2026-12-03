# Contributing

Maintainer notes for this repository: the rules that keep the examples
consistent with the other language repositories and with the documentation site.

If you came here to integrate the service into your own project, read
`AGENTS.md` instead. This file is about changing the examples, not using them.

## Rule one: no dependencies

An example runs on a stock .NET SDK and nothing else. `HttpClient` and
`System.Text.Json` are both in the base class library, so there is no NuGet
package, no `.csproj`, and nothing to restore beyond the framework itself.

Each file is a top-level-statements program, run with .NET 10 file-based apps:

```bash
dotnet run examples/v3/account-info.cs
dotnet run examples/v4/get-account-info.cs
```

The same rule rules out helpers from this repository. There is no shared client
class here and there should not be one: a method defined in `Utils/` means
nothing to somebody reading the file on the documentation site.

## Rule two: build JSON with JsonObject, never with an anonymous type

This one costs an afternoon if you meet it the hard way. A file-based app runs
with reflection-based serialization **disabled**, so the obvious code fails at
runtime, not at compile time:

```csharp
// throws: Reflection-based serialization has been disabled for this application
await http.PostAsJsonAsync(url, new { ApiKey = key });
```

Build the body as a `JsonObject` and post it as a `StringContent` instead. One
trap inside that: a collection initializer on `JsonArray` calls `Add<T>`, which
goes down the same reflection path for a primitive.

```csharp
// throws: JsonTypeInfo metadata for type 'System.Int64' was not provided
["Ids"] = new JsonArray { 9903211L, 9903212L }

// works
["Ids"] = new JsonArray(JsonValue.Create(9903211L), JsonValue.Create(9903212L))
```

An array of `JsonObject` is fine either way, because those are already nodes.

## Rule three: the examples are the documentation

Each V3 and V4 file carries `// docs:start` and `// docs:end`. The region between them is
lifted verbatim into the method's page on docs.payam-resan.com, so it is read by
people who have never seen this repository.

Two consequences:

- **Full-line comments are stripped** when the region is lifted. Anything the
  reader must see has to be code. The `Success` check is an `if`, not a note.
- The file name matches the reference page slug exactly: `send-bulk.cs`,
  `status-by-user-trace-id.cs`. A path with two variants gets two files, the
  plain name for `POST` and a `-get` suffix for `GET`.

The full contract lives in the `handbook` repository, section `docs-site`, file
`code-samples.md`.

## Rule four: check the response success field, never the status code

V3 uses `Success`; V4 uses lowercase `success`. Both versions can return an
error envelope even when the HTTP response is not a normal success. A non-2xx
response may not have the normal envelope. `EnsureSuccessStatusCode()` therefore proves nothing, and an example
that calls it teaches the wrong thing.

```csharp
if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}
```

## Rule five: a version is a folder

A new service version means a new `examples/v<n>/`. No file inside an existing
version folder is moved or renamed; older versions still have users.

## Secrets

The key comes from `PAYAM_RESAN_API_KEY` in the environment. No key, no real
phone number and no customer name goes into a file here, not even a dead one.
Example numbers are `9121112222` upward and the example key is
`123456-XXXXXXXXXXXXXXX`.

## Layout

| Path | What it holds |
|---|---|
| `examples/v3/` | one self-contained file per service operation |
| `examples/v4/` | V4 examples for messaging, OTP, campaigns, status, and phonebook operations |
| `.env.example` | the environment variables the examples read |

## Before every commit

Run each file. There is no compile-only check worth trusting here, because the
failures that matter are the runtime ones described in rule two:

```bash
for f in examples/v3/*.cs examples/v4/*.cs; do dotnet run "$f" || echo "FAILED $f"; done
```

Point V3 at `api/V3SandBox/` and V4 at `uapi/v4/sandbox` first so no real
message goes out.

## Git

Semantic messages, `type(scope): subject`, with no explanatory body and no
attribution trailer. Commits here are authored as Payam Resan.
