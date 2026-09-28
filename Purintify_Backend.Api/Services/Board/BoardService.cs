using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Services.Board;

public interface IBoardService
{
    Task<Boards?> GetBoardAsync(int projectId, int boardId);
    Task<Sprints?> GetActiveSprint(int boardId);
}

public class BoardService(PurintifyContext db) : IBoardService
{
    public Task<Boards?> GetBoardAsync(int projectId, int boardId) =>
        db.boards.AsNoTracking()
        .FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);
    
    public Task<Sprints?> GetActiveSprint(int boardId) => 
        db.sprints.AsNoTracking()
        .FirstOrDefaultAsync(s => s.BoardId == boardId && s.State == "active");
}

