using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Models;
using System.Reflection;

namespace Purintify_Backend.Api.Contexts
{
    public class PurintifyContext(DbContextOptions<PurintifyContext> options)
        : DbContext(options)
    {
        public DbSet<User> users => Set<User>();

        public DbSet<Project> projects => Set<Project>();

        public DbSet<ProjectMember> projectMembers => Set<ProjectMember>();
        
        public DbSet<Team> teams => Set<Team>();

        public DbSet<Boards> boards => Set<Boards>();
        
        public DbSet<Sprints> sprints => Set<Sprints>();

        public DbSet<Issue> issues => Set<Issue>();
        
        public DbSet<Labels> labels => Set<Labels>();
        
        public DbSet<IssueLabels> issueLabels => Set<IssueLabels>();

        public DbSet<IssueHistory> issueHistories => Set<IssueHistory>();
        
        public DbSet<Worklog> workllogs => Set<Worklog>();

        public DbSet<Comment> comments => Set<Comment>();

        // Apply Model Config
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
