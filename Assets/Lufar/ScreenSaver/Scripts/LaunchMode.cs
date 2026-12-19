namespace Lufar.ScreenSaver
{
    /// <summary>
    /// How this screen saver application works.
    /// </summary>
    public enum LaunchMode : int
    {
        /// <summary>
        /// Normal startup. Input anything to exit.
        /// </summary>
        Show,
        /// <summary>
        /// Preview on screen saver properties (for Windows).
        /// Run permanently. Always only one screen is available.
        /// </summary>
        Preview,
        /// <summary>
        /// Settings mode. Show a customization UI.
        /// </summary>
        Settings,
    }
}