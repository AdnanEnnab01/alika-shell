namespace WinFormsWrapper
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                // WebView cleanup is handled in MainForm.cs via FormClosing event
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.btnYouTube = new System.Windows.Forms.Button();
            this.btnGoogleSearch = new System.Windows.Forms.Button();
            this.btnAlika = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.sidebarPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.sidebarPanel.Controls.Add(this.btnYouTube);
            this.sidebarPanel.Controls.Add(this.btnGoogleSearch);
            this.sidebarPanel.Controls.Add(this.btnAlika);
            this.sidebarPanel.Controls.Add(this.btnHome);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Padding = new System.Windows.Forms.Padding(10, 20, 10, 20);
            this.sidebarPanel.Size = new System.Drawing.Size(220, 800);
            this.sidebarPanel.TabIndex = 0;
            // 
            // btnYouTube
            // 
            this.btnYouTube.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.btnYouTube.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnYouTube.FlatAppearance.BorderSize = 0;
            this.btnYouTube.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnYouTube.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnYouTube.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYouTube.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnYouTube.ForeColor = System.Drawing.Color.White;
            this.btnYouTube.Location = new System.Drawing.Point(10, 200);
            this.btnYouTube.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnYouTube.Name = "btnYouTube";
            this.btnYouTube.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.btnYouTube.Size = new System.Drawing.Size(200, 50);
            this.btnYouTube.TabIndex = 3;
            this.btnYouTube.Text = "YouTube";
            this.btnYouTube.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnYouTube.UseVisualStyleBackColor = false;
            this.btnYouTube.Click += new System.EventHandler(this.BtnYouTube_Click);
            // 
            // btnGoogleSearch
            // 
            this.btnGoogleSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.btnGoogleSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGoogleSearch.FlatAppearance.BorderSize = 0;
            this.btnGoogleSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnGoogleSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnGoogleSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoogleSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnGoogleSearch.ForeColor = System.Drawing.Color.White;
            this.btnGoogleSearch.Location = new System.Drawing.Point(10, 150);
            this.btnGoogleSearch.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnGoogleSearch.Name = "btnGoogleSearch";
            this.btnGoogleSearch.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.btnGoogleSearch.Size = new System.Drawing.Size(200, 50);
            this.btnGoogleSearch.TabIndex = 2;
            this.btnGoogleSearch.Text = "Google Search";
            this.btnGoogleSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGoogleSearch.UseVisualStyleBackColor = false;
            this.btnGoogleSearch.Click += new System.EventHandler(this.BtnGoogleSearch_Click);
            // 
            // btnAlika
            // 
            this.btnAlika.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.btnAlika.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAlika.FlatAppearance.BorderSize = 0;
            this.btnAlika.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnAlika.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnAlika.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlika.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAlika.ForeColor = System.Drawing.Color.White;
            this.btnAlika.Location = new System.Drawing.Point(10, 100);
            this.btnAlika.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnAlika.Name = "btnAlika";
            this.btnAlika.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.btnAlika.Size = new System.Drawing.Size(200, 50);
            this.btnAlika.TabIndex = 1;
            this.btnAlika.Text = "Alika";
            this.btnAlika.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlika.UseVisualStyleBackColor = false;
            this.btnAlika.Click += new System.EventHandler(this.BtnAlika_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(184)))));
            this.btnHome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(184)))));
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(10, 20);
            this.btnHome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.btnHome.Size = new System.Drawing.Size(200, 50);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "Home";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.BtnHome_Click);
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(220, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1180, 800);
            this.contentPanel.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebarPanel);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alika Desktop Wrapper";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.sidebarPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAlika;
        private System.Windows.Forms.Button btnGoogleSearch;
        private System.Windows.Forms.Button btnYouTube;
    }
}
