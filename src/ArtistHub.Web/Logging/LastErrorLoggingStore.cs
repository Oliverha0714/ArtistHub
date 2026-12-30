namespace ArtistHub.Web.Logging
{
    public class LastErrorLoggingStore
    {
        private string? _Lasterrormessage;

        public string LastErrorMessage
        {
            get => _Lasterrormessage;
            set => _Lasterrormessage = value.Trim() ?? "";
            }
    }
}
