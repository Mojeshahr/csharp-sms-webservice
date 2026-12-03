// SendBulk - یک متن به چند گیرنده، با شناسه پی‌گیری رشته‌ای.
//
// برای هر گیرنده UserTraceId را شناسه رکورد خودتان بگذارید تا گزارش‌گیری و retry امن باشد.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_SENDER=... dotnet run examples/v4/send-bulk.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["sender"] = long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!),
    ["text"] = "سفارش شما ثبت شد.",
    ["recipients"] = new JsonArray(
        new JsonObject { ["destination"] = 9121112222L, ["userTraceId"] = "1001" },
        new JsonObject { ["destination"] = 9121113333L, ["userTraceId"] = "1002" }),
    ["sendTime"] = null,
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendBulk", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

foreach (var message in response["result"]!.AsArray())
{
    Console.WriteLine($"{message!["userTraceId"]} => شناسه {message["id"]}، پارت: {message["parts"]}، هزینه: {message["credit"]} ریال");
}
return 0;
// docs:end
