using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZamanDar.Domain.Constants;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Infrastructure.Data;

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
        await initialiser.SeedAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    // Parts of the schema that EF Core cannot express in the model: plpgsql triggers and the
    // full-text GIN index. They are created after EnsureCreated and are idempotent.
    private const string SupportingSql = """
        CREATE OR REPLACE FUNCTION set_updated_at() RETURNS trigger
        LANGUAGE plpgsql AS $$
        BEGIN
            NEW.updated_at := now();
            RETURN NEW;
        END;
        $$;

        DROP TRIGGER IF EXISTS trg_users_updated_at ON users;
        CREATE TRIGGER trg_users_updated_at BEFORE UPDATE ON users
            FOR EACH ROW EXECUTE FUNCTION set_updated_at();

        DROP TRIGGER IF EXISTS trg_projects_updated_at ON projects;
        CREATE TRIGGER trg_projects_updated_at BEFORE UPDATE ON projects
            FOR EACH ROW EXECUTE FUNCTION set_updated_at();

        DROP TRIGGER IF EXISTS trg_tasks_updated_at ON tasks;
        CREATE TRIGGER trg_tasks_updated_at BEFORE UPDATE ON tasks
            FOR EACH ROW EXECUTE FUNCTION set_updated_at();

        DROP TRIGGER IF EXISTS trg_comments_updated_at ON comments;
        CREATE TRIGGER trg_comments_updated_at BEFORE UPDATE ON comments
            FOR EACH ROW EXECUTE FUNCTION set_updated_at();

        CREATE OR REPLACE FUNCTION sync_task_completed_at() RETURNS trigger
        LANGUAGE plpgsql AS $$
        BEGIN
            IF NEW.status = 'done' THEN
                NEW.completed_at := COALESCE(NEW.completed_at, now());
            ELSE
                NEW.completed_at := NULL;
            END IF;
            RETURN NEW;
        END;
        $$;

        DROP TRIGGER IF EXISTS trg_tasks_completed_at ON tasks;
        CREATE TRIGGER trg_tasks_completed_at BEFORE INSERT OR UPDATE OF status, completed_at ON tasks
            FOR EACH ROW EXECUTE FUNCTION sync_task_completed_at();

        CREATE INDEX IF NOT EXISTS ix_tasks_fts ON tasks
            USING GIN (to_tsvector('simple', coalesce(title, '') || ' ' || coalesce(description, '')));

        ALTER TABLE tasks ADD COLUMN IF NOT EXISTS color varchar(7);
        ALTER TABLE reminders ADD COLUMN IF NOT EXISTS minutes_before_due integer;
        CREATE TABLE IF NOT EXISTS task_dependencies (
            task_id integer NOT NULL CONSTRAINT fk_task_dependencies_task REFERENCES tasks(id) ON DELETE CASCADE,
            prerequisite_id integer NOT NULL CONSTRAINT fk_task_dependencies_prerequisite REFERENCES tasks(id) ON DELETE CASCADE,
            CONSTRAINT pk_task_dependencies PRIMARY KEY (task_id, prerequisite_id),
            CONSTRAINT ck_task_dependencies_distinct CHECK (task_id <> prerequisite_id)
        );
        CREATE INDEX IF NOT EXISTS ix_task_dependencies_prerequisite ON task_dependencies (prerequisite_id);
        DO $$
        BEGIN
            IF NOT EXISTS (SELECT FROM pg_constraint WHERE conrelid = 'tasks'::regclass AND conname = 'ck_tasks_color') THEN
                ALTER TABLE tasks ADD CONSTRAINT ck_tasks_color CHECK (color IS NULL OR color ~ '^#[0-9A-Fa-f]{{6}}$');
            END IF;
        END;
        $$;
        """;

    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;

    public ApplicationDbContextInitialiser(
        ILogger<ApplicationDbContextInitialiser> logger,
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<int>> roleManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            // See https://jasontaylor.dev/ef-core-database-initialisation-strategies
            await _context.Database.EnsureCreatedAsync();
            await _context.Database.ExecuteSqlRawAsync(SupportingSql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        // Default roles
        var administratorRole = new IdentityRole<int>(Roles.Administrator);

        if (_roleManager.Roles.All(r => r.Name != administratorRole.Name))
        {
            await _roleManager.CreateAsync(administratorRole);
        }

        // Default users
        var administrator = new ApplicationUser { UserName = "administrator@localhost", Email = "administrator@localhost" };

        if (_userManager.Users.All(u => u.UserName != administrator.UserName))
        {
            await _userManager.CreateAsync(administrator, "Administrator1!");
            if (!string.IsNullOrWhiteSpace(administratorRole.Name))
            {
                await _userManager.AddToRolesAsync(administrator, new[] { administratorRole.Name });
            }
        }
    }
}
