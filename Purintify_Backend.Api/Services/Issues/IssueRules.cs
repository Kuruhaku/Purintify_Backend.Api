using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Services.Issues
{
    public static class IssueRules
    {
        public static bool IsValidParent(IssueType child, IssueType parent) => child switch
        {
            IssueType.Epic => false,
            IssueType.Story or IssueType.Task or IssueType.Bug => parent == IssueType.Epic,
            IssueType.Subtask => parent is IssueType.Story or IssueType.Task or IssueType.Bug,
            _ => false
        };
    }
}
