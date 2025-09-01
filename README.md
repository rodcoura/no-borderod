# NoBordeRod - Advanced Window Style Modifier

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)
![License](https://img.shields.io/badge/License-MIT-green)

A powerful Windows utility application that allows users to dynamically modify window styles and properties of running applications. Built with C# and .NET 8, it provides an intuitive console-based interface for advanced window manipulation without requiring application restarts.

## 🚀 Features

### 🎨 Window Style Modification
- **Remove Borders & Title Bar**: Completely strip window decorations for a borderless, full-content experience
- **Smart Style Preservation**: Automatically saves original window styles by Process ID for perfect restoration
- **Advanced Rendering**: Prevents black background artifacts with proper clipping flags

### 📐 Window Positioning & Sizing
- **Precise Positioning**: Move windows to exact X,Y coordinates while maintaining size
- **Flexible Resizing**: Resize windows using intuitive format (e.g., `1920x1080`)
- **Position Preservation**: Maintains current position when resizing, or current size when moving

### ⚡ Advanced Window Controls
- **Always on Top**: Set windows to stay above all other applications
- **Original Style Restoration**: One-click restoration to exact original appearance
- **Process-Aware**: Tracks modifications per process for independent window management

### 🎨 User Experience
- **Live Process Detection**: Automatically scans and lists all processes with visible windows
- **Color-Coded Interface**: 
  - 🟢 Green for success messages
  - 🔴 Red for error messages
  - 🔵 Cyan for information
  - 🟡 Yellow for menu headers
- **Clean Console Interface**: Auto-clearing screens with organized menus
- **Real-time Feedback**: Immediate visual confirmation of all operations

## 📋 System Requirements

- **OS**: Windows 10/11 (64-bit)
- **Runtime**: .NET 8.0 Runtime
- **Permissions**: Standard user permissions (no admin required)
- **Memory**: Minimal memory footprint (~10MB)

## 🛠️ Installation

### Prerequisites
1. Install [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) if not already installed
2. Clone or download this repository

### Build from Source
```bash
# Clone the repository
git clone <repository-url>
cd NoBordeRod

# Restore dependencies
dotnet restore

# Build the application
dotnet build

# Run the application
dotnet run
```

### Pre-built Executable
1. Download the latest release from the releases page
2. Extract the files to your desired location
3. Run `NoBordeRod.exe`

## 🚀 How to Run

### Command Line
```bash
# From the project directory
dotnet run

# Or run the built executable
./bin/Debug/net8.0/NoBordeRod.exe
```

### Windows Explorer
1. Navigate to the application folder
2. Double-click `NoBordeRod.exe`

## 📖 Usage Guide

### Getting Started
1. **Launch the Application**: Run NoBordeRod from command line or double-click the executable
2. **Select Option 1**: Choose "Show processes with windows" from the main menu
3. **Choose a Process**: Select a process from the numbered list
4. **Modify Windows**: Use the available options to modify the selected window

### Available Operations

#### 1. Remove Borders and Title Bar
- Completely removes window borders, title bar, and decorations
- Creates a borderless, full-content window
- Original style is automatically saved for restoration

#### 2. Resize Window
- **Format**: Enter size as `WIDTHxHEIGHT` (e.g., `1920x1080`, `800x600`)
- Maintains current window position
- Supports any valid window dimensions

#### 3. Move Window to Position
- **X Position**: Enter horizontal coordinate (0 = left edge of screen)
- **Y Position**: Enter vertical coordinate (0 = top edge of screen)
- Maintains current window size

#### 4. Make Always on Top
- Sets the window to stay above all other applications
- Useful for reference materials, timers, or monitoring tools

#### 5. Restore Original Style
- Restores the window to its exact original appearance
- Uses saved style information from when modifications were first applied

### Example Workflow
```
Window Style Modifier
====================

Options:
1. Show processes with windows
2. Exit
Choose an option (1-2): 1

Scanning for processes with windows...

Found 15 processes with windows:

  1. chrome          | PID:  12345 | Title: Google Chrome
  2. notepad         | PID:   6789 | Title: Untitled - Notepad
  3. explorer        | PID:   1111 | Title: File Explorer

Enter the number (1-15) to select a process, or 0 to go back:
Selection: 2

Selected Process: notepad (PID: 6789)
Window Title: Untitled - Notepad
Window Handle: 0x12345678

Window Modification Options:
1. Remove borders and title bar
2. Resize window
3. Move window to position
4. Make always on top
5. Restore original style
6. Back to process list
Choose an option (1-6): 2

Enter new size (e.g., 1920x1080): 800x600
✓ Resized window to 800x600
```

## 🎯 Use Cases

### 🎮 Gaming & Streaming
- Create borderless game windows for seamless streaming
- Remove window decorations for immersive gaming experience
- Position overlay windows precisely for streaming software

### 💼 Productivity & Development
- Create clean, distraction-free coding environments
- Position multiple application windows for optimal workflow
- Remove unnecessary window chrome for maximum screen real estate

### 🎨 Design & Media
- Position design tools and reference materials precisely
- Create borderless preview windows for presentations
- Optimize window layouts for multi-monitor setups

### 🔧 System Administration
- Modify window properties of legacy applications
- Create custom window arrangements for specific workflows
- Test application behavior with different window styles

## ⚠️ Important Notes

### Safety Features
- **Non-Destructive**: All changes are reversible with original style restoration
- **Process Isolation**: Modifications are tracked per process, preventing conflicts
- **Error Handling**: Comprehensive exception handling with user-friendly error messages
- **Validation**: Input validation for all user-provided coordinates and dimensions

### Limitations
- Only works with visible windows (hidden or minimized windows are not detected)
- Some system processes may not be accessible due to security restrictions
- Window modifications are session-based (not persistent across application restarts)

## 🐛 Troubleshooting

### Common Issues

#### "No processes with visible windows found"
- **Solution**: Make sure you have at least one visible window open
- **Note**: Minimized or hidden windows are not detected

#### "Error: Access denied"
- **Solution**: Some system processes require elevated permissions
- **Workaround**: Try selecting a different process

#### "Invalid format" when resizing
- **Solution**: Use the format `WIDTHxHEIGHT` (e.g., `1920x1080`)
- **Note**: Both lowercase 'x' and uppercase 'X' are supported

#### Black background after removing borders
- **Solution**: This has been fixed in the latest version
- **If still occurs**: Try restoring original style and applying changes again

## 🔧 Technical Details

### Architecture
- **Framework**: .NET 8.0 Console Application
- **Windows API**: Uses PInvoke.User32 for window manipulation
- **Memory Management**: Dictionary-based style tracking by Process ID
- **Error Handling**: Try-catch blocks with user-friendly error messages

### Dependencies
- `PInvoke.User32` - Windows API bindings for window manipulation
- `System.Diagnostics` - Process enumeration and management
- `System.Runtime.InteropServices` - Platform invoke support

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

### Development Setup
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📞 Support

If you encounter any issues or have questions:
1. Check the [Troubleshooting](#-troubleshooting) section
2. Search existing [Issues](../../issues)
3. Create a new issue with detailed information about your problem

## 🙏 Acknowledgments

- Built with [.NET](https://dotnet.microsoft.com/)
- Windows API bindings provided by [PInvoke](https://github.com/dotnet/pinvoke)
- Inspired by the need for better window management tools

---

**Made with ❤️ for Windows power users**

