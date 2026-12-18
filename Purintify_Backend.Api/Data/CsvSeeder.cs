using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Data
{
    public static class CsvSeeder
    {
        private static readonly string[] SequenceTables =
        [
            "users", "projects", "project_members", "teams", "boards", "sprints",
            "labels", "issues", "comments", "issue_history", "worklogs"
        ];

        public static async Task SeedAsync(PurintifyContext db, string contentRootPath)
        {
            if (await db.users.AnyAsync())
                return;

            var seedDir = Path.Combine(contentRootPath, "Data", "SeedData");

            await using var tx = await db.Database.BeginTransactionAsync();

            await Load(db, db.users, seedDir, r => new User
            {
                Id = Int(r, "Id"),
                Email = Str(r, "Email")!,
                Username = Str(r, "Username")!,
                PasswordHash = Str(r, "PasswordHash")!,
                DisplayName = Str(r, "DisplayName")!,
                ImageUrl = Str(r, "ImageUrl"),
                IsActive = Int(r, "IsActive") == 1,
                AvatarColor = Str(r, "AvatarColor") ?? "#64748B",
                CreatedAt = Date(r, "CreatedAt"),
                UpdatedAt = Date(r, "UpdatedAt"),
            });

            await Load(db, db.projects, seedDir, r => new Project
            {
                Id = Int(r, "Id"),
                ProjectKey = Str(r, "ProjectKey")!,
                Name = Str(r, "Name")!,
                Description = Str(r, "Description"),
                ProjectType = Str(r, "ProjectType")!,
                LeadId = Int(r, "LeadId"),
                OwnerId = Int(r, "OwnerId"),
                CreatedAt = Date(r, "CreatedAt"),
                UpdatedAt = Date(r, "UpdatedAt"),
            });

            await Load(db, db.teams, seedDir, r => new Team
            {
                Id = Int(r, "Id"),
                ProjectId = Int(r, "ProjectId"),
                Name = Str(r, "Name")!,
            });

            await Load(db, db.projectMembers, seedDir, r => new ProjectMember
            {
                Id = Int(r, "Id"),
                ProjectId = Int(r, "ProjectId"),
                UserId = Int(r, "UserId"),
                Role = ParseEnum<ProjectRole>(Str(r, "Role")!),
                TeamId = NullableInt(r, "TeamId"),
                JoinedAt = Date(r, "JoinedAt"),
            });

            await Load(db, db.boards, seedDir, r => new Boards
            {
                Id = Int(r, "Id"),
                ProjectId = Int(r, "ProjectId"),
                Name = Str(r, "Name")!,
                BoardType = Str(r, "BoardType")!,
                CreatedAt = Date(r, "CreatedAt"),
            });

            await Load(db, db.sprints, seedDir, r => new Sprints
            {
                Id = Int(r, "Id"),
                BoardId = Int(r, "BoardId"),
                Name = Str(r, "Name")!,
                Goal = Str(r, "Goal"),
                State = Str(r, "State")!,
                StartDate = NullableDate(r, "StartDate"),
                EndDate = NullableDate(r, "EndDate"),
                CompleteDate = NullableDate(r, "CompleteDate"),
            });

            await Load(db, db.labels, seedDir, r => new Labels
            {
                Id = Int(r, "Id"),
                ProjectId = Int(r, "ProjectId"),
                Name = Str(r, "Name")!,
            });

            await Load(db, db.issues, seedDir, r => new Issue
            {
                Id = Int(r, "Id"),
                ProjectId = Int(r, "ProjectId"),
                BoardId = NullableInt(r, "BoardId"),
                IssueKey = Str(r, "IssueKey")!,
                IssueType = ParseEnum<IssueType>(Str(r, "IssueType")!),
                ParentId = NullableInt(r, "ParentId"),
                Title = Str(r, "Title")!,
                Description = Str(r, "Description"),
                Status = ParseEnum<IssueStatus>(Str(r, "Status")!),
                Priority = string.IsNullOrEmpty(Str(r, "Priority"))
                    ? null
                    : ParseEnum<IssuePriority>(Str(r, "Priority")!),
                ReporterId = NullableInt(r, "ReporterId"),
                AssigneeId = NullableInt(r, "AssigneeId"),
                TeamId = NullableInt(r, "TeamId"),
                SprintId = NullableInt(r, "SprintId"),
                StoryPoints = NullableDecimal(r, "StoryPoints"),
                StartDate = NullableDate(r, "StartDate"),
                DueDate = NullableDate(r, "DueDate"),
                ResolvedAt = NullableDate(r, "ResolvedAt"),
                CreatedAt = Date(r, "CreatedAt"),
                UpdateAt = Date(r, "UpdateAt"),
            });

            await Load(db, db.comments, seedDir, r => new Comment
            {
                Id = Int(r, "Id"),
                IssueId = Int(r, "IssueId"),
                AuthorId = Int(r, "AuthorId"),
                ParentId = NullableInt(r, "ParentId"),
                Body = Str(r, "Body")!,
                isEdited = Int(r, "isEdited") == 1,
                CreatedAt = Timestamp(r, "CreatedAt"),
                UpdatedAt = Timestamp(r, "UpdatedAt"),
            });

            await Load(db, db.issueLabels, seedDir, r => new IssueLabels
            {
                IssueId = Int(r, "IssueId"),
                LabelId = Int(r, "LabelId"),
            });

            await Load(db, db.issueHistories, seedDir, r => new IssueHistory
            {
                Id = Int(r, "Id"),
                IssueId = Int(r, "IssueId"),
                ChangedById = Int(r, "ChangedById"),
                Fieldname = Str(r, "Fieldname")!,
                OldValue = Str(r, "OldValue"),
                NewValue = Str(r, "NewValue"),
                ChangedAt = Date(r, "ChangedAt"),
            });

            await Load(db, db.workllogs, seedDir, r => new Worklog
            {
                Id = Int(r, "Id"),
                IssueId = Int(r, "IssueId"),
                UserId = Int(r, "UserId"),
                TimeSpent = Int(r, "TimeSpent"),
                StartedAt = Date(r, "StartedAt"),
                Comment = Str(r, "Comment"),
            });

            await ResetSequencesAsync(db);
            await tx.CommitAsync();
        }


        private static async Task ResetSequencesAsync(PurintifyContext db)
        {
            if (!db.Database.IsNpgsql()) return;

            foreach (var table in SequenceTables)
            {
#pragma warning disable EF1002 
                await db.Database.ExecuteSqlRawAsync(
                    $"SELECT setval(pg_get_serial_sequence('\"{table}\"', 'Id'), COALESCE(MAX(\"Id\"), 0) + 1, false) FROM \"{table}\"");
#pragma warning restore EF1002
            }
        }

        private static async Task Load<T>(
            PurintifyContext db,
            DbSet<T> set,
            string seedDir,
            Func<Dictionary<string, string>, T> map) where T : class
        {
            var path = Path.Combine(seedDir, $"{typeof(T).Name}.csv");
            var rows = ReadRows(path);

            foreach (var r in rows)
                set.Add(map(r));

            await db.SaveChangesAsync();
        }

        private static List<Dictionary<string, string>> ReadRows(string path)
        {
            var lines = File.ReadAllLines(path);
            if (lines.Length == 0) return new();

            var headers = lines[0].Split('\t');
            var rows = new List<Dictionary<string, string>>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var values = lines[i].Split('\t');
                var row = new Dictionary<string, string>();
                for (int c = 0; c < headers.Length && c < values.Length; c++)
                    row[headers[c]] = values[c];

                rows.Add(row);
            }
            return rows;
        }

        private static string? Str(Dictionary<string, string> row, string key)
        {
            if (!row.TryGetValue(key, out var val)) return null;
            val = val.Trim();
            return (val == "(null)" || val.Length == 0) ? null : val;
        }

        private static int Int(Dictionary<string, string> row, string key) =>
            int.Parse(Str(row, key)!, CultureInfo.InvariantCulture);

        private static int? NullableInt(Dictionary<string, string> row, string key)
        {
            var v = Str(row, key);
            return v is null ? null : int.Parse(v, CultureInfo.InvariantCulture);
        }

        private static decimal? NullableDecimal(Dictionary<string, string> row, string key)
        {
            var v = Str(row, key);
            return v is null ? null : decimal.Parse(v, CultureInfo.InvariantCulture);
        }

        private static DateOnly Date(Dictionary<string, string> row, string key) =>
            DateOnly.Parse(Str(row, key)!, CultureInfo.InvariantCulture);

        private static DateOnly? NullableDate(Dictionary<string, string> row, string key)
        {
            var v = Str(row, key);
            return v is null ? null : DateOnly.Parse(v, CultureInfo.InvariantCulture);
        }

        private static DateTime Timestamp(Dictionary<string, string> row, string key) =>
            DateTime.SpecifyKind(
                DateTime.Parse(Str(row, key)!, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal),
                DateTimeKind.Utc);

        private static TEnum ParseEnum<TEnum>(string value) where TEnum : struct, Enum =>
            Enum.Parse<TEnum>(value, ignoreCase: true);
    }
}