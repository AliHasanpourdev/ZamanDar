using System.Net;
using System.Text.RegularExpressions;
using Project = ZamanDar.Domain.Entities.Project;

namespace ZamanDar.Application.FunctionalTests.Infrastructure;

public class LoginRoutingTests : TestBase
{
    [Test]
    public async Task SignIn_ValidCredentials_OpensHomeWithGroupLinks()
    {
        const string email = "login-routing@example.test";
        const string password = "Testing1234!";
        var userId = int.Parse(await TestApp.RunAsUserAsync(email, password, []));
        var group = new Project { OwnerId = userId, Name = "Routing test group" };
        await TestApp.AddAsync(group);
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
        home.ShouldContain("<h1>Home</h1>");
        home.ShouldContain($"href=\"/groups/{group.Id}\"");
        var groupPage = await client.GetStringAsync($"/groups/{group.Id}");
        groupPage.ShouldContain("Routing test group");
    }
}
