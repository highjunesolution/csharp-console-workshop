using System;

namespace workshop08b_nullable_file_json.Models;

public class Todo
{
    public int UserId {get;set;}
    public int Id {get; set;}
    public string Title {get; set;} = string.Empty;
    public bool Completed {get; set;}
}
