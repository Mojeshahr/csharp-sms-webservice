// PhonebookGroups - فهرست گروه‌های دفترچه تلفن حساب.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/phonebook-groups.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/phonebook/groups", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());
if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

foreach (var g in response["result"]!.AsArray())
{
    Console.WriteLine($"{g!["id"]}: {g["name"]}، تعداد: {g["contactCount"] ?? "نامشخص"}");
}

return 0;
// docs:end
