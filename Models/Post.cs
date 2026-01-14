namespace MvcMovie.Models;

public class Post

{

    public int Id { get; set; }

    public int UserId { get; set; }



    public string ImagePath { get; set; } = "";

    public string Caption { get; set; } = "";



    public DateTime CreatedAt { get; set; } = DateTime.Now;

}