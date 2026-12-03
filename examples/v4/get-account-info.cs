// GetAccountInfo - اعتبار قابل استفاده و خطوط مجاز حساب.
//
// ساده‌ترین متد برای آزمودن کلید؛ چیزی ارسال نمی‌کند و اعتباری مصرف نمی‌کند.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/get-account-info.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/GetAccountInfo", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

Console.WriteLine($"اعتبار: {response["result"]!["credit"]} ریال");
foreach (var line in response["result"]!["availableSenders"]!.AsArray())
{
    Console.WriteLine($"خط: {line}");
}
return 0;
// docs:end
