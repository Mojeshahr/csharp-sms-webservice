// TokenList - قالب‌های حساب، با کلید و متن و وضعیت تأییدشان.
//
// برای پیدا کردن TemplateKey که متدهای ارسال قالب لازم دارند. این متد هم مثل
// AccountInfo از بررسی اعتبار معاف است.
//
// روی سرور آزمایشی پیاده نشده و ۴۰۴ می‌دهد؛ همین متد را از سرور عملیاتی صدا
// بزنید، چیزی نمی‌فرستد و اعتباری مصرف نمی‌کند.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v3/token-list.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/api/V3/TokenList", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

foreach (var template in response["Result"]!.AsArray())
{
    var sendable = template!["Status"]!.GetValue<int>() == 2 ? "قابل ارسال" : "قابل ارسال نیست";
    Console.WriteLine($"{template["Key"]} ({sendable}): {template["TextTemplate"]}");
}

return 0;
// docs:end
