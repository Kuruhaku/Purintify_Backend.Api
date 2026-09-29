namespace Purintify_Backend.Api.Dtos;

public record CommentDtos(
    int Id,
    string Body, 
    int AuthorId,
    string AuthorName,
    string AuthorInitials,
    string AuthorColor,
    bool IsEdited,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateCommentDto(
    string Body   
);

public record UpdateCommentDto(
    string Body
);
