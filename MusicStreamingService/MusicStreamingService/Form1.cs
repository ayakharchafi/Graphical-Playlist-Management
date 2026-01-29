using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MusicStreamingService
{
    public partial class MusicStreamingGUI : Form
    {
        //Playlist dictionary -> data structure provides quick access to a specific Playlist object using its name as the key.
        private Dictionary<string, Playlist> playlists = new Dictionary<string, Playlist>();
        private IWavePlayer wavePlayer;
        private AudioFileReader audioFile;
        private const string PlaylistDirectory = "Playlists";//check
        public MusicStreamingGUI()
        {
            InitializeComponent();
            Directory.CreateDirectory(PlaylistDirectory);

        }

        private void btnAddPlaylist_Click(object sender, EventArgs e)
        {
            string playlistName = Prompt.ShowDialog("Enter playlist name:", "Add Playlist");

            if (string.IsNullOrWhiteSpace(playlistName) || playlists.ContainsKey(playlistName))
            {
                MessageBox.Show("Invalid playlist name or playlist already exists.", "Error");
                return;
            }

            // Get optional description and image path
            string description = textBoxDescription.Text.Trim();
            string imagePath = pictureBoxPlaylist.ImageLocation;

            // Create a new Playlist object
            Playlist newPlaylist = new Playlist(playlistName, description, imagePath);
            playlists[playlistName] = newPlaylist;

            // Add to ListView
            ListViewItem item = new ListViewItem(new[] { playlistName, newPlaylist.Songs.Count.ToString(), newPlaylist.Description, newPlaylist.ImagePath })
            {
                Tag = newPlaylist // Store the Playlist object in the Tag property
            };
            listViewPlaylists.Items.Add(item);

            // Clear the description and image fields after adding
            textBoxDescription.Clear();
            pictureBoxPlaylist.Image = null;
            //create a file for the playlist
            string filePath = Path.Combine(PlaylistDirectory, $"{playlistName}.csv");
            File.Create(filePath).Close(); // Create an empty file

            MessageBox.Show("Playlist added successfully!", "Success");
        }

        private void btnRemovePlaylist_Click(object sender, EventArgs e)
        {
            if (listViewPlaylists.SelectedItems.Count > 0)
            {
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;

                // Ask  confirmation before removing the playlist
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to remove the playlist '{selectedPlaylist}'?",
                    "Confirm Remove",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // If yes is clicked remove playlist
                if (result == DialogResult.Yes)
                {
                    if (playlists.Remove(selectedPlaylist)) // Remove from dictionary
                    {
                        listViewPlaylists.Items.Remove(listViewPlaylists.SelectedItems[0]);
                        listViewSongs.Items.Clear(); // Clear associated songs
                        textBoxDescription.Clear(); // Clear description field
                        pictureBoxPlaylist.Image = null; // Clear image preview
                        //delete the csc file                              
                        string filePath = Path.Combine(PlaylistDirectory, $"{selectedPlaylist}.csv");
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                }
                else
                {
                    // If no is clicked nothing happens
                    MessageBox.Show("Playlist removal canceled.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a playlist to remove.", "Error");
            }
        }

        private void btnAddSong_Click(object sender, EventArgs e)
        {
            if (listViewPlaylists.SelectedItems.Count > 0)
            {   //this filter the files and let you only choose a file with .mp3 and .wav format
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Audio Files|*.mp3;*.wav"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {   //it get the path of the song and put it in the selected playlist without the extension like .mp3

                    // Get the name of the selected playlist from the ListView control
                    string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                    // Use the name of the selected playlist as a key to retrieve the corresponding Playlist object
                    Playlist playlist = playlists[selectedPlaylist];
                    string songPath = openFileDialog.FileName;
                    string songTitle = Path.GetFileNameWithoutExtension(songPath);

                    // Prompt for artist and year
                    string artist = Prompt.ShowDialog("Enter Artist:", "Artist");
                    string yearInput = Prompt.ShowDialog("Enter Year:", "Year");

                    int year;
                    int currentYear = DateTime.Now.Year;

                    try
                    {
                        year = int.Parse(yearInput);  // try to convert the input to an integer
                        if (year > DateTime.Now.Year)
                        {
                            MessageBox.Show("Year cannot be in the future.", "Error");
                            return;
                        }
                        // Add song to the playlist  
                        Song newSong = new Song(songTitle, artist, year, songPath);
                        playlist.Songs.Add(newSong);

                        ListViewItem item = new ListViewItem(new string[] { newSong.Title, newSong.Artist, newSong.Year.ToString() });
                        listViewSongs.Items.Add(item);

                        // Update song count in the playlist view
                        listViewPlaylists.SelectedItems[0].SubItems[1].Text = playlist.Songs.Count.ToString();
                        //add a csv song line to the playlist file
                        string filePath = Path.Combine(PlaylistDirectory, $"{selectedPlaylist}.csv");
                        File.AppendAllText(filePath, $"{songTitle},{artist},{year}\n");

                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid year. Please enter a valid number.", "Error");
                    }
                }
            }
            else
            {
                MessageBox.Show("Select a playlist first.", "Error");
            }
        }

        private void btnRemoveSong_Click(object sender, EventArgs e)
        {
            if (listViewPlaylists.SelectedItems.Count > 0 && listViewSongs.SelectedItems.Count > 0)
            {// Get the name of the selected playlist from the ListView control
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                // Get the title of the selected song from the ListView control
                string selectedSongTitle = listViewSongs.SelectedItems[0].Text;
                // Use the name of the selected playlist as a key to retrieve the corresponding Playlist object
                Playlist playlist = playlists[selectedPlaylist];

                // Ask for confirmation before removing the song
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to remove the song '{selectedSongTitle}' from the playlist '{selectedPlaylist}'?",
                    "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );

                // If yes is clicked, remove song
                if (result == DialogResult.Yes)
                {
                    // Find and remove the song from the playlist
                    //fir each song object in the playlist it will comapre if ut matches the selected song
                    Song songToRemove = playlist.Songs.FirstOrDefault(song => song.Title == selectedSongTitle); //returns the first element in the collection that match or give default value null if there is no match
                    
                    if (songToRemove != null)
                    {
                        playlist.Songs.Remove(songToRemove);

                        // Remove the song from the ListView
                        listViewSongs.Items.Remove(listViewSongs.SelectedItems[0]);

                        // Update song count in the playlist view
                        listViewPlaylists.SelectedItems[0].SubItems[1].Text = playlist.Songs.Count.ToString();

                        // Update the playlist file (if exists) by removing the song entry
                        string filePath = Path.Combine(PlaylistDirectory, $"{selectedPlaylist}.csv");
                        if (File.Exists(filePath))
                        {
                            var lines = File.ReadAllLines(filePath).Where(line => !line.StartsWith(songToRemove.Title)).ToList();
                            File.WriteAllLines(filePath, lines);
                        }
                    }
                }
                else
                {
                    // If no is clicked nothing happen
                    MessageBox.Show("Song removal canceled.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Select a song to remove.", "Error");
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {

            if (listViewSongs.SelectedItems.Count > 0)
            {
                int currentIndex = listViewSongs.SelectedItems[0].Index;
                if (currentIndex > 0)
                {
                    // Clear the current selection
                    listViewSongs.SelectedItems[0].Selected = false;

                    // Select the previous item
                    listViewSongs.Items[currentIndex - 1].Selected = true;

                    btnPlay.PerformClick(); // Play the previous song
                }
            }
            else
            {
                MessageBox.Show("Please select a song first.", "Error");
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {

            if (listViewPlaylists.SelectedItems.Count > 0 && listViewSongs.SelectedItems.Count > 0)
            {
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                string selectedSongTitle = listViewSongs.SelectedItems[0].Text;

                Playlist playlist = playlists[selectedPlaylist];

                // Find the song to play
                Song songToPlay = playlist.Songs.FirstOrDefault(song => song.Title == selectedSongTitle);
                if (songToPlay != null && !string.IsNullOrEmpty(songToPlay.FilePath))
                {
                   string currentSongPath = songToPlay.FilePath;
                    PlaySong(currentSongPath);
                }
                else
                {
                    MessageBox.Show("Could not find the selected song's file path.", "Error");
                }
            }
            else
            {
                MessageBox.Show("Please select a playlist and a song to play.", "Error");
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (wavePlayer != null && wavePlayer.PlaybackState == PlaybackState.Playing)
            {
                wavePlayer.Pause();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (listViewSongs.SelectedItems.Count > 0)
            {
                int currentIndex = listViewSongs.SelectedItems[0].Index;

                if (currentIndex < listViewSongs.Items.Count - 1)
                {

                    // Clear the current selection
                    listViewSongs.SelectedItems[0].Selected = false;

                    // Select the next item
                    listViewSongs.Items[currentIndex + 1].Selected = true;

                    btnPlay.PerformClick(); // Play the next song
                }
            }
            else
            {
                MessageBox.Show("Please select a song first.", "Error");
            }
        }
        private void PlaySong(string filePath)
        {
            wavePlayer?.Stop();
            wavePlayer = new WaveOutEvent();
            audioFile = new AudioFileReader(filePath)
            {
                Volume = 0.5f // Set default volume to 50%
            };
            wavePlayer.Init(audioFile);
            wavePlayer.Play();
        }
        public static class Prompt
        {
            public static string ShowDialog(string text, string caption)
            {
                Form prompt = new Form
                {
                    Width = 300,
                    Height = 150,
                    Text = caption
                };

                Label textLabel = new Label { Left = 10, Top = 10, Text = text };
                TextBox inputBox = new TextBox { Left = 10, Top = 40, Width = 260 };
                Button confirmation = new Button { Text = "OK", Left = 200, Width = 70, Top = 70 };

                confirmation.Click += (sender, e) => { prompt.Close(); };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                prompt.ShowDialog();
                return inputBox.Text;
            }
        }

        private void btnOderAlpha_CheckedChanged(object sender, EventArgs e)
        {

            if (listViewPlaylists.SelectedItems.Count > 0)
            {
                listViewSongs.Items.Clear();
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                Playlist playlist = playlists[selectedPlaylist];

                // Order songs alphabetically
                var orderedSongs = playlist.Songs.OrderBy(song => song.Title).ToList();

                // Display ordered songs in ListView
                foreach (var song in orderedSongs)
                {
                    listViewSongs.Items.Add(new ListViewItem(new string[] { song.Title, song.Artist, song.Year.ToString() }));
                }
            }
            else
            {
                MessageBox.Show("Select a playlist to order its songs.", "Error");
            }
        }

        private void btnOrderReverseAlpha_CheckedChanged(object sender, EventArgs e)
        {


            if (listViewPlaylists.SelectedItems.Count > 0)
            {
                listViewSongs.Items.Clear();
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                Playlist playlist = playlists[selectedPlaylist];

                // Order songs in reverse alphabetical order
                var reversedSongs = playlist.Songs.OrderByDescending(song => song.Title).ToList();

                // Display reversed songs in ListView
                foreach (var song in reversedSongs)
                {
                    listViewSongs.Items.Add(new ListViewItem(new string[] { song.Title, song.Artist, song.Year.ToString() }));
                }
            }
            else
            {
                MessageBox.Show("Select a playlist to order its songs.", "Error");
            }
        }

        private void textBoxDescription_TextChanged(object sender, EventArgs e)
        {
            if (listViewPlaylists.SelectedItems.Count > 0)
            {
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                Playlist playlist = playlists[selectedPlaylist];

                // Update the Playlist object description
                playlist.Description = textBoxDescription.Text;

                // Update the Description column in ListView
                listViewPlaylists.SelectedItems[0].SubItems[2].Text = playlist.Description;
            }

        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Select Playlist Image"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBoxPlaylist.ImageLocation = openFileDialog.FileName;
                if (listViewPlaylists.SelectedItems.Count > 0)
                {
                    string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                    Playlist playlist = playlists[selectedPlaylist];
                    playlist.ImagePath = openFileDialog.FileName;
                    listViewPlaylists.SelectedItems[0].SubItems[3].Text = playlist.ImagePath;
                }
            }
        }
        private void listViewPlaylists_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listViewPlaylists.SelectedItems.Count > 0)
            {
                string selectedPlaylist = listViewPlaylists.SelectedItems[0].Text;
                Playlist playlist = playlists[selectedPlaylist];

                // Update the UI with the selected playlist's description and image
                textBoxDescription.Text = playlist.Description;
                pictureBoxPlaylist.ImageLocation = playlist.ImagePath;

                // Clear the song list view
                listViewSongs.Items.Clear();

                // Add songs to the song list view
                foreach (var song in playlist.Songs)
                {
                    ListViewItem item = new ListViewItem(new string[] { song.Title, song.Artist, song.Year.ToString() });
                    listViewSongs.Items.Add(item);
                }
            }
            else
            {
                textBoxDescription.Clear();
                pictureBoxPlaylist.ImageLocation = null;
                listViewSongs.Items.Clear();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Graphical Playlist Management is a free software that let's you create Playlists and gives you the freedom to Customize them how ever you want!", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void ClearColor()
        {

            darkThemeToolStripMenuItem.Checked = false;
            lightThemeToolStripMenuItem.Checked = false;
            redThemeToolStripMenuItem.Checked = false;
            greenThemeToolStripMenuItem.Checked = false;
            blueThemeToolStripMenuItem.Checked = false;
            purpleThemeToolStripMenuItem.Checked = false;
            greyThemeToolStripMenuItem.Checked = false;
            red1ToolStripMenuItem.Checked = false;
            orangeToolStripMenuItem.Checked = false;
            yellowToolStripMenuItem.Checked = false;
            greebToolStripMenuItem.Checked = false;
            blueToolStripMenuItem1.Checked = false;
            purpleToolStripMenuItem.Checked = false;
            pinkToolStripMenuItem.Checked = false;
            redToolStripMenuItem.Checked = false;
            orangeToolStripMenuItem1.Checked = false;
            yellowToolStripMenuItem1.Checked = false;
            greenToolStripMenuItem.Checked = false;
            blueToolStripMenuItem2.Checked = false;
            purpleToolStripMenuItem1.Checked = false;
            pinkToolStripMenuItem1.Checked = false;
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void darkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.DarkGray;
                    control.ForeColor = Color.White;
                }
            }
            darkThemeToolStripMenuItem.Checked = true;
        }

        private void lightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.White;
                    control.ForeColor = Color.Black;
                }
            }
            lightThemeToolStripMenuItem.Checked = true;
        }

        private void redThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Red;
                    control.ForeColor = Color.Black;
                }
            }
            redThemeToolStripMenuItem.Checked = true;
        }

        private void greenThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Green;
                    control.ForeColor = Color.Black;
                }
            }
            greenThemeToolStripMenuItem.Checked = true;
        }

        private void blueThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Blue;
                    control.ForeColor = Color.White;
                }
            }
            blueThemeToolStripMenuItem.Checked = true;
        }

        private void purpleThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Purple;
                    control.ForeColor = Color.White;
                }
            }
            purpleThemeToolStripMenuItem.Checked = true;
        }

        private void greyThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.DarkGray;
                    control.ForeColor = Color.White;
                }
            }
            greyThemeToolStripMenuItem.Checked= true;
        }

        private void red1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Red;
                }
            }
            red1ToolStripMenuItem.Checked = true;
        }

        private void orangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Orange;
                }
            }
            orangeToolStripMenuItem.Checked = true;
        }

        private void yellowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Yellow;
                }
            }
            yellowToolStripMenuItem.Checked = true;
        }

        private void greebToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Green;
                }
            }
            greebToolStripMenuItem.Checked = true;
        }

        private void blueToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Orange;
                }
            }
            blueToolStripMenuItem1.Checked = true;
        }

        private void purpleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Purple;
                }
            }
            purpleToolStripMenuItem1.Checked = true;
        }

        private void pinkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.BackColor = Color.Pink;
                }
            }
            pinkToolStripMenuItem1.Checked = true;
        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Red;
                }
            }
            redToolStripMenuItem.Checked = true;
        }

        private void orangeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Orange;
                }
            }
            orangeToolStripMenuItem1.Checked = true;
        }

        private void yellowToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Yellow;
                }
            }
            yellowToolStripMenuItem1.Checked = true;
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Green;
                }
            }
            greenToolStripMenuItem.Checked= true;
        }

        private void blueToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Blue;
                }
            }
            blueToolStripMenuItem2.Checked= true;
        }

        private void purpleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Purple;
                }
            }
            purpleToolStripMenuItem1.Checked= true;
        }

        private void pinkToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ClearColor();
            foreach (Control control in this.Controls)
            {
                if (control != startMenu)
                {
                    control.ForeColor = Color.Pink;
                }
            }
            pinkToolStripMenuItem1.Checked= true;
        }

        private void gettingStartedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("In the start page, you will be able to create a playlist folder. You can put an image to the playlist and add a title. The Menu also contains the settings to create a playlist and manage it from the menu. Please seek more information on our official page!", "Help", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void volumeUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                // Increase volume by 10%, ensuring it doesn't exceed 1.0f
                audioFile.Volume = Math.Min(audioFile.Volume + 0.1f, 1.0f);
                MessageBox.Show($"Volume increased to: {audioFile.Volume * 100:F0}%", "Volume Up");
            }
        }

        private void volumeDownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                // Decrease volume by 10%, ensuring it doesn't go below 0.0f
                audioFile.Volume = Math.Max(audioFile.Volume - 0.1f, 0.0f);
                MessageBox.Show($"Volume decreased to: {audioFile.Volume * 100:F0}%", "Volume Down");
            }
        }

        private void volumeUpButton_Click(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                // Increase volume by 10%, ensuring it doesn't exceed 1.0f
                audioFile.Volume = Math.Min(audioFile.Volume + 0.1f, 1.0f);
                MessageBox.Show($"Volume increased to: {audioFile.Volume * 100:F0}%", "Volume Up");
            }
        }

        private void volumeDownButton_Click(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                // Decrease volume by 10%, ensuring it doesn't go below 0.0f
                audioFile.Volume = Math.Max(audioFile.Volume - 0.1f, 0.0f);
                MessageBox.Show($"Volume decreased to: {audioFile.Volume * 100:F0}%", "Volume Down");
            }
        }

        private void languagesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var currentPlaylists = playlists;

            switch (languagesComboBox.SelectedIndex)
            {
                case 0:
                    Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en");
                    break;
                case 1:
                    Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("fr-CA");
                    break;
            }
            this.Controls.Clear();
            InitializeComponent();
            UpdateDateTimeLabel();
            playlists = currentPlaylists;
            RestorePlaylists();

        }
        private void RestorePlaylists()
        {
            // Clear the ListView
            listViewPlaylists.Items.Clear();

            // Populate the ListView with playlist data
            foreach (var playlist in playlists.Values)
            {
                var listViewItem = new ListViewItem(playlist.Name);
                listViewItem.SubItems.Add(playlist.Songs.Count.ToString());
                listViewItem.SubItems.Add(playlist.Description);
                listViewItem.SubItems.Add(playlist.ImagePath);

                listViewPlaylists.Items.Add(listViewItem);
            }

            // Ensure that songs for the selected playlist are restored
            if (listViewPlaylists.SelectedItems.Count > 0)
            {
                listViewPlaylists.SelectedItems[0].Selected = true; // Trigger selection event
            }
        }

        private void timerControl_Tick(object sender, EventArgs e)
        {
            UpdateDateTimeLabel();
        }
        private void UpdateDateTimeLabel()
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            dateTimeLabel.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy hh:mm:ss tt", culture);
        }

        private void MusicStreamingGUI_Load(object sender, EventArgs e)
        {
            UpdateDateTimeLabel();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string searchQuery = searchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                MessageBox.Show("Enter a song title or artist to search.", "Error");
                return;
            }
            searchResultListView.Items.Clear();

            foreach (var playlist in playlists.Values)
            {//see if the search match an artist or a song even if it's just a part
                var matchingSongs = playlist.Songs.Where(song =>
                    song.Title.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    song.Artist.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0);

                foreach (var song in matchingSongs)
                {
                    ListViewItem item = new ListViewItem(new string[]
                    {
                song.Title, song.Artist, song.Year.ToString(), playlist.Name
                    });

                    searchResultListView.Items.Add(item);
                }
            }
            if (searchResultListView.Items.Count == 0)
            {
                MessageBox.Show("No matching songs found.", "Search Results");
            }
            else
            {
                // Show search results ListView
                searchResultListView.Visible = true;
                listViewPlaylists.Visible = false; // Hide other views
                listViewSongs.Visible = false;
            }

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            searchResultListView.Visible = false;
            listViewPlaylists.Visible = true;
            listViewSongs.Visible = true;

            // Clear the search query
            searchTextBox.Clear();
        }

        private void orderPlaylistRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            listViewPlaylists.Items.Clear();  // Clear current playlist items

            // Order playlists alphabetically by their name
            var orderedPlaylists = playlists.Keys.OrderBy(playlistName => playlistName).ToList();

            // Add ordered playlists back to the ListView
            foreach (var playlistName in orderedPlaylists)
            {
                var playlist = playlists[playlistName];
                ListViewItem item = new ListViewItem(new string[] { playlist.Name, playlist.Songs.Count.ToString(), playlist.Description, playlist.ImagePath });
                listViewPlaylists.Items.Add(item);
            }
        }

        private void playlistOrderReverseRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            listViewPlaylists.Items.Clear();  // Clear current playlist items

            // Order playlists in reverse alphabetical order by their name
            var reversedPlaylists = playlists.Keys.OrderByDescending(playlistName => playlistName).ToList();

            // Add reversed playlists back to the ListView
            foreach (var playlistName in reversedPlaylists)
            {
                var playlist = playlists[playlistName];
                ListViewItem item = new ListViewItem(new string[] { playlist.Name, playlist.Songs.Count.ToString(), playlist.Description, playlist.ImagePath });
                listViewPlaylists.Items.Add(item);
            }
        }
    }
}
