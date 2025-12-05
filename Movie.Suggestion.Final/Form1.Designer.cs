namespace Movie.Suggestion.Final
{
    partial class Form1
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
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.btnPick = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowPanelMovies = new System.Windows.Forms.Panel();
            this.comboBoxRating = new System.Windows.Forms.ComboBox();
            this.checkedListGenres = new System.Windows.Forms.CheckBox();
            this.numericUpDownFromYear = new System.Windows.Forms.NumericUpDown();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.numericUpDownToYear = new System.Windows.Forms.NumericUpDown();
            this.pictureBoxPoster = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelRuntime = new System.Windows.Forms.Label();
            this.labelYear = new System.Windows.Forms.Label();
            this.btnFavorite = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFromYear)).BeginInit();
            this.panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownToYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPoster)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(68, 37);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(113, 22);
            this.textBoxSearch.TabIndex = 0;
            // 
            // btnPick
            // 
            this.btnPick.Location = new System.Drawing.Point(47, 94);
            this.btnPick.Name = "btnPick";
            this.btnPick.Size = new System.Drawing.Size(134, 23);
            this.btnPick.TabIndex = 1;
            this.btnPick.Text = "Pick a Movie";
            this.btnPick.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(12, 144);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 100);
            this.flowLayoutPanel1.TabIndex = 2;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // flowPanelMovies
            // 
            this.flowPanelMovies.Location = new System.Drawing.Point(253, 135);
            this.flowPanelMovies.Name = "flowPanelMovies";
            this.flowPanelMovies.Size = new System.Drawing.Size(281, 177);
            this.flowPanelMovies.TabIndex = 3;
            // 
            // comboBoxRating
            // 
            this.comboBoxRating.FormattingEnabled = true;
            this.comboBoxRating.Location = new System.Drawing.Point(47, 277);
            this.comboBoxRating.Name = "comboBoxRating";
            this.comboBoxRating.Size = new System.Drawing.Size(121, 24);
            this.comboBoxRating.TabIndex = 4;
            this.comboBoxRating.Text = "ApplyFilters()";
            // 
            // checkedListGenres
            // 
            this.checkedListGenres.AutoSize = true;
            this.checkedListGenres.Location = new System.Drawing.Point(253, 353);
            this.checkedListGenres.Name = "checkedListGenres";
            this.checkedListGenres.Size = new System.Drawing.Size(108, 20);
            this.checkedListGenres.TabIndex = 5;
            this.checkedListGenres.Text = "ApplyFilters()";
            this.checkedListGenres.UseVisualStyleBackColor = true;
            // 
            // numericUpDownFromYear
            // 
            this.numericUpDownFromYear.Location = new System.Drawing.Point(414, 351);
            this.numericUpDownFromYear.Name = "numericUpDownFromYear";
            this.numericUpDownFromYear.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownFromYear.TabIndex = 6;
            // 
            // panelDetails
            // 
            this.panelDetails.Controls.Add(this.btnFavorite);
            this.panelDetails.Controls.Add(this.labelYear);
            this.panelDetails.Controls.Add(this.labelRuntime);
            this.panelDetails.Controls.Add(this.labelTitle);
            this.panelDetails.Controls.Add(this.pictureBoxPoster);
            this.panelDetails.Location = new System.Drawing.Point(738, 37);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Size = new System.Drawing.Size(471, 600);
            this.panelDetails.TabIndex = 7;
            this.panelDetails.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // numericUpDownToYear
            // 
            this.numericUpDownToYear.Location = new System.Drawing.Point(414, 388);
            this.numericUpDownToYear.Name = "numericUpDownToYear";
            this.numericUpDownToYear.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownToYear.TabIndex = 8;
            // 
            // pictureBoxPoster
            // 
            this.pictureBoxPoster.Location = new System.Drawing.Point(145, 80);
            this.pictureBoxPoster.Name = "pictureBoxPoster";
            this.pictureBoxPoster.Size = new System.Drawing.Size(172, 184);
            this.pictureBoxPoster.TabIndex = 0;
            this.pictureBoxPoster.TabStop = false;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(74, 40);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(44, 16);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "label1";
            // 
            // labelRuntime
            // 
            this.labelRuntime.AutoSize = true;
            this.labelRuntime.Location = new System.Drawing.Point(373, 40);
            this.labelRuntime.Name = "labelRuntime";
            this.labelRuntime.Size = new System.Drawing.Size(44, 16);
            this.labelRuntime.TabIndex = 2;
            this.labelRuntime.Text = "label1";
            // 
            // labelYear
            // 
            this.labelYear.AutoSize = true;
            this.labelYear.Location = new System.Drawing.Point(213, 40);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(44, 16);
            this.labelYear.TabIndex = 3;
            this.labelYear.Text = "label1";
            // 
            // btnFavorite
            // 
            this.btnFavorite.Location = new System.Drawing.Point(193, 313);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Size = new System.Drawing.Size(86, 34);
            this.btnFavorite.TabIndex = 4;
            this.btnFavorite.Text = "♡";
            this.btnFavorite.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1237, 669);
            this.Controls.Add(this.numericUpDownToYear);
            this.Controls.Add(this.panelDetails);
            this.Controls.Add(this.numericUpDownFromYear);
            this.Controls.Add(this.checkedListGenres);
            this.Controls.Add(this.comboBoxRating);
            this.Controls.Add(this.flowPanelMovies);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.btnPick);
            this.Controls.Add(this.textBoxSearch);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFromYear)).EndInit();
            this.panelDetails.ResumeLayout(false);
            this.panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownToYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPoster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button btnPick;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel flowPanelMovies;
        private System.Windows.Forms.ComboBox comboBoxRating;
        private System.Windows.Forms.CheckBox checkedListGenres;
        private System.Windows.Forms.NumericUpDown numericUpDownFromYear;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.NumericUpDown numericUpDownToYear;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.Label labelRuntime;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBoxPoster;
        private System.Windows.Forms.Button btnFavorite;
    }
}

