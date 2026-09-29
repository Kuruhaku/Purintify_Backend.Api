using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Projects/{projectId}/Board/{boardId}/{issueId}/Comments")]
    public class CommentController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetComments(int projectId, int boardId, int issueId, PurintifyContext dbContext)
        {
            var hasIssue = await dbContext.issues.AnyAsync(i => i.Id == issueId && i.ProjectId == projectId);

            if (!hasIssue) {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            var comments = await dbContext.comments
                .Where(c => c.IssueId == issueId)
                .OrderBy(c => c.CreatedAt)
                .ThenBy(c => c.Id)
                .Select(c => new CommentDtos(
                    c.Id,
                    c.Body,
                    c.AuthorId,
                    c.Author.DisplayName,
                    c.Author.Initials,
                    c.Author.AvatarColor,
                    c.isEdited,
                    c.CreatedAt,
                    c.UpdatedAt
                )).AsNoTracking().ToListAsync();

            return Ok(comments);
        }


        [HttpPost] 
        public async Task<IActionResult> CreateComment(int projectId, int boardId, int issueId, CreateCommentDto newComment, PurintifyContext dbContext)
        {
            var hasIssue = await dbContext.issues.AnyAsync(i => i.Id == issueId && i.ProjectId == projectId);

            if (!hasIssue)
            {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            var authorId = int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var comment = new Comment
            {
                IssueId = issueId,
                AuthorId = authorId,
                Body = newComment.Body,
                isEdited = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            dbContext.comments.Add(comment);
            await dbContext.SaveChangesAsync();
            await dbContext.Entry(comment).Reference(c => c.Author).LoadAsync();

            var response = new CommentDtos(
                comment.Id,
                comment.Body,
                comment.AuthorId,
                comment.Author.DisplayName,
                comment.Author.Initials,
                comment.Author.AvatarColor,
                comment.isEdited,
                comment.CreatedAt,
                comment.UpdatedAt
            );

            return CreatedAtAction(nameof(GetComments), new { projectId, boardId, issueId }, response);
        }

        [HttpPut("{commentId}")]
        public async Task<IActionResult> UpdateComment(int projectId, int boardId, int issueId, int commentId, UpdateCommentDto updateComment, PurintifyContext dbContext)
        {
            var comment = await dbContext.comments.FirstOrDefaultAsync(c => c.Id == commentId && c.IssueId == issueId);

            if (comment == null)
            {
                return NotFound($"Comment {commentId} not found on issue {issueId}.");
            }

            var authorId = int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
            if (comment.AuthorId != authorId)
            {
                return Forbid();
            }

            comment.Body = updateComment.Body;
            comment.isEdited = true;
            comment.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
