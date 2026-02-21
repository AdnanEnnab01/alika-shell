using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace WinFormsWrapper
{
    /// <summary>
    /// Manages WebView2 initialization, navigation, and security configuration.
    /// </summary>
    public class WebViewManager : IDisposable
    {
        private readonly WebView2 webView;
        private bool disposed = false;

        public WebViewManager(WebView2 webView)
        {
            this.webView = webView ?? throw new ArgumentNullException(nameof(webView));
        }

        /// <summary>
        /// Initializes WebView2 with security best practices.
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                // Create user data folder for WebView2
                string userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AlikaDesktopWrapper",
                    "WebView2Data");

                // Configure CoreWebView2EnvironmentOptions with security settings
                var options = new CoreWebView2EnvironmentOptions
                {
                    // Disable unnecessary features for security
                    AdditionalBrowserArguments = "--disable-features=msWebView2EnableBrowserAcceleratorKeys"
                };

                // Create environment
                var environment = await CoreWebView2Environment.CreateAsync(
                    userDataFolder: userDataFolder,
                    options: options);

                // Initialize WebView2
                await webView.EnsureCoreWebView2Async(environment);

                // Configure CoreWebView2 with security best practices
                if (webView.CoreWebView2 != null)
                {
                    ConfigureSecuritySettings(webView.CoreWebView2);

                    // Handle navigation events
                    webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                    webView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
                    
                    // Prevent new windows from opening - redirect all links to same WebView2
                    webView.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Failed to initialize WebView2. Ensure Microsoft Edge WebView2 Runtime is installed.",
                    ex);
            }
        }

        /// <summary>
        /// Configures security settings for CoreWebView2.
        /// </summary>
        private void ConfigureSecuritySettings(CoreWebView2 coreWebView2)
        {
            // Disable context menu for security (optional, can be enabled if needed)
            // coreWebView2.Settings.AreDefaultContextMenusEnabled = false;

            // Enable security features
            coreWebView2.Settings.IsWebMessageEnabled = true;
            coreWebView2.Settings.AreHostObjectsAllowed = false; // Security: Disable host objects
            coreWebView2.Settings.IsScriptEnabled = true; // Required for React apps

            // Disable unnecessary features
            coreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
            coreWebView2.Settings.IsPasswordAutosaveEnabled = false;
            coreWebView2.Settings.IsGeneralAutofillEnabled = false;

            // Enable modern web features
            coreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
            coreWebView2.Settings.IsStatusBarEnabled = false;
            coreWebView2.Settings.AreDevToolsEnabled = false; // Disable DevTools in production

            // Set user agent if needed (optional)
            // coreWebView2.Settings.UserAgent = "Custom User Agent";
        }

        /// <summary>
        /// Navigates to the specified URL.
        /// </summary>
        public async Task NavigateToUrlAsync(string url)
        {
            if (webView.CoreWebView2 == null)
            {
                throw new InvalidOperationException("WebView2 is not initialized.");
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("URL cannot be null or empty.", nameof(url));
            }

            // Ensure URL is properly formatted
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            {
                throw new ArgumentException($"Invalid URL format: {url}", nameof(url));
            }

            try
            {
                webView.CoreWebView2.Navigate(url);
                await Task.CompletedTask; // Navigation is async but doesn't return a task
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to navigate to {url}", ex);
            }
        }

        private void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            // Validate navigation URLs if needed
            // You can add URL filtering/validation here
        }

        private void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            // Handle navigation completion
            if (!e.IsSuccess)
            {
                // Log or handle navigation errors
                System.Diagnostics.Debug.WriteLine($"Navigation failed: {e.WebErrorStatus}");
            }
        }

        /// <summary>
        /// Handles new window requests - redirects all links to open in the same WebView2 instead of new windows.
        /// </summary>
        private void CoreWebView2_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            // Cancel the new window request
            e.Handled = true;
            
            // Navigate to the requested URL in the same WebView2
            if (webView.CoreWebView2 != null && !string.IsNullOrEmpty(e.Uri))
            {
                webView.CoreWebView2.Navigate(e.Uri);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Cleanup if needed
                    // WebView2 will be disposed by the form
                }
                disposed = true;
            }
        }
    }
}
