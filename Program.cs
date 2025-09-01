using System.Diagnostics;
using System.Runtime.InteropServices;
using PInvoke;

class Program
{
    // Dictionary to store original window styles by process ID
    private static Dictionary<int, User32.SetWindowLongFlags> originalStyles = new Dictionary<int, User32.SetWindowLongFlags>();
    
    // Console colors
    private static ConsoleColor SuccessColor = ConsoleColor.Green;
    private static ConsoleColor ErrorColor = ConsoleColor.Red;
    private static ConsoleColor InfoColor = ConsoleColor.Cyan;
    private static ConsoleColor MenuColor = ConsoleColor.Yellow;
    
    static void Main(string[] args)
    {
        ClearAndShowMenu();
        
        while (true)
        {
            Console.WriteLine("\nOptions:");
            Console.WriteLine("1. Show processes with windows");
            Console.WriteLine("2. Exit");
            Console.Write("Choose an option (1-2): ");
            
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    ShowProcessListAndModify();
                    break;
                case "2":
                    WriteInfo("Goodbye!");
                    return;
                default:
                    WriteError("Invalid option. Please try again.");
                    break;
            }
        }
    }
    
    static void ShowProcessListAndModify()
    {
        try
        {
            ClearAndShowMenu();
            WriteInfo("Scanning for processes with windows...");
            
            var processesWithWindows = GetProcessesWithWindows();
            
            if (processesWithWindows.Count == 0)
            {
                WriteError("No processes with visible windows found.");
                return;
            }
            
            WriteInfo($"\nFound {processesWithWindows.Count} processes with windows:\n");
            
            // Display the list
            for (int i = 0; i < processesWithWindows.Count; i++)
            {
                var process = processesWithWindows[i];
                var windowTitle = GetWindowTitle(process.MainWindowHandle);
                Console.WriteLine($"{i + 1,3}. {process.ProcessName,-20} | PID: {process.Id,6} | Title: {windowTitle}");
            }
            
            Console.WriteLine($"\nEnter the number (1-{processesWithWindows.Count}) to select a process, or 0 to go back:");
            Console.Write("Selection: ");
            
            if (int.TryParse(Console.ReadLine(), out int selection))
            {
                if (selection == 0)
                {
                    return;
                }
                else if (selection >= 1 && selection <= processesWithWindows.Count)
                {
                    var selectedProcess = processesWithWindows[selection - 1];
                    ShowWindowModificationOptions(selectedProcess);
                }
                else
                {
                    WriteError("Invalid selection.");
                }
            }
            else
            {
                WriteError("Invalid input. Please enter a number.");
            }
        }
        catch (Exception ex)
        {
            WriteError($"Error: {ex.Message}");
        }
    }
    
    static List<Process> GetProcessesWithWindows()
    {
        var processesWithWindows = new List<Process>();
        
        foreach (var process in Process.GetProcesses())
        {
            try
            {
                // Check if process has a main window and it's visible
                if (!string.IsNullOrEmpty(process.MainWindowTitle) && 
                    process.MainWindowHandle != IntPtr.Zero &&
                    User32.IsWindowVisible(process.MainWindowHandle))
                {
                    processesWithWindows.Add(process);
                }
            }
            catch
            {
                // Skip processes we can't access
                continue;
            }
        }
        
        // Sort by process name for easier browsing
        return processesWithWindows.OrderBy(p => p.ProcessName).ToList();
    }
    
    static string GetWindowTitle(IntPtr windowHandle)
    {
        if (windowHandle == IntPtr.Zero)
            return "No Title";
            
        try
        {
            int length = User32.GetWindowTextLength(windowHandle);
            if (length == 0)
                return "No Title";
                
            var buffer = new char[length + 1];
            User32.GetWindowText(windowHandle, buffer, buffer.Length);
            return new string(buffer, 0, length);
        }
        catch
        {
            return "Unknown Title";
        }
    }
    
    static int GetProcessIdFromWindowHandle(IntPtr windowHandle)
    {
        try
        {
            int processId;
            User32.GetWindowThreadProcessId(windowHandle, out processId);
            return processId;
        }
        catch
        {
            return -1; // Return -1 if we can't get the process ID
        }
    }
    
    static void ClearAndShowMenu()
    {
        Console.Clear();
        Console.ForegroundColor = MenuColor;
        Console.WriteLine("Window Style Modifier");
        Console.WriteLine("====================");
        Console.ResetColor();
    }
    
    static void WriteSuccess(string message)
    {
        Console.ForegroundColor = SuccessColor;
        Console.WriteLine($"✓ {message}");
        Console.ResetColor();
    }
    
    static void WriteError(string message)
    {
        Console.ForegroundColor = ErrorColor;
        Console.WriteLine($"✗ {message}");
        Console.ResetColor();
    }
    
    static void WriteInfo(string message)
    {
        Console.ForegroundColor = InfoColor;
        Console.WriteLine(message);
        Console.ResetColor();
    }
    
    static void ShowWindowModificationOptions(Process process)
    {
        ClearAndShowMenu();
        WriteInfo($"Selected Process: {process.ProcessName} (PID: {process.Id})");
        WriteInfo($"Window Title: {GetWindowTitle(process.MainWindowHandle)}");
        WriteInfo($"Window Handle: {process.MainWindowHandle}");
        
        while (true)
        {
            Console.WriteLine("\nWindow Modification Options:");
            Console.WriteLine("1. Remove borders and title bar");
            Console.WriteLine("2. Resize window");
            Console.WriteLine("3. Move window to position");
            Console.WriteLine("4. Make always on top");
            Console.WriteLine("5. Restore original style");
            Console.WriteLine("6. Back to process list");
            Console.Write("Choose an option (1-6): ");
            
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    RemoveBordersAndTitleBar(process.MainWindowHandle);
                    break;
                case "2":
                    ResizeWindow(process.MainWindowHandle);
                    break;
                case "3":
                    MoveWindowToPosition(process.MainWindowHandle);
                    break;
                case "4":
                    SetAlwaysOnTop(process.MainWindowHandle);
                    break;
                case "5":
                    RestoreOriginalStyle(process.MainWindowHandle);
                    break;
                case "6":
                    return;
                default:
                    WriteError("Invalid option. Please try again.");
                    break;
            }
        }
    }
    
    static void RemoveBordersAndTitleBar(IntPtr windowHandle)
    {
        try
        {
            var currentStyle = (User32.SetWindowLongFlags)User32.GetWindowLong(windowHandle, User32.WindowLongIndexFlags.GWL_STYLE);
            
            // Save original style if not already saved
            int processId = GetProcessIdFromWindowHandle(windowHandle);
            if (processId != -1 && !originalStyles.ContainsKey(processId))
            {
                originalStyles[processId] = currentStyle;
            }
            
            // Remove border styles but keep essential ones
            var newStyle = currentStyle & ~(User32.SetWindowLongFlags.WS_BORDER |
                                           User32.SetWindowLongFlags.WS_DLGFRAME | 
                                           User32.SetWindowLongFlags.WS_THICKFRAME | 
                                           User32.SetWindowLongFlags.WS_CAPTION);
            
            // Ensure we have the basic window flags
            newStyle |= User32.SetWindowLongFlags.WS_OVERLAPPED | 
                       User32.SetWindowLongFlags.WS_CLIPCHILDREN | 
                       User32.SetWindowLongFlags.WS_CLIPSIBLINGS;
            
            User32.SetWindowLong(windowHandle, User32.WindowLongIndexFlags.GWL_STYLE, newStyle);
            
            // Force a complete redraw
            User32.SetWindowPos(windowHandle, IntPtr.Zero, 0, 0, 0, 0, 
                User32.SetWindowPosFlags.SWP_FRAMECHANGED | 
                User32.SetWindowPosFlags.SWP_NOMOVE | 
                User32.SetWindowPosFlags.SWP_NOSIZE |
                User32.SetWindowPosFlags.SWP_NOZORDER |
                User32.SetWindowPosFlags.SWP_SHOWWINDOW);
            
            // Force window to redraw by showing it again
            User32.ShowWindow(windowHandle, User32.WindowShowStyle.SW_SHOW);
            
            WriteSuccess("Removed borders and title bar");
        }
        catch (Exception ex)
        {
            WriteError($"Error: {ex.Message}");
        }
    }
    
    static void ResizeWindow(IntPtr windowHandle)
    {
        try
        {
            Console.Write("Enter new size (e.g., 1920x1080): ");
            var input = Console.ReadLine();
            
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            
            var parts = input.Split('x', 'X');
            if (parts.Length == 2 && 
                int.TryParse(parts[0].Trim(), out int width) && 
                int.TryParse(parts[1].Trim(), out int height))
            {
                // Get current window position to maintain it
                var rect = new PInvoke.RECT();
                User32.GetWindowRect(windowHandle, out rect);
                
                User32.SetWindowPos(windowHandle, IntPtr.Zero, rect.left, rect.top, width, height, 
                    User32.SetWindowPosFlags.SWP_NOZORDER | User32.SetWindowPosFlags.SWP_NOACTIVATE);
                WriteSuccess($"Resized window to {width}x{height}");
            }
            else
            {
                WriteError("Invalid format. Use format like: 1920x1080");
            }
        }
        catch (Exception ex)
        {
            WriteError($"Error: {ex.Message}");
        }
    }
    
    static void MoveWindowToPosition(IntPtr windowHandle)
    {
        try
        {
            Console.Write("Enter X position: ");
            if (int.TryParse(Console.ReadLine(), out int x))
            {
                Console.Write("Enter Y position: ");
                if (int.TryParse(Console.ReadLine(), out int y))
                {
                    // Get current window size to maintain it
                    var rect = new PInvoke.RECT();
                    User32.GetWindowRect(windowHandle, out rect);
                    int width = rect.right - rect.left;
                    int height = rect.bottom - rect.top;
                    
                    User32.SetWindowPos(windowHandle, IntPtr.Zero, x, y, width, height, 
                        User32.SetWindowPosFlags.SWP_NOZORDER | User32.SetWindowPosFlags.SWP_NOACTIVATE);
                    WriteSuccess($"Moved window to position ({x}, {y})");
                }
                else
                {
                    WriteError("Invalid Y position.");
                }
            }
            else
            {
                WriteError("Invalid X position.");
            }
        }
        catch (Exception ex)
        {
            WriteError($"Error: {ex.Message}");
        }
    }
    
    static void SetAlwaysOnTop(IntPtr windowHandle)
    {
        try
        {
            User32.SetWindowPos(windowHandle, User32.SpecialWindowHandles.HWND_TOPMOST, 
                0, 0, 0, 0, User32.SetWindowPosFlags.SWP_NOMOVE | User32.SetWindowPosFlags.SWP_NOSIZE);
            WriteSuccess("Set window to always on top");
        }
        catch (Exception ex)
        {
            WriteError($"Error: {ex.Message}");
        }
    }
    
    static void RestoreOriginalStyle(IntPtr windowHandle)
    {
        try
        {
            int processId = GetProcessIdFromWindowHandle(windowHandle);
            
            if (processId != -1 && originalStyles.ContainsKey(processId))
            {
                // Restore the original style that was saved
                var originalStyle = originalStyles[processId];
                User32.SetWindowLong(windowHandle, User32.WindowLongIndexFlags.GWL_STYLE, originalStyle);
                User32.SetWindowPos(windowHandle, IntPtr.Zero, 0, 0, 0, 0, 
                    User32.SetWindowPosFlags.SWP_FRAMECHANGED | User32.SetWindowPosFlags.SWP_NOMOVE | User32.SetWindowPosFlags.SWP_NOSIZE);
                
                WriteSuccess("Restored original window style");
            }
            else
            {
                // Fallback to default style if no original style was saved
                var defaultStyle = User32.SetWindowLongFlags.WS_OVERLAPPED;
                User32.SetWindowLong(windowHandle, User32.WindowLongIndexFlags.GWL_STYLE, defaultStyle);
                User32.SetWindowPos(windowHandle, IntPtr.Zero, 0, 0, 0, 0, 
                    User32.SetWindowPosFlags.SWP_FRAMECHANGED | User32.SetWindowPosFlags.SWP_NOMOVE | User32.SetWindowPosFlags.SWP_NOSIZE);
                
                WriteSuccess("Restored default window style (no original style saved)");
            }
        }
        catch (Exception ex)
        {
            WriteError($"Error: {ex.Message}");
        }
    }
}