using Microsoft.Win32;
using System.Diagnostics;
using System.Reflection;
using System.Globalization;
using System.ComponentModel;

namespace UnityScreenSaverLauncher
{
    /// <summary>
    /// How this screen saver application works.
    /// </summary>
    enum LaunchMode : int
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

    internal static class Program
    {
        const string PlayerPrefsNamespace = "jp.tkoolerlufar.madewithunity.screensaver";

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Show config window from context menu
            if (args.Length == 0)
            {
                return ShowConfig(nint.Zero);
            }

            var firstArg = args[0].ToUpperInvariant();

            // Show config window from screen saver settings
            if (firstArg == "/C" && args.Length > 1 ||
                firstArg.StartsWith("/C:", StringComparison.Ordinal))
            {
                nint hWnd = nint.Zero;
                nint.TryParse(firstArg == "/C" ? args[1] : firstArg[3..], out hWnd);
                return ShowConfig(hWnd);
            }

            // Show preview
            if (firstArg == "/P" && args.Length > 1 ||
                firstArg.StartsWith("/P:", StringComparison.Ordinal))
            {
                var hWndStr = firstArg == "/P" ? args[1] : firstArg[3..];
                nint hWnd;
                if (!nint.TryParse(hWndStr, out hWnd))
                {
                    return 1;
                }

                SetLaunchModeToPlayerPrefs(LaunchMode.Preview);

                return RunAsChildProcess([
                    "-parentHWND",
                    hWnd.ToString(CultureInfo.InvariantCulture)
                ], hWnd);
            }

            // Start screen saver
            if (firstArg == "/S")
            {
                SetLaunchModeToPlayerPrefs(LaunchMode.Show);
                string[] unityArgs = [
                    "-screen-fullscreen",
                    "1",
                    "-window-mode",
                    "borderless"
                ];
                if (Screen.PrimaryScreen is Screen primaryScreen)
                {
                    unityArgs = [
                        ..unityArgs,
                        "-screen-width",
                        primaryScreen.Bounds.Width.ToString(CultureInfo.InvariantCulture),
                        "-screen-height",
                        primaryScreen.Bounds.Height.ToString(CultureInfo.InvariantCulture)
                    ];
                }
                return RunAsChildProcess(unityArgs, nint.Zero);
            }

            return ShowConfig(nint.Zero);
        }

        /// <summary>
        /// Show a config UI.
        /// </summary>
        /// <param name="hWnd"></param>
        /// <returns></returns>
        static int ShowConfig(nint hWnd)
        {
            //MessageBox.Show(NativeWindow.FromHandle(hWnd),
            //    "This screen saver has no options that you can set.", "Unity Screen Saver");
            SetLaunchModeToPlayerPrefs(LaunchMode.Settings);
            return RunAsChildProcess([
                "-screen-fullscreen",
                "0",
                "-screen-width",
                "600",
                "-screen-height",
                "400",
            ], hWnd);
        }

        /// <summary>
        /// Set the launch mode to PlayerPrefs. It can be read from the Unity engine.
        /// </summary>
        /// <param name="launchMode">The launch mode for the screen saver</param>
        static void SetLaunchModeToPlayerPrefs(LaunchMode launchMode)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string productName = assembly.GetCustomAttribute<AssemblyProductAttribute>()!.Product;
            string companyName = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()!.Company;

            // Change the registry key by your Unity setting
            string regKey = @$"Software\{companyName}\{productName}";
            using var playerPrefs =
                Registry.CurrentUser.OpenSubKey(regKey, true) ??
                Registry.CurrentUser.CreateSubKey(regKey, true);
            playerPrefs.SetValue($"{PlayerPrefsNamespace}.LaunchMode", (int)launchMode, RegistryValueKind.DWord);
        }

        /// <summary>
        /// Run Unity Player as a child process.
        /// </summary>
        /// <param name="UnityArguments">Command line arguments.</param>
        /// <param name="ParentWindowHandle">Handle to the parent window, or nint.Zero if it has no parent window.</param>
        /// <returns>The exit code of the child process, or 1 if failed to start.</returns>
        static int RunAsChildProcess(string[] UnityArguments, nint ParentWindowHandle)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string productName = assembly.GetCustomAttribute<AssemblyProductAttribute>()!.Product;
            var processStartInfo = new ProcessStartInfo
            {
                FileName = Path.Combine(AppContext.BaseDirectory, $"{productName}.exe"),
                WindowStyle = ProcessWindowStyle.Normal,
                CreateNoWindow = ParentWindowHandle != nint.Zero,
                ErrorDialog = ParentWindowHandle != nint.Zero,
                ErrorDialogParentHandle = ParentWindowHandle,
            };
            foreach (var arg in UnityArguments)
            {
                processStartInfo.ArgumentList.Add(arg);
            }
            try
            {
                var process = Process.Start(processStartInfo);
                if (process is null)
                {
                    return 1;
                }
                process.WaitForExit();
                return process.ExitCode;
            }
            catch (Win32Exception)
            {
                return 1;
            }
        }
    }
}
