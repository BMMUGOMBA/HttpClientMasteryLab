namespace AsyncMasteryLab.Models;

public class RequestResult
{
    public string Endpoint {get; set;} = "";
    public int? StatusCode {get;set;}
    public string? ReasonPhrase {get;set;}
    public string Body {get;set;} ="";
    public int SizeInBytes {get;set;}
    public long ElapsedMilliseconds {get;set;}
    public bool IsSuccessful {get;set;}
    public string? ErrorMessage {get;set;}

}