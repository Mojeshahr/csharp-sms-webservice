// Send - ساده‌ترین ارسال، یک متن به چند شماره با یک درخواست GET.
//
// برای آزمایش سریع خوب است. در محیط عملیاتی SendBulk را بردارید: کلید را از
// نشانی بیرون می‌برد و برای هر گیرنده شناسه پی‌گیری می‌پذیرد.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... PAYAM_RESAN_SENDER=... dotnet run examples/v3/send.cs

// docs:start
using System.Text.Json.Nodes;

var query = new Dictionary<string, string>
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")!,
    ["Sender"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER")!,
    ["Text"] = "کد تأیید شما ۱۲۳۴۵۶ است",
    ["Recipients"] = "9121112222,9121113333",
};

// FormUrlEncodedContent دقیقاً یک بار encode می‌کند. اگر متن را خودتان هم پیش
// از این UrlEncode کنید، پیامک با نویسه‌های %D8 به گوشی می‌رسد.
var url = "https://www.payam-resan.com/api/V3/Send?"
    + await new FormUrlEncodedContent(query).ReadAsStringAsync();

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var response = JsonNode.Parse(await http.GetStringAsync(url));

if (response?["Success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["ErrorCode"]}: {response?["Error"]}");
    return 1;
}

foreach (var message in response["Result"]!.AsArray())
{
    Console.WriteLine($"شناسه {message!["Id"]}");
}

return 0;
// docs:end
