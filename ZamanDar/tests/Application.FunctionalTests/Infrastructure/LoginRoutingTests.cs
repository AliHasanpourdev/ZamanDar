using System.Net;
using System.Text.RegularExpressions;
using Project = ZamanDar.Domain.Entities.Project;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.FunctionalTests.Infrastructure;

public class LoginRoutingTests : TestBase
{
    [Test]
    public async Task Preferences_EnglishAndDark_PersistAcrossPages()
    {
        using var client = FunctionalTestSetup.CreateClient();
        var about = await client.GetStringAsync("/About");
        var token = Regex.Match(about, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        using var fields = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["language"] = "en-US",
            ["theme"] = "dark",
            ["returnUrl"] = "/About",
            ["__RequestVerificationToken"] = token
        });
        using var saved = await client.PostAsync("/Preferences", fields);
        saved.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        saved.Headers.Location?.OriginalString.ShouldBe("/About");
        (await client.GetStringAsync("/About")).ShouldContain("<h1>About</h1>");
        var login = await client.GetStringAsync("/Login");
        login.ShouldContain("lang=\"en\" dir=\"ltr\" data-theme=\"dark\"");
        login.ShouldContain("<h1>Sign in</h1>");
    }

    [Test]
    public async Task SignIn_ValidCredentials_OpensHomeWithGroupLinks()
    {
        const string email = "login-routing@example.test";
        const string password = "Testing1234!";
        var userId = int.Parse(await TestApp.RunAsUserAsync(email, password, []));
        var group = new Project { OwnerId = userId, Name = "Routing test group" };
        await TestApp.AddAsync(group);
        var task = new TaskEntity
        {
            ProjectId = group.Id, CreatorId = userId, Title = "Today's routing task",
            Description = "Inspector verification", DueAt = DateTimeOffset.UtcNow
        };
        await TestApp.AddAsync(task);
        using var client = FunctionalTestSetup.CreateClient();

        var loginPage = await client.GetStringAsync("/Login");
        var token = Regex.Match(loginPage, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        token.ShouldNotBeNullOrEmpty();
        using var fields = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.Email"] = email,
            ["Input.Password"] = password,
            ["__RequestVerificationToken"] = token
        });

        using var signedIn = await client.PostAsync("/Login", fields);
        signedIn.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        signedIn.Headers.Location?.OriginalString.ShouldBe("/");

        var home = await client.GetStringAsync("/");
        home.ShouldContain("<html lang=\"fa\" dir=\"rtl\"");
        WebUtility.HtmlDecode(home).ShouldContain("<h1>امروز</h1>");
        home.ShouldContain($"href=\"/groups/{group.Id}\"");
        WebUtility.HtmlDecode(home).ShouldContain(task.Title);
        var inspector = await client.GetStringAsync($"/?view=today&openTask={task.Id}");
        inspector.ShouldContain("id=\"task-inspector\"");
        inspector.ShouldContain("Inspector verification");
        var groupPage = await client.GetStringAsync($"/groups/{group.Id}");
        groupPage.ShouldContain("Routing test group");
    }
}
