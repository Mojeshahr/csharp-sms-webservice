// SendTokenMulti - یک قالب، چند گیرنده، مقادیر متفاوت.
//
// پارامترها اینجا آرایه‌اند، نه p1 تا p10. درایه اول به {1} می‌نشیند، دومی به
// {2} و همین‌طور تا آخر: ترتیب از شماره جای‌گاه می‌آید، نه از جایی که در متن
// قالب دیده می‌شود.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v3/send-token-multi.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

// قالب نمونه: «مرسوله شما از {2} تحویل پست شد. بارکد مرسوله پستی: {1}»
var payload = new JsonObject
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["TemplateKey"] = "postcode",
    ["Recipients"] = new JsonArray
    {
        new JsonObject
        {
            ["Destination"] = 9121112222L,
            ["UserTraceId"] = 1001L,
            ["Parameters"] = new JsonArray(JsonValue.Create("BARCODE-AAA"), JsonValue.Create("شیراز")),
        },
        new JsonObject
        {
            ["Destination"] = 9121113333L,
            ["UserTraceId"] = 1002L,
            ["Parameters"] = new JsonArray(JsonValue.Create("BARCODE-BBB"), JsonValue.Create("تبریز")),
        },
    },
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/api/V3/SendTokenMulti", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

foreach (var message in response["Result"]!.AsArray())
{
    Console.WriteLine($"{message!["UserTraceId"]} => {message["FinalText"]}");
}

return 0;
// docs:end
