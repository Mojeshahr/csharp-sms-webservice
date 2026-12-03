// CampaignRecipients - دریافت صفحه‌ای گیرندگان کمپین.
//
// برای صفحه بعد مقدار page را افزایش دهید و از totalPages جلوتر نروید.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_CAMPAIGN_ID=... dotnet run examples/v4/campaign-recipients.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["campaignId"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_CAMPAIGN_ID"),
    ["page"] = 1,
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/recipients", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

var r = response["result"]!;
Console.WriteLine($"صفحه {r["page"]} از {r["totalPages"]}، کل: {r["totalCount"]}");

foreach (var x in r["items"]!.AsArray())
{
    Console.WriteLine($"{x!["mobile"]}: {x["status"] ?? "هنوز ارسال نشده"} — {x["statusTitle"]}");
}

return 0;
// docs:end
