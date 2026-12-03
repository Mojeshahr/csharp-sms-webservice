// SendTokenMulti - ارسال قالب تأییدشده به چند گیرنده.
//
// پارامترها برای هر گیرنده به‌ترتیب جای‌گاه‌های قالب در Parameters قرار می‌گیرند.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/send-token-multi.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["templateKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_TEMPLATE_KEY") ?? "verifycode",
    ["recipients"] = new JsonArray(
        new JsonObject
        {
            ["destination"] = 9121112222L,
            ["userTraceId"] = "1001",
            ["parameters"] = new JsonArray(JsonValue.Create("123456")),
        },
        new JsonObject
        {
            ["destination"] = 9121113333L,
            ["userTraceId"] = "1002",
            ["parameters"] = new JsonArray(JsonValue.Create("654321")),
        }),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendTokenMulti", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

foreach (var message in response["result"]!.AsArray())
{
    Console.WriteLine($"{message!["userTraceId"]} => شناسه {message["id"]}، متن نهایی: {message["finalText"]}");
}
return 0;
// docs:end
