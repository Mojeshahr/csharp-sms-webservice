// CampaignDraftFinalize - نهایی‌کردن پیش‌نویس کمپین.
//
// شناسه کمپین را از CampaignDraft یا CampaignSubmit بگیرید.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_CAMPAIGN_ID=... dotnet run examples/v4/campaign-draft-finalize.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["campaignId"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_CAMPAIGN_ID"),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/draft/finalize", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

var r = response["result"]!;
Console.WriteLine($"کمپین: {r["campaignId"]}");
Console.WriteLine($"وضعیت: {r["status"]} — {r["statusTitle"]}");
Console.WriteLine($"زمان ارسال: {r["scheduledAt"] ?? "در پاسخ مشخص نشده"}");

return 0;
// docs:end
