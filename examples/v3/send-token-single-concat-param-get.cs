// SendTokenSingleConcatParam با GET - همان ارسال قالب، با ورودی در نشانی.
//
// برای آزمایش دستی مناسب است، برای محیط عملیاتی نه: در GET هم کلید حساب و هم
// مقدار رمز یک‌بارمصرف داخل نشانی می‌نشینند و در لاگ وب‌سرور و هدر Referer
// ثبت می‌شوند. واریانت POST را بردارید.
//
// جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
// خودتان اجرا کنید.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v3/send-token-single-concat-param-get.cs

// مقدارهای قالب به ترتیب جای‌گاه در رشته p با جداکننده ; قرار می‌گیرند.
// مقدار اول بارکد {1} است و مقدار دوم شهر {2}، نه ترتیب ظاهرشان در متن قالب.

// docs:start
using System.Text.Json.Nodes;

var query = new Dictionary<string, string>
{
    ["ApiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")!,
    ["TemplateKey"] = "postcode",
    ["Destination"] = "9121112222",
    ["p"] = "BARCODE-AAA;شیراز",
};

var url = "https://www.payam-resan.com/api/V3/SendTokenSingleConcatParam?"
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
    Console.WriteLine($"شناسه {message!["Id"]}، متن نهایی: {message["FinalText"]}");
}

return 0;
// docs:end
