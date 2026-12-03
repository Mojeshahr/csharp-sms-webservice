// StatusByUserTraceId - وضعیت پیامک با شناسه‌هایی که خودتان داده‌اید.
//
// اگر UserTraceId را کلید رکورد پایگاه داده خودتان بگذارید، دیگر لازم نیست Id
// سامانه را ذخیره کنید. این متد راه امن تشخیص ارسال تکراری هم هست: بعد از قطع
// ارتباط، اول اینجا بپرسید ثبت شده یا نه.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v3/status-by-user-trace-id.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    // JsonValue.Create، نه یک آرایه با مقدار خام. شکل دوم از سریال‌ساز
    // مبتنی بر reflection رد می‌شود و در برنامه تک‌فایلی دات‌نت ۱۰ که آن
    // مسیر خاموش است، در زمان اجرا می‌شکند.
    ["UserTraceIds"] = new JsonArray(JsonValue.Create(1001L), JsonValue.Create(1002L)),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/api/V3/StatusByUserTraceId", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

foreach (var message in response["Result"]!.AsArray())
{
    // کد ۸ یعنی این شناسه در حساب شما نیست. بعد از یک timeout، همین یعنی
    // ارسال ثبت نشده و می‌توانید با خیال راحت دوباره بفرستید.
    if (message!["StatusCode"]!.GetValue<int>() == 8)
    {
        Console.WriteLine($"{message["UserTraceId"]}: ثبت نشده");
        continue;
    }

    Console.WriteLine($"{message["UserTraceId"]}: {message["Status"]}");
}

return 0;
// docs:end
