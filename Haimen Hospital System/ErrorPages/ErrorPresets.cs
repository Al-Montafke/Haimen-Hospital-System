namespace Haimen_Hospital_System
{
    /// <summary>The "page not found" error page, ready to show as-is.</summary>
    public class NotFoundView : ErrorPageView
    {
        public NotFoundView() { Kind = ErrorKind.NotFound; }
    }

    /// <summary>The "no connection" error page, ready to show as-is.</summary>
    public class NoConnectionView : ErrorPageView
    {
        public NoConnectionView() { Kind = ErrorKind.NoConnection; }
    }

    /// <summary>The "access denied" error page, ready to show as-is.</summary>
    public class AccessDeniedView : ErrorPageView
    {
        public AccessDeniedView() { Kind = ErrorKind.AccessDenied; }
    }

    /// <summary>The "something went wrong" error page. Can describe an exception in its technical-details box.</summary>
    public class UnexpectedErrorView : ErrorPageView
    {
        public UnexpectedErrorView() { Kind = ErrorKind.Unexpected; }

        public UnexpectedErrorView(Exception exception) : this() { SetException(exception); }

        /// <summary>Fills the technical-details box with the exception's type, message and stack trace.</summary>
        public void SetException(Exception exception)
        {
            Details = exception.GetType().FullName + ": " + exception.Message
                + (string.IsNullOrEmpty(exception.StackTrace) ? "" : Environment.NewLine + exception.StackTrace);
        }
    }
}
