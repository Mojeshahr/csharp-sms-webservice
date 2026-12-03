// PhonebookGroupWithContacts - ساخت گروه همراه با مخاطبان.
//
//   PAYAM_RESAN_API_KEY=... dotnet run examples/v4/phonebook-group-with-contacts.cs

// docs:start
using System.Text;
using System.Text.Json.Nodes;

var payload = new JsonObject
{
    ["apiKey"] = Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY"), ["name"] = "مشتریان نمونه",
    ["contacts"] = new JsonArray(new JsonObject { ["mobile"] = 9121112222L, ["firstName"] = "علی", ["lastName"] = "احمدی" }),
};

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
http.DefaultRequestHeaders.Add("source-app", "fsc-csharp");

var body = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
var answer = await http.PostAsync("https://www.payam-resan.com/uapi/v4/phonebook/group-with-contacts", body);
var response = JsonNode.Parse(await answer.Content.ReadAsStringAsync());

if (response?["success"]?.GetValue<bool>() != true)
{
    Console.Error.WriteLine($"ناموفق. کد {response?["errorCode"]}: {response?["error"]}");
    return 1;
}

var r = response["result"]!;
Console.WriteLine($"شناسه گروه: {r["groupId"]}");
Console.WriteLine($"ردیف‌ها: {r["totalRows"]}، درج‌شده: {r["inserted"]}");
return 0;
// docs:end
