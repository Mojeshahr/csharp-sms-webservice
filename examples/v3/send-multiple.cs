// SendMultiple - متن و خط فرستنده جدا برای هر گیرنده.
//
// برای پیام‌های شخصی‌سازی‌شده که با یک قالب ثابت پوشش داده نمی‌شوند. برخلاف
// SendBulk، اینجا Text و Sender در سطح هر گیرنده تعریف می‌شوند.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_SENDER=... dotnet run examples/v3/send-multiple.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var sender = long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!);

var payload = new JsonObject
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["Recipients"] = new JsonArray
    {
        new JsonObject
        {
            ["Sender"] = sender,
            ["Destination"] = 9121112222L,
            ["Text"] = "آقای محمدی، سفارش شما ارسال شد.",
            ["UserTraceId"] = 1001L,
        },
        new JsonObject
        {
            ["Sender"] = sender,
            ["Destination"] = 9121113333L,
            ["Text"] = "خانم رضایی، سفارش شما ارسال شد.",
            ["UserTraceId"] = 1002L,
        },
    },
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/api/V3/SendMultiple", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

foreach (var message in response["Result"]!.AsArray())
{
    Console.WriteLine($"{message!["UserTraceId"]} => شناسه {message["Id"]}");
}

return 0;
// docs:end
