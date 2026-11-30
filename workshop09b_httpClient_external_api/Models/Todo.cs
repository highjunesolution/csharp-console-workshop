using System;

namespace workshop09b_httpClient_external_api.Models;

public class Todo
{
    public int UserId {get; set;}
    public int Id {get; set;}
    public string Title {get; set;} = string.Empty;
    public bool Completed {get; set;}
}
