using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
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
        private const string LinkedInUrl = "https://www.linkedin.com/company/alika-holding-group/posts/?feedView=all";

        public MainForm()
        {
            InitializeComponent();
            activeButton = btnHome;
            this.FormClosing += MainForm_FormClosing;
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void LoadButtonImages()
        {
            try
            {
                // Try multiple possible paths for the resources folder
                string[] possiblePaths = new[]
                {
                    Path.Combine(Application.StartupPath, "resources"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources"),
                    Path.Combine(Directory.GetCurrentDirectory(), "resources"),
                    Path.Combine(Application.StartupPath, "..", "..", "..", "resources")
                };

                string? resourcesPath = null;
                foreach (string path in possiblePaths)
                {
                    string normalizedPath = Path.GetFullPath(path);
                    if (Directory.Exists(normalizedPath))
                    {
                        resourcesPath = normalizedPath;
                        break;
                    }
                }

                if (resourcesPath == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Resources folder not found. Checked paths: {string.Join(", ", possiblePaths)}");
                    return;
                }

                // Helper function to remove white background from image
                Bitmap RemoveWhiteBackground(Bitmap original)
                {
                    // Convert to 32-bit ARGB format first to ensure proper transparency support
                    Bitmap sourceBitmap = new Bitmap(original.Width, original.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using (Graphics g = Graphics.FromImage(sourceBitmap))
                    {
                        g.DrawImage(original, 0, 0);
                    }
                    
                    Bitmap result = new Bitmap(sourceBitmap.Width, sourceBitmap.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    
                    System.Drawing.Imaging.BitmapData sourceData = sourceBitmap.LockBits(
                        new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height),
                        System.Drawing.Imaging.ImageLockMode.ReadOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    
                    System.Drawing.Imaging.BitmapData resultData = result.LockBits(
                        new Rectangle(0, 0, result.Width, result.Height),
                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    
                    unsafe
                    {
                        byte* sourcePtr = (byte*)sourceData.Scan0;
                        byte* resultPtr = (byte*)resultData.Scan0;
                        
                        for (int y = 0; y < sourceBitmap.Height; y++)
                        {
                            for (int x = 0; x < sourceBitmap.Width; x++)
                            {
                                int index = y * sourceData.Stride + x * 4;
                                
                                byte b = sourcePtr[index];
                                byte g = sourcePtr[index + 1];
                                byte r = sourcePtr[index + 2];
                                byte a = sourcePtr[index + 3];
                                
                                // More aggressive white detection: check if pixel is white or very light
                                // Also check if the pixel is already transparent
                                bool isWhite = (r > 230 && g > 230 && b > 230) || 
                                               (r == 255 && g == 255 && b == 255) ||
                                               (Math.Abs(r - g) < 10 && Math.Abs(g - b) < 10 && r > 220);
                                
                                if (isWhite && a > 200) // Only remove if not already transparent
                                {
                                    resultPtr[index] = 0;     // B
                                    resultPtr[index + 1] = 0; // G
                                    resultPtr[index + 2] = 0; // R
                                    resultPtr[index + 3] = 0; // A (transparent)
                                }
                                else
                                {
                                    resultPtr[index] = b;
                                    resultPtr[index + 1] = g;
                                    resultPtr[index + 2] = r;
                                    resultPtr[index + 3] = a;
                                }
                            }
                        }
                    }
                    
                    sourceBitmap.UnlockBits(sourceData);
                    result.UnlockBits(resultData);
                    sourceBitmap.Dispose();
                    
                    return result;
                }

                // Helper function to resize image while maintaining aspect ratio and transparency
                Bitmap ResizeImage(Image original, int maxWidth, int maxHeight, bool removeWhiteBackground = false)
                {
                    double ratioX = (double)maxWidth / original.Width;
                    double ratioY = (double)maxHeight / original.Height;
                    double ratio = Math.Min(ratioX, ratioY);

                    int newWidth = (int)(original.Width * ratio);
                    int newHeight = (int)(original.Height * ratio);

                    // Create bitmap with 32-bit ARGB format to support transparency
                    Bitmap processedImage = new Bitmap(original);
                    
                    // Remove white background if requested
                    if (removeWhiteBackground)
                    {
                        Bitmap temp = processedImage;
                        processedImage = RemoveWhiteBackground(temp);
                        temp.Dispose();
                    }

                    Bitmap newImage = new Bitmap(newWidth, newHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using (Graphics graphics = Graphics.FromImage(newImage))
                    {
                        // Clear the image with transparent background
                        graphics.Clear(Color.Transparent);
                        
                        // Set high-quality rendering
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.SmoothingMode = SmoothingMode.HighQuality;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.CompositingMode = CompositingMode.SourceOver;
                        graphics.CompositingQuality = CompositingQuality.HighQuality;
                        
                        // Draw the processed image preserving transparency
                        graphics.DrawImage(processedImage, 0, 0, newWidth, newHeight);
                    }
                    
                    if (removeWhiteBackground)
                    {
                        processedImage.Dispose();
                    }
                    
                    return newImage;
                }

                // Use different padding: more padding for Google to make it smaller and softer
                int googlePadding = 28; // 14px padding on each side for Google (much smaller logo)
                int youtubePadding = 6; // 3px padding on each side for YouTube (keep current size)
                int alikaPadding = 8; // 4px padding on each side for Alika logo
                int homePadding = 12; // 6px padding on each side for Home icon
                int linkedinPadding = 28; // 14px padding on each side for LinkedIn logo (same as Google - smaller size)
                
                // Load Home icon
                string homeImagePath = Path.Combine(resourcesPath, "home.png");
                if (File.Exists(homeImagePath))
                {
                    using (var originalImg = Image.FromFile(homeImagePath))
                    {
                        int homeMaxWidth = btnHome.Width - homePadding;
                        int homeMaxHeight = btnHome.Height - homePadding;
                        btnHome.Image = ResizeImage(originalImg, homeMaxWidth, homeMaxHeight);
                    }
                    btnHome.ImageAlign = ContentAlignment.MiddleCenter;
                    btnHome.Text = "";
                    btnHome.TextImageRelation = TextImageRelation.Overlay;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Home image not found at: {homeImagePath}");
                }
                
                // Load Alika logo
                string alikaImagePath = Path.Combine(resourcesPath, "alika.png");
                if (File.Exists(alikaImagePath))
                {
                    using (var originalImg = Image.FromFile(alikaImagePath))
                    {
                        int alikaMaxWidth = btnAlika.Width - alikaPadding;
                        int alikaMaxHeight = btnAlika.Height - alikaPadding;
                        btnAlika.Image = ResizeImage(originalImg, alikaMaxWidth, alikaMaxHeight);
                    }
                    btnAlika.ImageAlign = ContentAlignment.MiddleCenter;
                    btnAlika.Text = "";
                    btnAlika.TextImageRelation = TextImageRelation.Overlay;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Alika image not found at: {alikaImagePath}");
                }
                
                // Load Google logo (smaller with more padding, remove white background)
                string googleImagePath = Path.Combine(resourcesPath, "googlelogo2.png");
                if (File.Exists(googleImagePath))
                {
                    using (var originalImg = Image.FromFile(googleImagePath))
                    {
                        int googleMaxWidth = btnGoogleSearch.Width - googlePadding;
                        int googleMaxHeight = btnGoogleSearch.Height - googlePadding;
                        btnGoogleSearch.Image = ResizeImage(originalImg, googleMaxWidth, googleMaxHeight, removeWhiteBackground: true);
                    }
                    btnGoogleSearch.ImageAlign = ContentAlignment.MiddleCenter;
                    btnGoogleSearch.Text = "";
                    btnGoogleSearch.TextImageRelation = TextImageRelation.Overlay;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Google image not found at: {googleImagePath}");
                }

                // Load YouTube logo (keep current size)
                string youtubeImagePath = Path.Combine(resourcesPath, "youtube.png");
                if (File.Exists(youtubeImagePath))
                {
                    using (var originalImg = Image.FromFile(youtubeImagePath))
                    {
                        int youtubeMaxWidth = btnYouTube.Width - youtubePadding;
                        int youtubeMaxHeight = btnYouTube.Height - youtubePadding;
                        btnYouTube.Image = ResizeImage(originalImg, youtubeMaxWidth, youtubeMaxHeight);
                    }
                    btnYouTube.ImageAlign = ContentAlignment.MiddleCenter;
                    btnYouTube.Text = "";
                    btnYouTube.TextImageRelation = TextImageRelation.Overlay;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"YouTube image not found at: {youtubeImagePath}");
                }

                // Load LinkedIn logo (try multiple extensions)
                string[] linkedinExtensions = { ".png", ".jpg", ".jpeg" };
                string? linkedinImagePath = null;
                foreach (string ext in linkedinExtensions)
                {
                    string testPath = Path.Combine(resourcesPath, "linkedin" + ext);
                    if (File.Exists(testPath))
                    {
                        linkedinImagePath = testPath;
                        break;
                    }
                }
                
                if (linkedinImagePath != null && File.Exists(linkedinImagePath))
                {
                    using (var originalImg = Image.FromFile(linkedinImagePath))
                    {
                        int linkedinMaxWidth = btnLinkedIn.Width - linkedinPadding;
                        int linkedinMaxHeight = btnLinkedIn.Height - linkedinPadding;
                        btnLinkedIn.Image = ResizeImage(originalImg, linkedinMaxWidth, linkedinMaxHeight);
                    }
                    btnLinkedIn.ImageAlign = ContentAlignment.MiddleCenter;
                    btnLinkedIn.Text = "";
                    btnLinkedIn.TextImageRelation = TextImageRelation.Overlay;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"LinkedIn image not found. Checked extensions: {string.Join(", ", linkedinExtensions)}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load button images: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            // Load button images first (after form is fully initialized)
            LoadButtonImages();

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

        private async void BtnLinkedIn_Click(object sender, EventArgs e)
        {
            await NavigateToUrl(LinkedInUrl, btnLinkedIn);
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
            ResetButtonStyle(btnLinkedIn);

            // Set active button style based on which button it is
            if (button == btnHome)
            {
                button.BackColor = Color.FromArgb(159, 178, 188);
                button.ForeColor = Color.FromArgb(0, 122, 204);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnAlika)
            {
                button.BackColor = Color.FromArgb(159, 178, 188);
                button.ForeColor = Color.FromArgb(30, 30, 35);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnGoogleSearch)
            {
                button.BackColor = Color.FromArgb(159, 178, 188);
                button.ForeColor = Color.FromArgb(66, 133, 244);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnYouTube)
            {
                button.BackColor = Color.FromArgb(159, 178, 188);
                button.ForeColor = Color.FromArgb(220, 38, 38);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnLinkedIn)
            {
                button.BackColor = Color.FromArgb(159, 178, 188);
                button.ForeColor = Color.FromArgb(0, 119, 181);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }

            activeButton = button;
        }

        private void ResetButtonStyle(Button button)
        {
            button.BackColor = Color.FromArgb(159, 178, 188);
            
            // Set colors based on button type
            if (button == btnHome)
            {
                button.ForeColor = Color.FromArgb(0, 122, 204);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnAlika)
            {
                button.ForeColor = Color.FromArgb(30, 30, 35);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnGoogleSearch)
            {
                button.ForeColor = Color.FromArgb(66, 133, 244);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnYouTube)
            {
                button.ForeColor = Color.FromArgb(220, 38, 38);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
            else if (button == btnLinkedIn)
            {
                button.ForeColor = Color.FromArgb(0, 119, 181);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 190, 200);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 160, 170);
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Cleanup WebView resources
            webViewManager?.Dispose();
            webView?.Dispose();
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Allow closing with Alt+F4 or Escape
            if (e.KeyCode == Keys.Escape || (e.Alt && e.KeyCode == Keys.F4))
            {
                this.Close();
            }
            
            // Open Developer Tools with Ctrl+Shift+D
            if (e.Control && e.Shift && e.KeyCode == Keys.D)
            {
                OpenDeveloperTools();
            }
        }

        private void OpenDeveloperTools()
        {
            try
            {
                if (webView?.CoreWebView2 != null)
                {
                    webView.CoreWebView2.OpenDevToolsWindow();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to open Developer Tools: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
