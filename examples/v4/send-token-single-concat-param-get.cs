// SendTokenSingleConcatParam با GET - پارامترهای قالب در رشته P داخل نشانی.
//
// برای محیط عملیاتی POST را ترجیح بدهید: کلید و پارامترها در GET داخل نشانی و لاگ وب‌سرور می‌روند.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/send-token-single-concat-param-get.cs

// docs:start
using System.Text.Json.Nodes;

var query = new Dictionary<string, string>
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")!,
    ["TemplateKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_TEMPLATE_KEY") ?? "verifycode",
    ["Destination"] = "9121112222",
    ["P"] = "123456",
};

var url = "https://www.payam-resan.com/uapi/v4/SendTokenSingleConcatParam?"
    + await new FormUrlEncodedContent(query).ReadAsStringAsync();

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var answer = await http.GetAsync(url);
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
