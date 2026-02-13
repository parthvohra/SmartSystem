namespace Identity.API.Common
{

    public class Result
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public Data? Data { get; set; }
    }
}