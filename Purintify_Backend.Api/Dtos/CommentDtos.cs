namespace Purintify_Backend.Api.Dtos;

public record CommentDto(
    int Id,
    string Body, 
    int AuthorId,
    string AuthorName,
    string AuthorInitials,
    string AuthorColor,
    bool IsEdited,
    DateTime CreatedAt,
    DateTime UpdateAt
);

public record CreateCommentDto(
    string Body   
);

public record UpdateCommentDto(
    string Body
);
