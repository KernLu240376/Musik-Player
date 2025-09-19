using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;

namespace MusicPlayer
{
    public partial class Form1 : Form
    {
        private IWavePlayer waveOut;
        private AudioFileReader audioFile;
        private List<string> playlist = new List<string>();
        private int currentIndex = 0;
        private string playlistFile = "playlist.txt";
        private bool userDragging = false;

        public Form1()
        {
            InitializeComponent();
            LoadPlaylist();
            trackBarVolume.Value = 80;
        }

        private void LoadPlaylist()
        {
            if (File.Exists(playlistFile))
            {
                playlist.AddRange(File.ReadAllLines(playlistFile));
                lstPlaylist.Items.AddRange(playlist.ConvertAll(f => Path.GetFileName(f)).ToArray());
            }
        }

        private void SavePlaylist() => File.WriteAllLines(playlistFile, playlist);

        private void PlaySong(int index)
        {
            if (index < 0 || index >= playlist.Count) return;

            audioFile?.Dispose();
            waveOut?.Dispose();

            audioFile = new AudioFileReader(playlist[index]);
            waveOut = new WaveOutEvent();
            waveOut.Init(audioFile);
            waveOut.Volume = trackBarVolume.Value / 100f;
            waveOut.Play();

            lblCurrentSong.Text = Path.GetFileName(playlist[index]);
            lstPlaylist.SelectedIndex = index;

            trackBarProgress.Maximum = (int)audioFile.TotalTime.TotalSeconds;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "MP3 Files|*.mp3|WAV Files|*.wav";
            ofd.Multiselect = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (var file in ofd.FileNames)
                {
                    playlist.Add(file);
                    lstPlaylist.Items.Add(Path.GetFileName(file));
                }
                currentIndex = playlist.Count - ofd.FileNames.Length;
                PlaySong(currentIndex);
            }
        }

        private void btnPlay_Click(object sender, EventArgs e) => waveOut?.Play();
        private void btnPause_Click(object sender, EventArgs e) => waveOut?.Pause();
        private void btnStop_Click(object sender, EventArgs e)
        {
            waveOut?.Stop();
            if (audioFile != null) audioFile.Position = 0;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;
            currentIndex = (currentIndex + 1) % playlist.Count;
            PlaySong(currentIndex);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;
            currentIndex = (currentIndex - 1 + playlist.Count) % playlist.Count;
            PlaySong(currentIndex);
        }

        private void lstPlaylist_DoubleClick(object sender, EventArgs e)
        {
            if (lstPlaylist.SelectedIndex >= 0)
            {
                currentIndex = lstPlaylist.SelectedIndex;
                PlaySong(currentIndex);
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (audioFile != null && !userDragging)
                trackBarProgress.Value = (int)audioFile.CurrentTime.TotalSeconds;
        }

        private void trackBarProgress_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
                audioFile.CurrentTime = TimeSpan.FromSeconds(trackBarProgress.Value);
        }

        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            if (waveOut != null) waveOut.Volume = trackBarVolume.Value / 100f;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SavePlaylist();
            waveOut?.Dispose();
            audioFile?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
