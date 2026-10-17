using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Extension;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/projects/{projectId}/boards/{boardId}/issues/{issueId}/comments")]
    public class CommentController(PurintifyContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetComments(int projectId, int boardId, int issueId)
        {
            if (!await dbContext.issues.AnyAsync(i => i.Id == issueId && i.ProjectId == projectId)) {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            var comments = await dbContext.comments
                .AsNoTracking()
                .Where(c => c.IssueId == issueId)
                .OrderBy(c => c.CreatedAt)
                .ThenBy(c => c.Id)
                .Select(c => new CommentDtos(
                    c.Id,
                    c.Body,
                    c.AuthorId,
                    c.ParentId,
                    c.Author.DisplayName,
                    c.Author.Initials,
                    c.Author.AvatarColor,
                    c.Replies.Select(c => new NestedCommentDto(
                        c.Id,
                        c.Body,
                        c.ParentId
                        )).ToList(),
                    c.isEdited,
                    c.CreatedAt,
                    c.UpdatedAt
                )).AsNoTracking().ToListAsync();

            return Ok(comments);
        }


        [HttpPost]
        public async Task<IActionResult> CreateComment(int projectId, int boardId, int issueId, CreateCommentDto newComment)
        {
            if (!await dbContext.issues.AnyAsync(i => i.Id == issueId && i.ProjectId == projectId)) {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            int? parentId = null;
            if (newComment.ParentId is int pid)
            {
                var parent = await dbContext.comments.AsNoTracking()
                    .Where(c => c.Id == pid && c.IssueId == issueId)
                    .Select(c => new { c.Id, c.ParentId })
                    .FirstOrDefaultAsync();

                if (parent is null)
                {
                    return BadRequest("Parent comment not found on this issue");
                }

                parentId = parent.ParentId ?? parent.Id;
            }

            var comment = new Comment
            {
                IssueId = issueId,
                AuthorId = User.GetUserId(),
                Body = newComment.Body,
                ParentId = parentId,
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
                comment.ParentId,
                comment.Author.DisplayName,
                comment.Author.Initials,
                comment.Author.AvatarColor,
                comment.Replies.Select(c => new NestedCommentDto(
                    c.Id,
                    c.Body,
                    c.ParentId
                    )).ToList(),
                comment.isEdited,
                comment.CreatedAt,
                comment.UpdatedAt
            );

            return CreatedAtAction(nameof(GetComments), new { projectId, boardId, issueId }, response);
        }

        [HttpPut("{commentId}")]
        public async Task<IActionResult> UpdateComment(int projectId, int boardId, int issueId, int commentId, UpdateCommentDto updateComment)
        {
            var comment = await dbContext.comments.FirstOrDefaultAsync(c => c.Id == commentId && c.IssueId == issueId);
            if (comment is null)
            {
               return NotFound($"Comment {commentId} not found on issue {issueId}.");
            }
                

            if (comment.AuthorId != User.GetUserId())
            {
                return Forbid();
            }

            comment.Body = updateComment.Body;
            comment.isEdited = true;
            comment.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(int projectId, int boardId, int issueId, int commentId)
        {
            var comment = await dbContext.comments.FirstOrDefaultAsync(c => c.Id == commentId && c.IssueId == issueId);
            if (comment is null)
            {
                return NotFound($"Comment {commentId} not found on issue {issueId}.");
            }

            if (comment.AuthorId != User.GetUserId())
            {
                return Forbid();
            }

            dbContext.comments.Remove(comment);
            await dbContext.SaveChangesAsync();
            return NoContent();
        } 
    }
}
