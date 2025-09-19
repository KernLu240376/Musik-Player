namespace MusicPlayer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLoad, btnPlay, btnPause, btnStop, btnNext, btnPrev;
        private System.Windows.Forms.ListBox lstPlaylist;
        private System.Windows.Forms.Label lblCurrentSong;
        private System.Windows.Forms.TrackBar trackBarProgress;
        private System.Windows.Forms.TrackBar trackBarVolume;
        private System.Windows.Forms.Timer timer;

        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lstPlaylist = new System.Windows.Forms.ListBox();
            this.lblCurrentSong = new System.Windows.Forms.Label();
            this.trackBarProgress = new System.Windows.Forms.TrackBar();
            this.trackBarVolume = new System.Windows.Forms.TrackBar();
            this.timer = new System.Windows.Forms.Timer();

            this.SuspendLayout();

            // Buttons
            this.btnLoad.Text = "Load"; this.btnLoad.Size = new System.Drawing.Size(60,30); this.btnLoad.Location = new System.Drawing.Point(20,20); this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            this.btnPrev.Text = "<"; this.btnPrev.Size = new System.Drawing.Size(60,30); this.btnPrev.Location = new System.Drawing.Point(20,60); this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            this.btnPlay.Text = "▶"; this.btnPlay.Size = new System.Drawing.Size(60,30); this.btnPlay.Location = new System.Drawing.Point(90,60); this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            this.btnPause.Text = "❚❚"; this.btnPause.Size = new System.Drawing.Size(60,30); this.btnPause.Location = new System.Drawing.Point(160,60); this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            this.btnStop.Text = "■"; this.btnStop.Size = new System.Drawing.Size(60,30); this.btnStop.Location = new System.Drawing.Point(230,60); this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            this.btnNext.Text = ">"; this.btnNext.Size = new System.Drawing.Size(60,30); this.btnNext.Location = new System.Drawing.Point(300,60); this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // Playlist
            this.lstPlaylist.Location = new System.Drawing.Point(400,20);
            this.lstPlaylist.Size = new System.Drawing.Size(250,200);
            this.lstPlaylist.DoubleClick += new System.EventHandler(this.lstPlaylist_DoubleClick);

            // Current Song Label
            this.lblCurrentSong.Text = "No Song Loaded";
            this.lblCurrentSong.Location = new System.Drawing.Point(20,110);
            this.lblCurrentSong.AutoSize = true;
            this.lblCurrentSong.ForeColor = System.Drawing.Color.White;

            // Progress TrackBar
            this.trackBarProgress.Location = new System.Drawing.Point(20,150);
            this.trackBarProgress.Size = new System.Drawing.Size(360,30);
            this.trackBarProgress.Scroll += new System.EventHandler(this.trackBarProgress_Scroll);

            // Volume TrackBar
            this.trackBarVolume.Location = new System.Drawing.Point(20,190);
            this.trackBarVolume.Size = new System.Drawing.Size(360,30);
            this.trackBarVolume.Minimum = 0;
            this.trackBarVolume.Maximum = 100;
            this.trackBarVolume.Value = 80;
            this.trackBarVolume.Scroll += new System.EventHandler(this.trackBarVolume_Scroll);

            // Timer
            this.timer.Interval = 500;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            this.timer.Start();

            // Form
            this.ClientSize = new System.Drawing.Size(680,250);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lstPlaylist);
            this.Controls.Add(this.lblCurrentSong);
            this.Controls.Add(this.trackBarProgress);
            this.Controls.Add(this.trackBarVolume);
            this.Text = "Music Player";
            this.BackColor = System.Drawing.Color.FromArgb(30,30,30);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
