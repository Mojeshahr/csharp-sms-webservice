// StatusById - وضعیت پیامک با شناسه‌هایی که متد ارسال برگردانده است.
//
// دسته‌ای بپرسید، نه یکی‌یکی. فاصله استعلام‌ها را هم کمتر از چند دقیقه
// نگذارید، وگرنه به خطای ۲۰ می‌خورید.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v3/status-by-id.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    // JsonValue.Create، نه یک آرایه با مقدار خام. شکل دوم از سریال‌ساز
    // مبتنی بر reflection رد می‌شود و در برنامه تک‌فایلی دات‌نت ۱۰ که آن
    // مسیر خاموش است، در زمان اجرا می‌شکند.
    ["Ids"] = new JsonArray(JsonValue.Create(9903211L), JsonValue.Create(9903212L)),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/api/V3/StatusById", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

// شرط را روی StatusCode بگذارید، نه روی متن Status. این پنج کد یعنی هنوز در
// راه است و باید بعداً دوباره استعلام کنید، نه اینکه دوباره بفرستید.
var pending = new HashSet<int> { 0, 1, 2, 3, 10 };

foreach (var message in response["Result"]!.AsArray())
{
    var code = message!["StatusCode"]!.GetValue<int>();
    var again = pending.Contains(code) ? " (بعداً دوباره بپرسید)" : "";
    Console.WriteLine($"{message["Id"]}: {message["Status"]}{again}");
}

return 0;
// docs:end
