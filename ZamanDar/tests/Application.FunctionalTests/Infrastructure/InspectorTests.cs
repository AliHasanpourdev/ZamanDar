using System.Net;
using System.Text.RegularExpressions;
using ZamanDar.Application.Features.Tasks.Queries.GetAll;
using Project = ZamanDar.Domain.Entities.Project;
using Reminder = ZamanDar.Domain.Entities.Reminder;
using TaskDependency = ZamanDar.Domain.Entities.TaskDependency;
using TaskEntity = ZamanDar.Domain.Entities.Task;
using TaskTag = ZamanDar.Domain.Entities.TaskTag;
using WorkStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.FunctionalTests.Infrastructure;

public class InspectorTests : TestBase
{
    [Test]
    public async Task Inspector_UpdatesTaskDetails_PersistsDependenciesSubtasksTagsAndReminder()
    {
        const string email = "inspector@example.test";
        const string password = "Testing1234!";
        var owner = int.Parse(await TestApp.RunAsUserAsync(email, password, []));
        var project = new Project { OwnerId = owner, Name = "Inspector project" };
        await TestApp.AddAsync(project);
        using var client = FunctionalTestSetup.CreateClient();
        var login = await client.GetStringAsync("/Login");
        using var signedIn = await Post("/Login", Token(login), ("Input.Email", email), ("Input.Password", password));
        signedIn.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        (await client.GetStringAsync("/")).ShouldContain("preview-label");
        (await TestApp.CountAsync<TaskEntity>()).ShouldBe(0);

        var parent = await AddTask("Parent");
        var child = await AddTask("Child", parent.Id);
        var grandchild = await AddTask("Grandchild", child.Id);
        var prerequisite = await AddTask("Prerequisite");
        var path = $"/groups/{project.Id}";
        var token = Token(await client.GetStringAsync(path + $"?openTask={parent.Id}"));

        await Save(child.Id, "SetDependency", ("prerequisiteId", prerequisite.Id.ToString()));
        (await TestApp.FindAsync<TaskDependency>(child.Id, prerequisite.Id)).ShouldNotBeNull();
        using var cyclic = await Post(path + $"?handler=SetDependency&taskId={prerequisite.Id}", token,
            ("prerequisiteId", child.Id.ToString()));
        cyclic.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await TestApp.FindAsync<TaskDependency>(prerequisite.Id, child.Id)).ShouldBeNull();
        using var blocked = await Post(path + $"?handler=CompleteSubtasks&taskId={parent.Id}", token);
        blocked.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await TestApp.FindAsync<TaskEntity>(grandchild.Id))!.Status.ShouldBe(WorkStatus.Todo);
        await Save(child.Id, "SetDependency", ("prerequisiteId", prerequisite.Id.ToString()), ("remove", "true"));
        await Save(parent.Id, "CompleteSubtasks");
        (await TestApp.FindAsync<TaskEntity>(child.Id))!.Status.ShouldBe(WorkStatus.Done);
        (await TestApp.FindAsync<TaskEntity>(grandchild.Id))!.Status.ShouldBe(WorkStatus.Done);
        (await TestApp.FindAsync<TaskEntity>(parent.Id))!.Status.ShouldBe(WorkStatus.Todo);

        await Save(parent.Id, "CreateTaskTag", ("name", "Inspector test tag"));
        (await TestApp.CountAsync<TaskTag>()).ShouldBe(1);
        var inspector = await client.GetStringAsync(path + $"?openTask={parent.Id}");
        inspector.ShouldContain("Inspector test tag");

        await Save(parent.Id, "SaveTask", ("input.Title", "Parent"), ("input.DueDate", "2027-01-01"),
            ("input.DueTime", "14:30"), ("input.MinutesBeforeDue", "10"));
        (await TestApp.CountAsync<Reminder>()).ShouldBe(1);
        var tasks = await TestApp.SendAsync(new GetAllTasksQuery());
        var scheduled = tasks.Single(task => task.Id == parent.Id);
        scheduled.RemindAt.ShouldBe(new DateTimeOffset(2027, 1, 1, 14, 20, 0, TimeSpan.Zero));
        scheduled.MinutesBeforeDue.ShouldBe(10);

        async Task Save(int taskId, string handler, params (string Name, string Value)[] fields)
        {
            using var response = await Post(path + $"?handler={handler}&taskId={taskId}", token, fields);
            response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        }

        async Task<TaskEntity> AddTask(string name, int? parentId = null)
        {
            var task = new TaskEntity { Title = name, ProjectId = project.Id, CreatorId = owner, ParentTaskId = parentId };
            await TestApp.AddAsync(task);
            return task;
        }

        async Task<HttpResponseMessage> Post(string url, string csrf, params (string Name, string Value)[] fields)
        {
            using var form = new FormUrlEncodedContent(fields.Append(("__RequestVerificationToken", csrf))
                .Select(field => KeyValuePair.Create(field.Item1, field.Item2)));
            return await client.PostAsync(url, form);
        }
    }

    private static string Token(string page) =>
        Regex.Match(page, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
}
