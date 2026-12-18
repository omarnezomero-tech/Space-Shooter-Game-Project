namespace Space_Game_Project
{
    partial class SpaceGame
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
            this._player = new System.Windows.Forms.PictureBox();
            this._enemyTwo = new System.Windows.Forms.PictureBox();
            this._enemyOne = new System.Windows.Forms.PictureBox();
            this._enemyThree = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this._scoreLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this._levelLabel = new System.Windows.Forms.Label();
            this._messageLabel = new System.Windows.Forms.Label();
            this._heart1 = new System.Windows.Forms.PictureBox();
            this._heart2 = new System.Windows.Forms.PictureBox();
            this._heart5 = new System.Windows.Forms.PictureBox();
            this._heart4 = new System.Windows.Forms.PictureBox();
            this._heart3 = new System.Windows.Forms.PictureBox();
            this._gameTimer = new System.Windows.Forms.Timer(this.components);
            this._powerUp = new System.Windows.Forms.PictureBox();
            this._powerLabel = new System.Windows.Forms.Label();
            this._highScoreLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemyTwo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemyOne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemyThree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._powerUp)).BeginInit();
            this.SuspendLayout();
            // 
            // _player
            // 
            this._player.BackColor = System.Drawing.Color.Transparent;
            this._player.Image = global::Space_Game_Project.Properties.Resources.player;
            this._player.Location = new System.Drawing.Point(345, 651);
            this._player.Name = "_player";
            this._player.Size = new System.Drawing.Size(110, 98);
            this._player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._player.TabIndex = 3;
            this._player.TabStop = false;
            // 
            // _enemyTwo
            // 
            this._enemyTwo.BackColor = System.Drawing.Color.Transparent;
            this._enemyTwo.Image = global::Space_Game_Project.Properties.Resources.enemy;
            this._enemyTwo.Location = new System.Drawing.Point(350, 40);
            this._enemyTwo.Name = "_enemyTwo";
            this._enemyTwo.Size = new System.Drawing.Size(100, 85);
            this._enemyTwo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this._enemyTwo.TabIndex = 4;
            this._enemyTwo.TabStop = false;
            // 
            // _enemyOne
            // 
            this._enemyOne.BackColor = System.Drawing.Color.Transparent;
            this._enemyOne.Image = global::Space_Game_Project.Properties.Resources.enemy;
            this._enemyOne.Location = new System.Drawing.Point(600, 160);
            this._enemyOne.Name = "_enemyOne";
            this._enemyOne.Size = new System.Drawing.Size(100, 85);
            this._enemyOne.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this._enemyOne.TabIndex = 5;
            this._enemyOne.TabStop = false;
            // 
            // _enemyThree
            // 
            this._enemyThree.BackColor = System.Drawing.Color.Transparent;
            this._enemyThree.Image = global::Space_Game_Project.Properties.Resources.enemy;
            this._enemyThree.Location = new System.Drawing.Point(100, 100);
            this._enemyThree.Name = "_enemyThree";
            this._enemyThree.Size = new System.Drawing.Size(100, 85);
            this._enemyThree.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this._enemyThree.TabIndex = 6;
            this._enemyThree.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Magneto", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(623, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Score:";
            // 
            // _scoreLabel
            // 
            this._scoreLabel.AutoSize = true;
            this._scoreLabel.BackColor = System.Drawing.Color.Transparent;
            this._scoreLabel.Font = new System.Drawing.Font("Magneto", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._scoreLabel.ForeColor = System.Drawing.Color.White;
            this._scoreLabel.Location = new System.Drawing.Point(717, 25);
            this._scoreLabel.Name = "_scoreLabel";
            this._scoreLabel.Size = new System.Drawing.Size(25, 24);
            this._scoreLabel.TabIndex = 9;
            this._scoreLabel.Text = "0";
            this._scoreLabel.Click += new System.EventHandler(this.label2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Magneto", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(623, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 24);
            this.label2.TabIndex = 10;
            this.label2.Text = "Level:";
            // 
            // _levelLabel
            // 
            this._levelLabel.AutoSize = true;
            this._levelLabel.BackColor = System.Drawing.Color.Transparent;
            this._levelLabel.Font = new System.Drawing.Font("Magneto", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._levelLabel.ForeColor = System.Drawing.Color.White;
            this._levelLabel.Location = new System.Drawing.Point(717, 70);
            this._levelLabel.Name = "_levelLabel";
            this._levelLabel.Size = new System.Drawing.Size(19, 24);
            this._levelLabel.TabIndex = 11;
            this._levelLabel.Text = "1";
            // 
            // _messageLabel
            // 
            this._messageLabel.BackColor = System.Drawing.Color.Transparent;
            this._messageLabel.Font = new System.Drawing.Font("Magneto", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._messageLabel.ForeColor = System.Drawing.Color.White;
            this._messageLabel.Location = new System.Drawing.Point(100, 250);
            this._messageLabel.Name = "_messageLabel";
            this._messageLabel.Size = new System.Drawing.Size(600, 200);
            this._messageLabel.TabIndex = 12;
            this._messageLabel.Text = "Game Over";
            this._messageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._messageLabel.Visible = false;
            // 
            // _heart1
            // 
            this._heart1.BackColor = System.Drawing.Color.Transparent;
            this._heart1.Image = global::Space_Game_Project.Properties.Resources.heart;
            this._heart1.Location = new System.Drawing.Point(12, 12);
            this._heart1.Name = "_heart1";
            this._heart1.Size = new System.Drawing.Size(32, 32);
            this._heart1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._heart1.TabIndex = 13;
            this._heart1.TabStop = false;
            // 
            // _heart2
            // 
            this._heart2.BackColor = System.Drawing.Color.Transparent;
            this._heart2.Image = global::Space_Game_Project.Properties.Resources.heart;
            this._heart2.Location = new System.Drawing.Point(52, 12);
            this._heart2.Name = "_heart2";
            this._heart2.Size = new System.Drawing.Size(32, 32);
            this._heart2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._heart2.TabIndex = 18;
            this._heart2.TabStop = false;
            // 
            // _heart5
            // 
            this._heart5.BackColor = System.Drawing.Color.Transparent;
            this._heart5.Image = global::Space_Game_Project.Properties.Resources.heart;
            this._heart5.Location = new System.Drawing.Point(172, 12);
            this._heart5.Name = "_heart5";
            this._heart5.Size = new System.Drawing.Size(32, 32);
            this._heart5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._heart5.TabIndex = 19;
            this._heart5.TabStop = false;
            // 
            // _heart4
            // 
            this._heart4.BackColor = System.Drawing.Color.Transparent;
            this._heart4.Image = global::Space_Game_Project.Properties.Resources.heart;
            this._heart4.Location = new System.Drawing.Point(132, 12);
            this._heart4.Name = "_heart4";
            this._heart4.Size = new System.Drawing.Size(32, 32);
            this._heart4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._heart4.TabIndex = 20;
            this._heart4.TabStop = false;
            // 
            // _heart3
            // 
            this._heart3.BackColor = System.Drawing.Color.Transparent;
            this._heart3.Image = global::Space_Game_Project.Properties.Resources.heart;
            this._heart3.Location = new System.Drawing.Point(92, 12);
            this._heart3.Name = "_heart3";
            this._heart3.Size = new System.Drawing.Size(32, 32);
            this._heart3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._heart3.TabIndex = 21;
            this._heart3.TabStop = false;
            // 
            // _gameTimer
            // 
            this._gameTimer.Interval = 20;
            // 
            // _powerUp
            // 
            this._powerUp.BackColor = System.Drawing.Color.Transparent;
            this._powerUp.Image = global::Space_Game_Project.Properties.Resources.powerShield;
            this._powerUp.Location = new System.Drawing.Point(71, 326);
            this._powerUp.Name = "_powerUp";
            this._powerUp.Size = new System.Drawing.Size(40, 40);
            this._powerUp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this._powerUp.TabIndex = 22;
            this._powerUp.TabStop = false;
            this._powerUp.Visible = false;
            // 
            // _powerLabel
            // 
            this._powerLabel.AutoSize = true;
            this._powerLabel.BackColor = System.Drawing.Color.Transparent;
            this._powerLabel.Font = new System.Drawing.Font("Bauhaus 93", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._powerLabel.ForeColor = System.Drawing.Color.White;
            this._powerLabel.Location = new System.Drawing.Point(12, 52);
            this._powerLabel.Name = "_powerLabel";
            this._powerLabel.Size = new System.Drawing.Size(97, 21);
            this._powerLabel.TabIndex = 23;
            this._powerLabel.Text = "SHIELD 5s";
            // 
            // _highScoreLabel
            // 
            this._highScoreLabel.AutoSize = true;
            this._highScoreLabel.BackColor = System.Drawing.Color.Transparent;
            this._highScoreLabel.Font = new System.Drawing.Font("Magneto", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._highScoreLabel.ForeColor = System.Drawing.Color.White;
            this._highScoreLabel.Location = new System.Drawing.Point(596, 101);
            this._highScoreLabel.Name = "_highScoreLabel";
            this._highScoreLabel.Size = new System.Drawing.Size(163, 24);
            this._highScoreLabel.TabIndex = 24;
            this._highScoreLabel.Text = " Best Score: 0";
            // 
            // SpaceGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.Controls.Add(this._highScoreLabel);
            this.Controls.Add(this._powerLabel);
            this.Controls.Add(this._powerUp);
            this.Controls.Add(this._messageLabel);
            this.Controls.Add(this._heart3);
            this.Controls.Add(this._heart4);
            this.Controls.Add(this._heart5);
            this.Controls.Add(this._heart2);
            this.Controls.Add(this._heart1);
            this.Controls.Add(this._levelLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this._scoreLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._enemyThree);
            this.Controls.Add(this._enemyOne);
            this.Controls.Add(this._enemyTwo);
            this.Controls.Add(this._player);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "SpaceGame";
            this.Text = "Universe Shooting";
            ((System.ComponentModel.ISupportInitialize)(this._player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemyTwo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemyOne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._enemyThree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._heart3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._powerUp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox _player;
        private System.Windows.Forms.PictureBox _enemyTwo;
        private System.Windows.Forms.PictureBox _enemyOne;
        private System.Windows.Forms.PictureBox _enemyThree;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label _scoreLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label _levelLabel;
        private System.Windows.Forms.Label _messageLabel;
        private System.Windows.Forms.PictureBox _heart1;
        private System.Windows.Forms.PictureBox _heart2;
        private System.Windows.Forms.PictureBox _heart5;
        private System.Windows.Forms.PictureBox _heart4;
        private System.Windows.Forms.PictureBox _heart3;
        private System.Windows.Forms.Timer _gameTimer;
        private System.Windows.Forms.PictureBox _powerUp;
        private System.Windows.Forms.Label _powerLabel;
        private System.Windows.Forms.Label _highScoreLabel;
    }
}

