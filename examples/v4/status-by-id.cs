// StatusById - وضعیت پیامک با شناسه پیام.
//
// روی StatusCode شاخه بزنید؛ کدهای ۰، ۱، ۲، ۳ و ۱۰ یعنی پیام هنوز در جریان است.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/status-by-id.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["ids"] = new JsonArray(JsonValue.Create("516000000000000001"), JsonValue.Create("516000000000000002")),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/StatusById", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

var pending = new HashSet<int> { 0, 1, 2, 3, 10 };
foreach (var message in response["result"]!.AsArray())
{
    var again = pending.Contains(message!["statusCode"]!.GetValue<int>()) ? " (بعداً دوباره بپرسید)" : "";
    Console.WriteLine($"{message["id"]}: {message["status"]}{again}");
    if (message["rejectionReason"] is not null)
    {
        Console.WriteLine($"دلیل رد: {message["rejectionReason"]}");
    }
}

return 0;
// docs:end
