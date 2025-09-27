public class ReviewItemViewModel
{
    public string AdTitle { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CommentsViewModel
{
    public List<ReviewItemViewModel> UserComments { get; set; } = new();
    public List<ReviewItemViewModel> HostComments { get; set; } = new();
}