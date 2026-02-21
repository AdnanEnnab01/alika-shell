using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace WinFormsWrapper
{
    public partial class MainForm : Form
    {
        private WebView2? webView;
        private WebViewManager? webViewManager;
        private Button? activeButton;

        // Navigation URLs
        private const string HomeUrl = "https://alikafinalversion.onrender.com/";
        private const string AlikaUrl = "https://alikaholding.com/";
        private const string GoogleSearchUrl = "https://www.google.com/";
        private const string YouTubeUrl = "https://www.youtube.com/";

        public MainForm()
        {
            InitializeComponent();
            activeButton = btnHome;
            this.FormClosing += MainForm_FormClosing;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Initialize WebView2
                webView = new WebView2
                {
                    Dock = DockStyle.Fill,
                    Location = new Point(0, 0),
                    Name = "webView",
                    Size = new Size(contentPanel.Width, contentPanel.Height),
                    TabIndex = 0
                };

                contentPanel.Controls.Add(webView);

                // Initialize WebViewManager with security best practices
                webViewManager = new WebViewManager(webView);
                await webViewManager.InitializeAsync();

                // Load default Home URL
                await NavigateToUrl(HomeUrl, btnHome);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize WebView2: {ex.Message}\n\n" +
                    "Please ensure Microsoft Edge WebView2 Runtime is installed.\n" +
                    "Download from: https://developer.microsoft.com/microsoft-edge/webview2/",
                    "Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void BtnHome_Click(object sender, EventArgs e)
        {
            await NavigateToUrl(HomeUrl, btnHome);
        }

        private async void BtnAlika_Click(object sender, EventArgs e)
        {
            await NavigateToUrl(AlikaUrl, btnAlika);
        }

        private async void BtnGoogleSearch_Click(object sender, EventArgs e)
        {
            await NavigateToUrl(GoogleSearchUrl, btnGoogleSearch);
        }

        private async void BtnYouTube_Click(object sender, EventArgs e)
        {
            await NavigateToUrl(YouTubeUrl, btnYouTube);
        }

        private async System.Threading.Tasks.Task NavigateToUrl(string url, Button button)
        {
            if (webViewManager == null || webView == null)
                return;

            try
            {
                // Update active button styling
                SetActiveButton(button);

                // Navigate to URL
                await webViewManager.NavigateToUrlAsync(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to navigate to {url}:\n{ex.Message}",
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void SetActiveButton(Button button)
        {
            // Reset all buttons to inactive style
            ResetButtonStyle(btnHome);
            ResetButtonStyle(btnAlika);
            ResetButtonStyle(btnGoogleSearch);
            ResetButtonStyle(btnYouTube);

            // Set active button style
            button.BackColor = Color.FromArgb(0, 122, 204);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 102, 184);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 102, 184);

            activeButton = button;
        }

        private void ResetButtonStyle(Button button)
        {
            button.BackColor = Color.FromArgb(60, 60, 65);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 75);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 70, 75);
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Cleanup WebView resources
            webViewManager?.Dispose();
            webView?.Dispose();
        }
    }
}
