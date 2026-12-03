// PhonebookGroup - ساخت گروه دفترچه تلفن.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/phonebook-group.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"),
    ["name"] = "مشتریان نمونه",
    ["note"] = "نمونه اتصال C#",
    ["iconKey"] = null,
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/phonebook/group", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());
if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

Console.WriteLine($"شناسه گروه: {response["result"]!["groupId"]}");
return 0;
// docs:end
