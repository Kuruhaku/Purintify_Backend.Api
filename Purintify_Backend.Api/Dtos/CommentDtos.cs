namespace Purintify_Backend.Api.Dtos;

public record CommentDtos(
    int Id,
    string Body, 
    int AuthorId,
    int? ParentId,
    string AuthorName,
    string AuthorInitials,
    string AuthorColor,
    List<RepliesDtos>? SubComment,
    bool IsEdited,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record RepliesDtos(
    int Id,
    string Body,
    int? ParentId,
    int AuthorId,
    string AuthorName,
    string AuthorInitials,
    string AuthorColor,
    bool IsEdited,
    DateTime CreatedAt
);

public record CreateCommentDto(
    string Body,  
    int? ParentId
);

public record ShowCommentDto(
    int Id,
    string Body,
    int AuthorId,
    int? ParentId,
    string AuthorName
);

public record UpdateCommentDto(
    string Body
);
