namespace Purintify_Backend.Api.Dtos;

public record CommentDtos(
    int Id,
    string Body, 
    int AuthorId,
    int? ParentId,
    string AuthorName,
    string AuthorInitials,
    string AuthorColor,
    List<NestedCommentDto> SubComment,
    bool IsEdited,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record NestedCommentDto(
    int Id,
    string Body,
    int? ParentId
);

public record CreateCommentDto(
    string Body,  
    int? ParentId
);

public record UpdateCommentDto(
    string Body
);
