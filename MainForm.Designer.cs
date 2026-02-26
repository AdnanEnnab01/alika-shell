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
            this.btnLinkedIn = new System.Windows.Forms.Button();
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
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(178)))), ((int)(((byte)(188)))));
            this.sidebarPanel.Controls.Add(this.btnLinkedIn);
            this.sidebarPanel.Controls.Add(this.btnYouTube);
            this.sidebarPanel.Controls.Add(this.btnGoogleSearch);
            this.sidebarPanel.Controls.Add(this.btnAlika);
            this.sidebarPanel.Controls.Add(this.btnHome);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Padding = new System.Windows.Forms.Padding(4, 20, 4, 20);
            this.sidebarPanel.Size = new System.Drawing.Size(90, 800);
            this.sidebarPanel.TabIndex = 0;
            // 
            // btnLinkedIn
            // 
            this.btnLinkedIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(178)))), ((int)(((byte)(188)))));
            this.btnLinkedIn.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLinkedIn.FlatAppearance.BorderSize = 0;
            this.btnLinkedIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.btnLinkedIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.btnLinkedIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLinkedIn.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLinkedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(181)))));
            this.btnLinkedIn.Location = new System.Drawing.Point(4, 260);
            this.btnLinkedIn.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.btnLinkedIn.Name = "btnLinkedIn";
            this.btnLinkedIn.Padding = new System.Windows.Forms.Padding(4, 12, 4, 12);
            this.btnLinkedIn.Size = new System.Drawing.Size(82, 60);
            this.btnLinkedIn.TabIndex = 4;
            this.btnLinkedIn.Text = "";
            this.btnLinkedIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLinkedIn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnLinkedIn.UseVisualStyleBackColor = false;
            this.btnLinkedIn.Click += new System.EventHandler(this.BtnLinkedIn_Click);
            // 
            // btnYouTube
            // 
            this.btnYouTube.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(178)))), ((int)(((byte)(188)))));
            this.btnYouTube.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnYouTube.FlatAppearance.BorderSize = 0;
            this.btnYouTube.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.btnYouTube.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.btnYouTube.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYouTube.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnYouTube.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnYouTube.Location = new System.Drawing.Point(4, 200);
            this.btnYouTube.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.btnYouTube.Name = "btnYouTube";
            this.btnYouTube.Padding = new System.Windows.Forms.Padding(4, 12, 4, 12);
            this.btnYouTube.Size = new System.Drawing.Size(82, 60);
            this.btnYouTube.TabIndex = 3;
            this.btnYouTube.Text = "";
            this.btnYouTube.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnYouTube.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnYouTube.UseVisualStyleBackColor = false;
            this.btnYouTube.Click += new System.EventHandler(this.BtnYouTube_Click);
            // 
            // btnGoogleSearch
            // 
            this.btnGoogleSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(178)))), ((int)(((byte)(188)))));
            this.btnGoogleSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGoogleSearch.FlatAppearance.BorderSize = 0;
            this.btnGoogleSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.btnGoogleSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.btnGoogleSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoogleSearch.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnGoogleSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(133)))), ((int)(((byte)(244)))));
            this.btnGoogleSearch.Location = new System.Drawing.Point(4, 150);
            this.btnGoogleSearch.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.btnGoogleSearch.Name = "btnGoogleSearch";
            this.btnGoogleSearch.Padding = new System.Windows.Forms.Padding(4, 12, 4, 12);
            this.btnGoogleSearch.Size = new System.Drawing.Size(82, 60);
            this.btnGoogleSearch.TabIndex = 2;
            this.btnGoogleSearch.Text = "";
            this.btnGoogleSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGoogleSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGoogleSearch.UseVisualStyleBackColor = false;
            this.btnGoogleSearch.Click += new System.EventHandler(this.BtnGoogleSearch_Click);
            // 
            // btnAlika
            // 
            this.btnAlika.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(178)))), ((int)(((byte)(188)))));
            this.btnAlika.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAlika.FlatAppearance.BorderSize = 0;
            this.btnAlika.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.btnAlika.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.btnAlika.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlika.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAlika.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.btnAlika.Location = new System.Drawing.Point(4, 100);
            this.btnAlika.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.btnAlika.Name = "btnAlika";
            this.btnAlika.Padding = new System.Windows.Forms.Padding(4, 12, 4, 12);
            this.btnAlika.Size = new System.Drawing.Size(82, 60);
            this.btnAlika.TabIndex = 1;
            this.btnAlika.Text = "";
            this.btnAlika.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAlika.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnAlika.UseVisualStyleBackColor = false;
            this.btnAlika.Click += new System.EventHandler(this.BtnAlika_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(178)))), ((int)(((byte)(188)))));
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.btnHome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnHome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnHome.Location = new System.Drawing.Point(4, 20);
            this.btnHome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(4, 10, 4, 10);
            this.btnHome.Size = new System.Drawing.Size(82, 60);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.BtnHome_Click);
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1310, 800);
            this.contentPanel.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebarPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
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
        private System.Windows.Forms.Button btnLinkedIn;
    }
}
