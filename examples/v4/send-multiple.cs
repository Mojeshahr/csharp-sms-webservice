// SendMultiple - متن و خط فرستنده جدا برای هر گیرنده.
//
// حداکثر ۹۹ گیرنده بفرستید و UserTraceId را از پایگاه داده خودتان انتخاب کنید.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_SENDER=... dotnet run examples/v4/send-multiple.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["recipients"] = new JsonArray(
        new JsonObject
        {
            ["sender"] = long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!),
            ["destination"] = 9121112222L,
            ["text"] = "آقای محمدی، سفارش شما ارسال شد.",
            ["userTraceId"] = "1001",
        },
        new JsonObject
        {
            ["sender"] = long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!),
            ["destination"] = 9121113333L,
            ["text"] = "خانم رضایی، سفارش شما ارسال شد.",
            ["userTraceId"] = "1002",
        }),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendMultiple", body);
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
