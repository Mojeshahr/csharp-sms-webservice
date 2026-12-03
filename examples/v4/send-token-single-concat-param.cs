// SendTokenSingleConcatParam - ارسال قالب با پارامترهای جداشده با ;.
//
// برای محیط عملیاتی این واریانت POST را به GET ترجیح بدهید تا کلید و پارامترها در نشانی نروند.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/send-token-single-concat-param.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["templateKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_TEMPLATE_KEY") ?? "verifycode",
    ["destination"] = 9121112222L,
    ["p"] = "123456",
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendTokenSingleConcatParam", body);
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
