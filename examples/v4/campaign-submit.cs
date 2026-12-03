// CampaignSubmit - ثبت کمپین برای ارسال.
//
// برای زمان‌بندی، sendTime را با وقت تهران و بدون Z یا offset بفرستید؛ null یعنی فوری.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_SENDER=... dotnet run examples/v4/campaign-submit.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["title"] = "کمپین نمونه",
    ["note"] = "نمونه اتصال C#",
    ["sender"] = long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!),
    ["text"] = "سفارش شما ثبت شد.", ["sendTime"] = null,
    ["recipients"] = new JsonArray(JsonValue.Create(9121112222L)),
    ["phoneBookGroupIds"] = new JsonArray(),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/submit", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

var r = response["result"]!;
Console.WriteLine($"کمپین: {r["campaignId"]}");
Console.WriteLine($"وضعیت: {r["status"]} — {r["statusTitle"]}");
return 0;
// docs:end
