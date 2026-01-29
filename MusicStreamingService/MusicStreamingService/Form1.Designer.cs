namespace MusicStreamingService
{
    partial class MusicStreamingGUI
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
            if (disposing && (components != null))
            {
                components.Dispose();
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusicStreamingGUI));
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.btnAddPlaylist = new System.Windows.Forms.Button();
            this.btnRemovePlaylist = new System.Windows.Forms.Button();
            this.btnOderAlpha = new System.Windows.Forms.RadioButton();
            this.listViewSongs = new System.Windows.Forms.ListView();
            this.title = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.artist = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.releaseDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnAddSong = new System.Windows.Forms.Button();
            this.btnRemoveSong = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnOrderReverseAlpha = new System.Windows.Forms.RadioButton();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.startMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.themeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colourThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.greenThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blueThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.purpleThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.greyThemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.red1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.orangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yellowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.greebToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blueToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.purpleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pinkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.textColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.orangeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.yellowToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.greenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blueToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.purpleToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pinkToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gettingStartedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listViewPlaylists = new System.Windows.Forms.ListView();
            this.playlistName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.songCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.description = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.image = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.containerGroupBox = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.playlistOrderReverseRadioButton = new System.Windows.Forms.RadioButton();
            this.orderPlaylistRadioButton = new System.Windows.Forms.RadioButton();
            this.dateTimeLabel = new System.Windows.Forms.Label();
            this.volumeDownButton = new System.Windows.Forms.Button();
            this.volumeUpButton = new System.Windows.Forms.Button();
            this.pictureBoxPlaylist = new System.Windows.Forms.PictureBox();
            this.searchResultListView = new System.Windows.Forms.ListView();
            this.titleColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.artistColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.releaseYearColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.languagesComboBox = new System.Windows.Forms.ComboBox();
            this.languageLabel = new System.Windows.Forms.Label();
            this.timerControl = new System.Windows.Forms.Timer(this.components);
            this.searchButton = new System.Windows.Forms.Button();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.backButton = new System.Windows.Forms.Button();
            this.startMenu.SuspendLayout();
            this.containerGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPlaylist)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxDescription
            // 
            resources.ApplyResources(this.textBoxDescription, "textBoxDescription");
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.TextChanged += new System.EventHandler(this.textBoxDescription_TextChanged);
            // 
            // btnAddPlaylist
            // 
            resources.ApplyResources(this.btnAddPlaylist, "btnAddPlaylist");
            this.btnAddPlaylist.Name = "btnAddPlaylist";
            this.btnAddPlaylist.UseVisualStyleBackColor = true;
            this.btnAddPlaylist.Click += new System.EventHandler(this.btnAddPlaylist_Click);
            // 
            // btnRemovePlaylist
            // 
            resources.ApplyResources(this.btnRemovePlaylist, "btnRemovePlaylist");
            this.btnRemovePlaylist.Name = "btnRemovePlaylist";
            this.btnRemovePlaylist.UseVisualStyleBackColor = true;
            this.btnRemovePlaylist.Click += new System.EventHandler(this.btnRemovePlaylist_Click);
            // 
            // btnOderAlpha
            // 
            resources.ApplyResources(this.btnOderAlpha, "btnOderAlpha");
            this.btnOderAlpha.Name = "btnOderAlpha";
            this.btnOderAlpha.TabStop = true;
            this.btnOderAlpha.UseVisualStyleBackColor = true;
            this.btnOderAlpha.CheckedChanged += new System.EventHandler(this.btnOderAlpha_CheckedChanged);
            // 
            // listViewSongs
            // 
            resources.ApplyResources(this.listViewSongs, "listViewSongs");
            this.listViewSongs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.title,
            this.artist,
            this.releaseDate});
            this.listViewSongs.HideSelection = false;
            this.listViewSongs.Name = "listViewSongs";
            this.listViewSongs.UseCompatibleStateImageBehavior = false;
            this.listViewSongs.View = System.Windows.Forms.View.Details;
            // 
            // title
            // 
            resources.ApplyResources(this.title, "title");
            // 
            // artist
            // 
            resources.ApplyResources(this.artist, "artist");
            // 
            // releaseDate
            // 
            resources.ApplyResources(this.releaseDate, "releaseDate");
            // 
            // btnAddSong
            // 
            resources.ApplyResources(this.btnAddSong, "btnAddSong");
            this.btnAddSong.Name = "btnAddSong";
            this.btnAddSong.UseVisualStyleBackColor = true;
            this.btnAddSong.Click += new System.EventHandler(this.btnAddSong_Click);
            // 
            // btnRemoveSong
            // 
            resources.ApplyResources(this.btnRemoveSong, "btnRemoveSong");
            this.btnRemoveSong.Name = "btnRemoveSong";
            this.btnRemoveSong.UseVisualStyleBackColor = true;
            this.btnRemoveSong.Click += new System.EventHandler(this.btnRemoveSong_Click);
            // 
            // btnPlay
            // 
            resources.ApplyResources(this.btnPlay, "btnPlay");
            this.btnPlay.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnPause
            // 
            resources.ApplyResources(this.btnPause, "btnPause");
            this.btnPause.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnPause.Name = "btnPause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnPrevious
            // 
            resources.ApplyResources(this.btnPrevious, "btnPrevious");
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            resources.ApplyResources(this.btnNext, "btnNext");
            this.btnNext.Name = "btnNext";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnOrderReverseAlpha
            // 
            resources.ApplyResources(this.btnOrderReverseAlpha, "btnOrderReverseAlpha");
            this.btnOrderReverseAlpha.Name = "btnOrderReverseAlpha";
            this.btnOrderReverseAlpha.TabStop = true;
            this.btnOrderReverseAlpha.UseVisualStyleBackColor = true;
            this.btnOrderReverseAlpha.CheckedChanged += new System.EventHandler(this.btnOrderReverseAlpha_CheckedChanged);
            // 
            // btnSelectImage
            // 
            resources.ApplyResources(this.btnSelectImage, "btnSelectImage");
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.UseVisualStyleBackColor = true;
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
            // 
            // btnExit
            // 
            resources.ApplyResources(this.btnExit, "btnExit");
            this.btnExit.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnExit.Name = "btnExit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // startMenu
            // 
            resources.ApplyResources(this.startMenu, "startMenu");
            this.startMenu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.startMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.startMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.themeToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.startMenu.Name = "startMenu";
            // 
            // fileToolStripMenuItem
            // 
            resources.ApplyResources(this.fileToolStripMenuItem, "fileToolStripMenuItem");
            this.fileToolStripMenuItem.Checked = true;
            this.fileToolStripMenuItem.CheckOnClick = true;
            this.fileToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            // 
            // aboutToolStripMenuItem
            // 
            resources.ApplyResources(this.aboutToolStripMenuItem, "aboutToolStripMenuItem");
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            resources.ApplyResources(this.exitToolStripMenuItem, "exitToolStripMenuItem");
            this.exitToolStripMenuItem.CheckOnClick = true;
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // themeToolStripMenuItem
            // 
            resources.ApplyResources(this.themeToolStripMenuItem, "themeToolStripMenuItem");
            this.themeToolStripMenuItem.Checked = true;
            this.themeToolStripMenuItem.CheckOnClick = true;
            this.themeToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.themeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.darkThemeToolStripMenuItem,
            this.lightThemeToolStripMenuItem,
            this.colourThemeToolStripMenuItem,
            this.customizeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            // 
            // darkThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.darkThemeToolStripMenuItem, "darkThemeToolStripMenuItem");
            this.darkThemeToolStripMenuItem.CheckOnClick = true;
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.Click += new System.EventHandler(this.darkThemeToolStripMenuItem_Click);
            // 
            // lightThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.lightThemeToolStripMenuItem, "lightThemeToolStripMenuItem");
            this.lightThemeToolStripMenuItem.Checked = true;
            this.lightThemeToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.Click += new System.EventHandler(this.lightThemeToolStripMenuItem_Click);
            // 
            // colourThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.colourThemeToolStripMenuItem, "colourThemeToolStripMenuItem");
            this.colourThemeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.redThemeToolStripMenuItem,
            this.greenThemeToolStripMenuItem,
            this.blueThemeToolStripMenuItem,
            this.purpleThemeToolStripMenuItem,
            this.greyThemeToolStripMenuItem});
            this.colourThemeToolStripMenuItem.Name = "colourThemeToolStripMenuItem";
            // 
            // redThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.redThemeToolStripMenuItem, "redThemeToolStripMenuItem");
            this.redThemeToolStripMenuItem.CheckOnClick = true;
            this.redThemeToolStripMenuItem.Name = "redThemeToolStripMenuItem";
            this.redThemeToolStripMenuItem.Click += new System.EventHandler(this.redThemeToolStripMenuItem_Click);
            // 
            // greenThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.greenThemeToolStripMenuItem, "greenThemeToolStripMenuItem");
            this.greenThemeToolStripMenuItem.CheckOnClick = true;
            this.greenThemeToolStripMenuItem.Name = "greenThemeToolStripMenuItem";
            this.greenThemeToolStripMenuItem.Click += new System.EventHandler(this.greenThemeToolStripMenuItem_Click);
            // 
            // blueThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.blueThemeToolStripMenuItem, "blueThemeToolStripMenuItem");
            this.blueThemeToolStripMenuItem.CheckOnClick = true;
            this.blueThemeToolStripMenuItem.Name = "blueThemeToolStripMenuItem";
            this.blueThemeToolStripMenuItem.Click += new System.EventHandler(this.blueThemeToolStripMenuItem_Click);
            // 
            // purpleThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.purpleThemeToolStripMenuItem, "purpleThemeToolStripMenuItem");
            this.purpleThemeToolStripMenuItem.CheckOnClick = true;
            this.purpleThemeToolStripMenuItem.Name = "purpleThemeToolStripMenuItem";
            this.purpleThemeToolStripMenuItem.Click += new System.EventHandler(this.purpleThemeToolStripMenuItem_Click);
            // 
            // greyThemeToolStripMenuItem
            // 
            resources.ApplyResources(this.greyThemeToolStripMenuItem, "greyThemeToolStripMenuItem");
            this.greyThemeToolStripMenuItem.CheckOnClick = true;
            this.greyThemeToolStripMenuItem.Name = "greyThemeToolStripMenuItem";
            this.greyThemeToolStripMenuItem.Click += new System.EventHandler(this.greyThemeToolStripMenuItem_Click);
            // 
            // customizeToolStripMenuItem
            // 
            resources.ApplyResources(this.customizeToolStripMenuItem, "customizeToolStripMenuItem");
            this.customizeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fontToolStripMenuItem,
            this.textColorToolStripMenuItem});
            this.customizeToolStripMenuItem.Name = "customizeToolStripMenuItem";
            // 
            // fontToolStripMenuItem
            // 
            resources.ApplyResources(this.fontToolStripMenuItem, "fontToolStripMenuItem");
            this.fontToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.red1ToolStripMenuItem,
            this.orangeToolStripMenuItem,
            this.yellowToolStripMenuItem,
            this.greebToolStripMenuItem,
            this.blueToolStripMenuItem1,
            this.purpleToolStripMenuItem,
            this.pinkToolStripMenuItem});
            this.fontToolStripMenuItem.Name = "fontToolStripMenuItem";
            // 
            // red1ToolStripMenuItem
            // 
            resources.ApplyResources(this.red1ToolStripMenuItem, "red1ToolStripMenuItem");
            this.red1ToolStripMenuItem.CheckOnClick = true;
            this.red1ToolStripMenuItem.Name = "red1ToolStripMenuItem";
            this.red1ToolStripMenuItem.Click += new System.EventHandler(this.red1ToolStripMenuItem_Click);
            // 
            // orangeToolStripMenuItem
            // 
            resources.ApplyResources(this.orangeToolStripMenuItem, "orangeToolStripMenuItem");
            this.orangeToolStripMenuItem.CheckOnClick = true;
            this.orangeToolStripMenuItem.Name = "orangeToolStripMenuItem";
            this.orangeToolStripMenuItem.Click += new System.EventHandler(this.orangeToolStripMenuItem_Click);
            // 
            // yellowToolStripMenuItem
            // 
            resources.ApplyResources(this.yellowToolStripMenuItem, "yellowToolStripMenuItem");
            this.yellowToolStripMenuItem.CheckOnClick = true;
            this.yellowToolStripMenuItem.Name = "yellowToolStripMenuItem";
            this.yellowToolStripMenuItem.Click += new System.EventHandler(this.yellowToolStripMenuItem_Click);
            // 
            // greebToolStripMenuItem
            // 
            resources.ApplyResources(this.greebToolStripMenuItem, "greebToolStripMenuItem");
            this.greebToolStripMenuItem.CheckOnClick = true;
            this.greebToolStripMenuItem.Name = "greebToolStripMenuItem";
            this.greebToolStripMenuItem.Click += new System.EventHandler(this.greebToolStripMenuItem_Click);
            // 
            // blueToolStripMenuItem1
            // 
            resources.ApplyResources(this.blueToolStripMenuItem1, "blueToolStripMenuItem1");
            this.blueToolStripMenuItem1.CheckOnClick = true;
            this.blueToolStripMenuItem1.Name = "blueToolStripMenuItem1";
            this.blueToolStripMenuItem1.Click += new System.EventHandler(this.blueToolStripMenuItem1_Click);
            // 
            // purpleToolStripMenuItem
            // 
            resources.ApplyResources(this.purpleToolStripMenuItem, "purpleToolStripMenuItem");
            this.purpleToolStripMenuItem.CheckOnClick = true;
            this.purpleToolStripMenuItem.Name = "purpleToolStripMenuItem";
            this.purpleToolStripMenuItem.Click += new System.EventHandler(this.purpleToolStripMenuItem_Click);
            // 
            // pinkToolStripMenuItem
            // 
            resources.ApplyResources(this.pinkToolStripMenuItem, "pinkToolStripMenuItem");
            this.pinkToolStripMenuItem.CheckOnClick = true;
            this.pinkToolStripMenuItem.Name = "pinkToolStripMenuItem";
            this.pinkToolStripMenuItem.Click += new System.EventHandler(this.pinkToolStripMenuItem_Click);
            // 
            // textColorToolStripMenuItem
            // 
            resources.ApplyResources(this.textColorToolStripMenuItem, "textColorToolStripMenuItem");
            this.textColorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.redToolStripMenuItem,
            this.orangeToolStripMenuItem1,
            this.yellowToolStripMenuItem1,
            this.greenToolStripMenuItem,
            this.blueToolStripMenuItem2,
            this.purpleToolStripMenuItem1,
            this.pinkToolStripMenuItem1});
            this.textColorToolStripMenuItem.Name = "textColorToolStripMenuItem";
            // 
            // redToolStripMenuItem
            // 
            resources.ApplyResources(this.redToolStripMenuItem, "redToolStripMenuItem");
            this.redToolStripMenuItem.CheckOnClick = true;
            this.redToolStripMenuItem.Name = "redToolStripMenuItem";
            this.redToolStripMenuItem.Click += new System.EventHandler(this.redToolStripMenuItem_Click);
            // 
            // orangeToolStripMenuItem1
            // 
            resources.ApplyResources(this.orangeToolStripMenuItem1, "orangeToolStripMenuItem1");
            this.orangeToolStripMenuItem1.CheckOnClick = true;
            this.orangeToolStripMenuItem1.Name = "orangeToolStripMenuItem1";
            this.orangeToolStripMenuItem1.Click += new System.EventHandler(this.orangeToolStripMenuItem1_Click);
            // 
            // yellowToolStripMenuItem1
            // 
            resources.ApplyResources(this.yellowToolStripMenuItem1, "yellowToolStripMenuItem1");
            this.yellowToolStripMenuItem1.CheckOnClick = true;
            this.yellowToolStripMenuItem1.Name = "yellowToolStripMenuItem1";
            this.yellowToolStripMenuItem1.Click += new System.EventHandler(this.yellowToolStripMenuItem1_Click);
            // 
            // greenToolStripMenuItem
            // 
            resources.ApplyResources(this.greenToolStripMenuItem, "greenToolStripMenuItem");
            this.greenToolStripMenuItem.CheckOnClick = true;
            this.greenToolStripMenuItem.Name = "greenToolStripMenuItem";
            this.greenToolStripMenuItem.Click += new System.EventHandler(this.greenToolStripMenuItem_Click);
            // 
            // blueToolStripMenuItem2
            // 
            resources.ApplyResources(this.blueToolStripMenuItem2, "blueToolStripMenuItem2");
            this.blueToolStripMenuItem2.CheckOnClick = true;
            this.blueToolStripMenuItem2.Name = "blueToolStripMenuItem2";
            this.blueToolStripMenuItem2.Click += new System.EventHandler(this.blueToolStripMenuItem2_Click);
            // 
            // purpleToolStripMenuItem1
            // 
            resources.ApplyResources(this.purpleToolStripMenuItem1, "purpleToolStripMenuItem1");
            this.purpleToolStripMenuItem1.CheckOnClick = true;
            this.purpleToolStripMenuItem1.Name = "purpleToolStripMenuItem1";
            this.purpleToolStripMenuItem1.Click += new System.EventHandler(this.purpleToolStripMenuItem1_Click);
            // 
            // pinkToolStripMenuItem1
            // 
            resources.ApplyResources(this.pinkToolStripMenuItem1, "pinkToolStripMenuItem1");
            this.pinkToolStripMenuItem1.CheckOnClick = true;
            this.pinkToolStripMenuItem1.Name = "pinkToolStripMenuItem1";
            this.pinkToolStripMenuItem1.Click += new System.EventHandler(this.pinkToolStripMenuItem1_Click);
            // 
            // helpToolStripMenuItem
            // 
            resources.ApplyResources(this.helpToolStripMenuItem, "helpToolStripMenuItem");
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gettingStartedToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            // 
            // gettingStartedToolStripMenuItem
            // 
            resources.ApplyResources(this.gettingStartedToolStripMenuItem, "gettingStartedToolStripMenuItem");
            this.gettingStartedToolStripMenuItem.Name = "gettingStartedToolStripMenuItem";
            this.gettingStartedToolStripMenuItem.Click += new System.EventHandler(this.gettingStartedToolStripMenuItem_Click);
            // 
            // listViewPlaylists
            // 
            resources.ApplyResources(this.listViewPlaylists, "listViewPlaylists");
            this.listViewPlaylists.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.playlistName,
            this.songCount,
            this.description,
            this.image});
            this.listViewPlaylists.HideSelection = false;
            this.listViewPlaylists.Name = "listViewPlaylists";
            this.listViewPlaylists.UseCompatibleStateImageBehavior = false;
            this.listViewPlaylists.View = System.Windows.Forms.View.Details;
            this.listViewPlaylists.SelectedIndexChanged += new System.EventHandler(this.listViewPlaylists_SelectedIndexChanged_1);
            // 
            // playlistName
            // 
            resources.ApplyResources(this.playlistName, "playlistName");
            // 
            // songCount
            // 
            resources.ApplyResources(this.songCount, "songCount");
            // 
            // description
            // 
            resources.ApplyResources(this.description, "description");
            // 
            // image
            // 
            resources.ApplyResources(this.image, "image");
            // 
            // containerGroupBox
            // 
            resources.ApplyResources(this.containerGroupBox, "containerGroupBox");
            this.containerGroupBox.Controls.Add(this.label1);
            this.containerGroupBox.Controls.Add(this.playlistOrderReverseRadioButton);
            this.containerGroupBox.Controls.Add(this.orderPlaylistRadioButton);
            this.containerGroupBox.Controls.Add(this.dateTimeLabel);
            this.containerGroupBox.Controls.Add(this.volumeDownButton);
            this.containerGroupBox.Controls.Add(this.volumeUpButton);
            this.containerGroupBox.Controls.Add(this.listViewPlaylists);
            this.containerGroupBox.Controls.Add(this.btnRemovePlaylist);
            this.containerGroupBox.Controls.Add(this.btnAddPlaylist);
            this.containerGroupBox.Controls.Add(this.btnOderAlpha);
            this.containerGroupBox.Controls.Add(this.btnOrderReverseAlpha);
            this.containerGroupBox.Controls.Add(this.listViewSongs);
            this.containerGroupBox.Controls.Add(this.textBoxDescription);
            this.containerGroupBox.Controls.Add(this.btnPrevious);
            this.containerGroupBox.Controls.Add(this.btnSelectImage);
            this.containerGroupBox.Controls.Add(this.pictureBoxPlaylist);
            this.containerGroupBox.Controls.Add(this.btnAddSong);
            this.containerGroupBox.Controls.Add(this.btnNext);
            this.containerGroupBox.Controls.Add(this.btnRemoveSong);
            this.containerGroupBox.Controls.Add(this.btnPause);
            this.containerGroupBox.Controls.Add(this.btnExit);
            this.containerGroupBox.Controls.Add(this.btnPlay);
            this.containerGroupBox.Controls.Add(this.searchResultListView);
            this.containerGroupBox.Name = "containerGroupBox";
            this.containerGroupBox.TabStop = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // playlistOrderReverseRadioButton
            // 
            resources.ApplyResources(this.playlistOrderReverseRadioButton, "playlistOrderReverseRadioButton");
            this.playlistOrderReverseRadioButton.Name = "playlistOrderReverseRadioButton";
            this.playlistOrderReverseRadioButton.TabStop = true;
            this.playlistOrderReverseRadioButton.UseVisualStyleBackColor = true;
            this.playlistOrderReverseRadioButton.CheckedChanged += new System.EventHandler(this.playlistOrderReverseRadioButton_CheckedChanged);
            // 
            // orderPlaylistRadioButton
            // 
            resources.ApplyResources(this.orderPlaylistRadioButton, "orderPlaylistRadioButton");
            this.orderPlaylistRadioButton.Name = "orderPlaylistRadioButton";
            this.orderPlaylistRadioButton.TabStop = true;
            this.orderPlaylistRadioButton.UseVisualStyleBackColor = true;
            this.orderPlaylistRadioButton.CheckedChanged += new System.EventHandler(this.orderPlaylistRadioButton_CheckedChanged);
            // 
            // dateTimeLabel
            // 
            resources.ApplyResources(this.dateTimeLabel, "dateTimeLabel");
            this.dateTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dateTimeLabel.Name = "dateTimeLabel";
            // 
            // volumeDownButton
            // 
            resources.ApplyResources(this.volumeDownButton, "volumeDownButton");
            this.volumeDownButton.Name = "volumeDownButton";
            this.volumeDownButton.UseVisualStyleBackColor = true;
            this.volumeDownButton.Click += new System.EventHandler(this.volumeDownButton_Click);
            // 
            // volumeUpButton
            // 
            resources.ApplyResources(this.volumeUpButton, "volumeUpButton");
            this.volumeUpButton.Name = "volumeUpButton";
            this.volumeUpButton.UseVisualStyleBackColor = true;
            this.volumeUpButton.Click += new System.EventHandler(this.volumeUpButton_Click);
            // 
            // pictureBoxPlaylist
            // 
            resources.ApplyResources(this.pictureBoxPlaylist, "pictureBoxPlaylist");
            this.pictureBoxPlaylist.Name = "pictureBoxPlaylist";
            this.pictureBoxPlaylist.TabStop = false;
            // 
            // searchResultListView
            // 
            resources.ApplyResources(this.searchResultListView, "searchResultListView");
            this.searchResultListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.titleColumnHeader,
            this.artistColumnHeader,
            this.releaseYearColumnHeader});
            this.searchResultListView.HideSelection = false;
            this.searchResultListView.Name = "searchResultListView";
            this.searchResultListView.UseCompatibleStateImageBehavior = false;
            this.searchResultListView.View = System.Windows.Forms.View.Details;
            // 
            // titleColumnHeader
            // 
            resources.ApplyResources(this.titleColumnHeader, "titleColumnHeader");
            // 
            // artistColumnHeader
            // 
            resources.ApplyResources(this.artistColumnHeader, "artistColumnHeader");
            // 
            // releaseYearColumnHeader
            // 
            resources.ApplyResources(this.releaseYearColumnHeader, "releaseYearColumnHeader");
            // 
            // languagesComboBox
            // 
            resources.ApplyResources(this.languagesComboBox, "languagesComboBox");
            this.languagesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.languagesComboBox.FormattingEnabled = true;
            this.languagesComboBox.Items.AddRange(new object[] {
            resources.GetString("languagesComboBox.Items"),
            resources.GetString("languagesComboBox.Items1")});
            this.languagesComboBox.Name = "languagesComboBox";
            this.languagesComboBox.SelectedIndexChanged += new System.EventHandler(this.languagesComboBox_SelectedIndexChanged);
            // 
            // languageLabel
            // 
            resources.ApplyResources(this.languageLabel, "languageLabel");
            this.languageLabel.BackColor = System.Drawing.SystemColors.HighlightText;
            this.languageLabel.Name = "languageLabel";
            // 
            // timerControl
            // 
            this.timerControl.Enabled = true;
            this.timerControl.Interval = 1000;
            this.timerControl.Tick += new System.EventHandler(this.timerControl_Tick);
            // 
            // searchButton
            // 
            resources.ApplyResources(this.searchButton, "searchButton");
            this.searchButton.Name = "searchButton";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // searchTextBox
            // 
            resources.ApplyResources(this.searchTextBox, "searchTextBox");
            this.searchTextBox.Name = "searchTextBox";
            // 
            // backButton
            // 
            resources.ApplyResources(this.backButton, "backButton");
            this.backButton.Name = "backButton";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // MusicStreamingGUI
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.searchTextBox);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.languageLabel);
            this.Controls.Add(this.languagesComboBox);
            this.Controls.Add(this.containerGroupBox);
            this.Controls.Add(this.startMenu);
            this.Name = "MusicStreamingGUI";
            this.Load += new System.EventHandler(this.MusicStreamingGUI_Load);
            this.startMenu.ResumeLayout(false);
            this.startMenu.PerformLayout();
            this.containerGroupBox.ResumeLayout(false);
            this.containerGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPlaylist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBoxPlaylist;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Button btnAddPlaylist;
        private System.Windows.Forms.Button btnRemovePlaylist;
        private System.Windows.Forms.RadioButton btnOderAlpha;
        private System.Windows.Forms.ListView listViewSongs;
        private System.Windows.Forms.Button btnAddSong;
        private System.Windows.Forms.Button btnRemoveSong;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.RadioButton btnOrderReverseAlpha;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.MenuStrip startMenu;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem themeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem darkThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lightThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem colourThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem greenThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blueThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem purpleThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem greyThemeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fontToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem red1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem orangeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yellowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem greebToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blueToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem purpleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pinkToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem textColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem orangeToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem yellowToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem greenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blueToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem purpleToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem pinkToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gettingStartedToolStripMenuItem;
        private System.Windows.Forms.ListView listViewPlaylists;
        private System.Windows.Forms.GroupBox containerGroupBox;
        private System.Windows.Forms.Button volumeDownButton;
        private System.Windows.Forms.Button volumeUpButton;
        private System.Windows.Forms.ColumnHeader title;
        private System.Windows.Forms.ColumnHeader playlistName;
        private System.Windows.Forms.ColumnHeader songCount;
        private System.Windows.Forms.ColumnHeader description;
        private System.Windows.Forms.ColumnHeader image;
        private System.Windows.Forms.ColumnHeader artist;
        private System.Windows.Forms.ColumnHeader releaseDate;
        private System.Windows.Forms.ComboBox languagesComboBox;
        private System.Windows.Forms.Label languageLabel;
        private System.Windows.Forms.Label dateTimeLabel;
        private System.Windows.Forms.Timer timerControl;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.ListView searchResultListView;
        private System.Windows.Forms.ColumnHeader titleColumnHeader;
        private System.Windows.Forms.ColumnHeader artistColumnHeader;
        private System.Windows.Forms.ColumnHeader releaseYearColumnHeader;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.RadioButton playlistOrderReverseRadioButton;
        private System.Windows.Forms.RadioButton orderPlaylistRadioButton;
        private System.Windows.Forms.Label label1;
    }
}

