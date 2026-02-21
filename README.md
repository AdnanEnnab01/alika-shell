# Alika Desktop Wrapper

A modern Windows Desktop wrapper application built with WinForms and Microsoft Edge WebView2, providing a native desktop experience for web applications.

## Features

- **Modern UI**: Clean, professional interface with a fixed sidebar navigation
- **WebView2 Integration**: Uses Microsoft Edge WebView2 for modern web rendering
- **Secure Configuration**: Implements security best practices for WebView2
- **Responsive Layout**: Full-height layout with fixed 220px sidebar
- **Active Button Highlighting**: Visual feedback for the currently active page
- **Async Initialization**: Non-blocking WebView2 initialization

## Requirements

- **.NET 8.0 SDK** or later
- **Microsoft Edge WebView2 Runtime** (automatically downloaded if not present, or download from [Microsoft Edge WebView2](https://developer.microsoft.com/microsoft-edge/webview2/))
- **Windows 10** or later

## Project Structure

```
WinFormsWrapper/
│
├── Program.cs                 # Application entry point
├── MainForm.cs                # Main form logic and navigation
├── MainForm.Designer.cs       # UI layout and controls
├── WebViewManager.cs          # WebView2 initialization and security
├── App.config                 # Application configuration
├── WinFormsWrapper.csproj     # Project file with dependencies
└── README.md                  # This file
```

## Navigation URLs

The application includes three navigation options:

1. **Home** → `https://alikafinalversion.onrender.com/` (default)
2. **Alika** → `https://alikaholding.com/`
3. **Google Search** → `https://www.google.com/`

## Building the Application

### Using Visual Studio

1. Open `WinFormsWrapper.sln` in Visual Studio 2022 or later
2. Restore NuGet packages
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

### Using .NET CLI

```bash
cd WinFormsWrapper
dotnet restore
dotnet build
dotnet run
```

### Creating a Release Build

```bash
dotnet publish -c Release -r win-x64 --self-contained false
```

The output will be in `bin/Release/net8.0-windows/win-x64/publish/`

## Security Features

The application implements the following security best practices:

- **Host Objects Disabled**: Prevents JavaScript from accessing host objects
- **Browser Accelerator Keys Disabled**: Prevents keyboard shortcuts that could interfere
- **Autofill Disabled**: Disables password and form autofill
- **DevTools Disabled**: Disables developer tools in production builds
- **Isolated User Data Folder**: WebView2 data stored in isolated application folder

## Architecture

### MainForm

- Manages the UI layout with sidebar and content panels
- Handles button click events for navigation
- Manages active button styling
- Initializes WebView2 on form load

### WebViewManager

- Handles async WebView2 initialization
- Configures security settings
- Manages navigation to URLs
- Handles navigation events and errors

## Customization

### Changing Navigation URLs

Edit the constants in `MainForm.cs`:

```csharp
private const string HomeUrl = "https://your-url.com/";
private const string AlikaUrl = "https://your-url.com/";
private const string GoogleSearchUrl = "https://your-url.com/";
```

### Modifying Sidebar Width

Edit the `sidebarPanel.Size` property in `MainForm.Designer.cs`:

```csharp
this.sidebarPanel.Size = new System.Drawing.Size(220, 800);
```

### Changing Colors

Modify the color values in `MainForm.Designer.cs` for the sidebar and buttons, or in `MainForm.cs` for active button styling.

## Troubleshooting

### WebView2 Not Initializing

If you encounter initialization errors:

1. Ensure Microsoft Edge WebView2 Runtime is installed
2. Download from: https://developer.microsoft.com/microsoft-edge/webview2/
3. Check that you have .NET 8.0 SDK installed

### Navigation Errors

- Verify the target URLs are accessible
- Check your internet connection
- Ensure the URLs are properly formatted (include `https://`)

## License

This project is provided as-is for use with the Alika web application.

## Support

For issues related to:
- **WebView2 Runtime**: See [Microsoft Edge WebView2 Documentation](https://docs.microsoft.com/microsoft-edge/webview2/)
- **.NET**: See [.NET Documentation](https://docs.microsoft.com/dotnet/)
