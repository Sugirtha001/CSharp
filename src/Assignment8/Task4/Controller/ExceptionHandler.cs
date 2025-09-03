namespace HandlingUnhandledExceptions.Controller
{
    /// <summary>
    /// It contains the method to display exception's stack trace.
    /// </summary>
    public static class ExceptionHandler
    {
        /// <summary>
        /// Handler to handle the unhandled exception.
        /// </summary>
        /// <param name="sender">Sender of the exception.</param>
        /// <param name="args">Arguments of the exception.<param>
        public static void MyHandler(object sender, UnhandledExceptionEventArgs args)
        {
            Exception unhandledException = (Exception)args.ExceptionObject;
            Console.WriteLine("The exception caught :" + unhandledException.Message);
            Console.WriteLine("Runtime terminating : " + args.IsTerminating);
            Console.WriteLine("Stack Trace: " + unhandledException.StackTrace);
        }
    }
}