// StatusByUserTraceId - وضعیت پیامک با شناسه پی‌گیری خودتان.
//
// بعد از timeout یا خطای ۱۰۰، پیش از ارسال دوباره این متد را بپرسید؛ کد ۸ یعنی شناسه در حساب ثبت نشده است.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/status-by-user-trace-id.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["userTraceIds"] = new JsonArray(JsonValue.Create("1001"), JsonValue.Create("1002")),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/StatusByUserTraceId", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

var pending = new HashSet<int> { 0, 1, 2, 3, 10 };
foreach (var message in response["result"]!.AsArray())
{
    if (message!["statusCode"]!.GetValue<int>() == 8)
    {
        Console.WriteLine($"{message["userTraceId"]}: ثبت نشده");
        continue;
    }
    var again = pending.Contains(message["statusCode"]!.GetValue<int>()) ? " (بعداً دوباره بپرسید)" : "";
    Console.WriteLine($"{message["userTraceId"]}: {message["status"]}{again}");
    if (message["rejectionReason"] is not null)
    {
        Console.WriteLine($"دلیل رد: {message["rejectionReason"]}");
    }
}

return 0;
// docs:end
