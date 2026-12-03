// SendOtp - ارسال کد یک‌بارمصرف با متن ثابت سامانه.
//
// کد باید چهار تا هشت رقم باشد؛ برای متن و قالب سفارشی از متدهای token استفاده کنید.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/send-otp.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["destination"] = 9121112222L,
    ["code"] = "123456",
    ["userTraceId"] = "1001",
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendOtp", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

foreach (var message in response["result"]!.AsArray())
{
    Console.WriteLine($"{message!["userTraceId"]} => شناسه {message["id"]}، خط: {message["sender"]}، متن نهایی: {message["finalText"]}");
}
return 0;
// docs:end
