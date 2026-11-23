public class Video

{

    // Attributes

    private string _title;

    private string _author;

    private int _length;

    private List<Comment> _comments;

    // Constructor

    public Video(string title, string author, int length)

    {

        _title = title;

        _author = author;

        _length = length;

        _comments = new List<Comment>();

    }

    // Methods

    public void AddComment(Comment comment)

    {

        _comments.Add(comment);

    }

    public int NumberOfComments()

    {

        return _comments.Count;

    }

    public void DisplayVideo()

    {

        Console.WriteLine($"Title: {_title}");

        Console.WriteLine();

        Console.WriteLine($"Author: {_author}");

        Console.WriteLine();

        Console.WriteLine($"Length: {_length} seconds");

        Console.WriteLine();

        Console.WriteLine($"Comments: {NumberOfComments()}");

        Console.WriteLine();

        foreach (Comment comment in _comments)
        {
            comment.DisplayComment();
        }

        Console.WriteLine();

    }
    
}