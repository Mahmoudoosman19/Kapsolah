namespace Kapsolah.Api.Errors
{
    public class ApiResponse
    {
        #region Props
        public int StatusCode { get; set; }
        public string? Message { get; set; } 
        #endregion

        #region CTOR
        public ApiResponse(int statusCode, string? message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetMessage(statusCode);
        }
        #endregion

        #region Method
        private string? GetMessage(int statusCode)
        {
            return statusCode switch
            {
                400 => "Bad Request",
                401 => "You Are Non Authorized",
                404 => "Not Found",
                500 => "Server Error",
                _ => null
            };
        } 
        #endregion

    }
}
