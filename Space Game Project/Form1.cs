using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices.WindowsRuntime; // I added this for the background so it can move along while playing the game, but I don't know if it works yet. I will test it later.
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Space_Game_Project
{
    public partial class SpaceGame : Form // This is the main class for the SpaceGame, we didn't have enough time to make multiple classes unfortunately, but I will do so after the project is done :D
    {
        //Varaible Declaration
        int playerSpeed, enemySpeed, bulletSpeed;
        bool goLeft, goRight, isGameOver;
        Random rand = new Random();
        int score;
        int lives, maxlives; // current lives and the most lives you can have

        private void label2_Click(object sender, EventArgs e)  //I created this by double clicking no idea, what is it for?, but if I delete it, the game won't run, so I will leave it here for now.
        {

        }

        int level; // This is for the level system, where the game gets harder as you progress through levels.
        int pointsPerLevel; //Its for raising the difficulty when you pass a specific score
        int pointsPerExtraLife; // Its when you win an extra life if you reach a specific amount of points.
        int maxEnemySpeed; // Enemies can't get faster than this
        bool gameStarted; // This is to make sure the game doesn't start until you press enter, and it also makes sure the game doesn't start again when you die.
        int powerUpType; // This is for the powerup system, where you can get a powerup when you destroy an enemy, and it will give you a temporary advantage. 
        int powerUpSpeed;
        int powerUpChance; // This should be self explanatory, you can't be lucky to get the best powerup every time :)
        int powerUpDuration; // This is for the duration of the powerup effect.
        int shieldTicks;
        int slowTicks;
        Image normalPlayerImage;
        Image shieldPlayerImage; // This line and the one before it is just for a defense mechanic, where the player can get a shield powerup that will protect them from one hit. Cause I die a lot lol.
        List<PictureBox> bullets = new List<PictureBox>(); // I added this to make it so you can shoot multiple bullets at once.
        bool spaceHeld;
        int shotCooldown; // This is to make it so you can't spam bullets.
        int ticksSinceLastShot; // for the cooldown between each bullet shot.
        bool isPaused; // This is to make it so you can pause the game.
        int highscore;
        string highScoreFile; // to save the file
        Bitmap backgroundTile; // This is for the background, so it can move downwards while playing the game (OMAR)
        int backgroundOffset; // This is for the background, so it can move downwards while playing the game (OMAR)
        int backgroundSpeed; // this and the line before it are to make sure that the background moves along with the game. (OMAR)
        SoundPlayer shootSound, explosionSound, hurtSound, powerUpSound, levelUpSound, gameOverSound; // This is for the sound effects, but I don't know if it works yet. I will test it later, might use AI to help me with this part. (OMAR)


        
        public SpaceGame() // This is the constructor for the SpaceGame class, which initializes the game and sets up event handlers for key presses and the game loop.
        {
            InitializeComponent();
            _gameTimer.Tick += OpenLoopGame; 
            KeyDown += KeyIsPressedDown; // This is to make sure the game can detect when a key is pressed down
            KeyUp += KeyIsPressedUp; // This is to make sure the game can detect when a key is released
            this.ClientSize = new Size(800, 800);
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Just in case, to make sure the user can't resize the window
            this.MaximizeBox = false; // There is maximize the screen button, but it won't work because of the fixed size. This is just to make sure the user doesn't get confused.
            this.KeyPreview = true; // Just to make sure you can press keys :)
            this.StartPosition = FormStartPosition.CenterScreen; // Just to make sure the game starts in the middle of the screen
            this.DoubleBuffered = true; // This is to make sure the game runs smoothly and doesn't lag, but I don't know if it works yet. I will test it later.
            _messageLabel.Size = new Size(700, 450);
            _messageLabel.Left = (this.ClientSize.Width - _messageLabel.Width) / 2;
            _messageLabel.Top = (this.ClientSize.Height - _messageLabel.Height) / 2;
            playerSpeed = 10;
            enemySpeed = 3;
            bulletSpeed = 7;
            goLeft = false; // this is to make sure the player doesn't move left when the game starts, and it also makes sure the player doesn't move left when you restart.
            goRight = false;// same as the line before, but for the right side.
            isGameOver = false; // This is to make sure the game doesn't end until you die, and it also makes sure the game doesn't end again when you restart.
            score = 0;
            maxlives = 5;
            pointsPerLevel = 5; // This is to make sure the game gets harder when you reach a specific score, I think 5 is a good number, whatchu think? (OMAR)
            pointsPerExtraLife = 10;
            maxEnemySpeed = 20;
            shotCooldown = 8;
            powerUpSpeed = 4;
            powerUpChance = 25; // 25% chance to spawn a powerup when an enemy is destroyed
            powerUpDuration = 250;// 5 seconds of power up duration (generous no??)
            normalPlayerImage = Properties.Resources.player;
            shieldPlayerImage = Properties.Resources.player_Shield;
            loadSounds();
            backgroundSpeed = 2;
            buildBackground();
            makeControlSeeThrough();
            highScoreFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpaceGameHighScore.txt"); // This is to make sure the high score is saved in the AppData folder, so it doesn't get deleted when the game is uninstalled.
            highscore = loadHighScore();
            this.Deactivate += new EventHandler(WindowLostFocus);
            showStartScreen();

        

        }

        private void KeyIsPressedDown(object sender, KeyEventArgs e)
        {
            
           
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }

            if (e.KeyCode == Keys.P && gameStarted == true && isGameOver == false)
            {

                if (isPaused == true)
                    resumeGame();
                else
                    pauseGame();
                return;

            }
            if (isPaused == true) 
            {
                return; // there was a bug here, this is for the game when its paused, so it doesn't allow any other key presses to do anything

            }
            if (gameStarted == false || isGameOver == true) 
            {
                if(e.KeyCode==Keys.Enter)
                {
                    startGame();
                }
                return; // this is for the game when its not started or when its game over, so it doesn't allow any other key presses to do anything
            }
            if (e.KeyCode == Keys.Left)
            {
                goLeft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                spaceHeld = true;
            }

        }

        private void KeyIsPressedUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                spaceHeld = false;
            }
        }
        // Omar
        private void checkMilestone()  // This is for the level system, where the game gets harder as you progress through.
        {

            if (score % pointsPerLevel == 0) // Check if the player has reached a milestone
            {
                
                // Increase level
                level++;
                playSound(levelUpSound);
                if(enemySpeed < maxEnemySpeed)
                {
                    enemySpeed ++;
                }
            }
            if (score % pointsPerExtraLife == 0 && lives < maxlives) // Check if the player has reached a milestone for extra life
            {
                lives++;
                updateHearts();
            }

        }
        //Omar
        private void loselife() // This is for the life system
        {
            lives--;
            updateHearts();
            if(lives>0)
            {
                playSound(hurtSound);
            }
            else
            {
                playSound(gameOverSound);
            }
        }

        //Omar
        private void respawnEnemy(PictureBox enemy)
        {
            enemy.Left = rand.Next(0, this.ClientSize.Width - enemy.Width); // Randomly position the enemy horizontally within the form's width
            enemy.Top = rand.Next(-300, 0); // Randomly position the enemy vertically above the form
        }

        // Shared method
        private void OpenLoopGame(object sender, EventArgs e)
        {
            //Omar
            //Scrolling Background
            backgroundOffset += backgroundSpeed;
            if (backgroundOffset >= backgroundTile.Height)
            {
                backgroundOffset -= backgroundTile.Height; // Reset the offset to create a seamless loop, in other words it helps the background move downwards
            }
            this.Invalidate(); // This will trigger the Paint event to redraw the background with the updated offset (AI helped here)
            //Update Score Label
            _scoreLabel.Text = score.ToString(); // Updates score label
            _levelLabel.Text = level.ToString(); // Updates level label

            //Nouran (Power Ups)
            int currentEnemySpeed = enemySpeed;
            if (shieldTicks > 0)
            {
               shieldTicks--;
                if(shieldTicks==0)
                {
                   _player.Image = normalPlayerImage; //This is to ensure you don't have a shield powerup forever
                }
            }
            if(slowTicks > 0)
            {
                slowTicks--;
                currentEnemySpeed = Math.Max(1, enemySpeed / 2); // Reduce enemy speed when slow powerup is active
            }

            updatePowerLabel();

            //Omar
            //Movement of each element
            //Player Movement
            if (goLeft == true && _player.Left > 0)
                _player.Left -= playerSpeed;

            if (goRight == true && _player.Right < this.ClientSize.Width)
                _player.Left += playerSpeed;

            // This is to keep the player inside the form's window
            if(goLeft==true && _player.Left > 0)
            {
                _player.Left -= playerSpeed; 
            }

            if(goRight == true && _player.Right < this.ClientSize.Width)
            {
                _player.Left += playerSpeed;
            }
            //Enemy Movement
            _enemyOne.Top += currentEnemySpeed; 
            _enemyTwo.Top += currentEnemySpeed;
            _enemyThree.Top += currentEnemySpeed;
            //Nouran (Shooting)
            ticksSinceLastShot++;
            if (spaceHeld == true && ticksSinceLastShot >= shotCooldown) 
            {
                shoot();
                ticksSinceLastShot = 0; //aroubd 6 bullets per sec 
            }

            if (_powerUp.Visible == true) //usually there isnt a powerup so this entire part gets ignored 

            {
                _powerUp.Top += powerUpSpeed;

                if (_powerUp.Bounds.IntersectsWith(_player.Bounds))
                {
                    collectPowerUp(); //The player caught it
                }
                else if (_powerUp.Top > this.ClientSize.Height) //power up touched passed the screen 
                {
                    _powerUp.Visible = false; // this is when you miss a powerup.
                }
            }

            //Omar 
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                //Bullet Movement 
                PictureBox bullet = bullets[i];
                bullet.Top -= bulletSpeed;

                bool bulletUsed = false; // to check if the bullet has been used to hit an enemy
                                         //Intersection Between Bullet and Enemy #1

                if (bullet.Bounds.IntersectsWith(_enemyOne.Bounds))
                {
                    //Score Update
                    destroyEnemy(_enemyOne, true);
                    bulletUsed = true;
                }
                else if (bullet.Bounds.IntersectsWith(_enemyTwo.Bounds))
                {
                    //Score Update
                    destroyEnemy(_enemyTwo, true);
                    bulletUsed = true;
                }
                else if (bullet.Bounds.IntersectsWith(_enemyThree.Bounds))
                {
                    //Score Update
                    destroyEnemy(_enemyThree, true);
                    bulletUsed = true;
                }

                if (bulletUsed == true || bullet.Bottom < 0)
                {
                    removeBullet(i);
                }
            }
            //Omar
            enemyReachedPlayerOrBottom(_enemyOne);
            enemyReachedPlayerOrBottom(_enemyTwo);
            enemyReachedPlayerOrBottom(_enemyThree);

            //Game Over 
            if (lives <= 0)
            {
                isGameOver = true;
                gameOver();
            }
        }

        //Omar 
        private void enemyReachedPlayerOrBottom(PictureBox enemy)
        {
            bool touchedPlayer = enemy.Bounds.IntersectsWith(_player.Bounds);
            bool atBottom = enemy.Top + enemy.Height >= this.ClientSize.Height;
            if (touchedPlayer || atBottom)
            {
                if (touchedPlayer && shieldTicks > 0) //without kosses in life
                {
                    playSound(explosionSound);
                }
                else
                {
                    loselife();
                }
                respawnEnemy(enemy);
            }
        }
        //Omar
        private void destroyEnemy(PictureBox enemy, bool canDropPowerUp)
        {
           
            score++;
            checkMilestone();
            if (canDropPowerUp == true)
            {
                dropPowerUp(enemy);
            }
            respawnEnemy(enemy);
            playSound(explosionSound);

        }

        private void dropPowerUp(PictureBox enemy)
        {
            if (_powerUp.Visible == true)
            {
                return; // Don't drop a new powerup if one is already on the screen
            }
            if (rand.Next(100) >= powerUpChance) 
            {
                return; //increase rarity of powerups, so they don't spawn too often.
            }
            powerUpType = rand.Next(4); 
            if(powerUpType == 0 && lives >= maxlives)
            {
                powerUpType = rand.Next(1, 4); // If the player has max lives, don't drop a health powerup
            }
            if(powerUpType == 0) 
            {
                _powerUp.Image = Properties.Resources.heart;
            }
            else if(powerUpType == 1)
            {
                _powerUp.Image = Properties.Resources.powerShield;
            }
            else if(powerUpType == 2)
            {
                _powerUp.Image = Properties.Resources.powerSlow;
            }
            else if (powerUpType == 3)
                    {
                _powerUp.Image = Properties.Resources.powerBomb;
            }

            _powerUp.Left = enemy.Left + (enemy.Width - _powerUp.Width) / 2;
            _powerUp.Top = enemy.Top + (enemy.Height - _powerUp.Height) / 2;
            _powerUp.Visible = true;
            _powerUp.BringToFront();
        }

        private void collectPowerUp()
        {
            _powerUp.Visible = false; // disable the powerup so it doesn't stay on the screen after being collected
            playSound(powerUpSound);
            if (powerUpType == 0) // Health Powerup
            {
                if (lives < maxlives) //second check to make sure you don't get more than the max lives, just in case.
                {
                    lives++;
                    updateHearts();
                }
            }
            else if (powerUpType == 1) // Shield Powerup
            {
                shieldTicks = powerUpDuration;
                _player.Image = shieldPlayerImage;
            }
            else if (powerUpType == 2) // Slow Powerup
            {
                slowTicks = powerUpDuration;
            }
            else if (powerUpType == 3) // bomb Powerup
            {
                destroyEnemy(_enemyOne, false); // sends false so it doesn't drop a powerup when the enemies are destroyed by the bomb powerup
                destroyEnemy(_enemyTwo, false);
                destroyEnemy(_enemyThree, false);
            }
        }

        private void updatePowerLabel()
        {
            string text = "";

            if (shieldTicks > 0)
            {
                text += "SHIELD"+((shieldTicks + 49) / 50)+"s";
            }
            if (slowTicks > 0)
            {
                text += "SLOW"+((slowTicks + 49) / 50)+"s";
            }
            _powerLabel.Text = text;
        }
        //Omar
        private void updateHearts()
        {

            _heart1.Visible = lives >= 1;
            _heart2.Visible = lives >= 2;
            _heart3.Visible = lives >= 3;
            _heart4.Visible = lives >= 4;
            _heart5.Visible = lives >= 5;

        }
        
        private void showStartScreen()
        {
            gameStarted = false;
            isGameOver = false;
            _gameTimer.Stop();
            resetGame();

            _messageLabel.Text = "Welcome to Space Game!\nUse Left and Right arrow keys to move\nPress Space to shoot\nPress P to pause\nPress Enter to start the game";
            _messageLabel.Visible = true;
            _messageLabel.BringToFront();
        }

        private void gameOver()
        {
            _gameTimer.Stop();
            playSound(gameOverSound);
            bool newRecord = updateHighScore();
            string recordText = newRecord ? "\nNew High Score!" : "Best Score: " + highscore;
            _messageLabel.Text = $"Game Over\nYour score is {score}\nLevel reached: {level}\n{recordText}\nPress Enter to restart";
            _messageLabel.Visible = true;
            _messageLabel.BringToFront();
        }

        private void resetGame()
        {
            score = 0;
            lives = 3;
            level = 1;
            enemySpeed = 3;
            goLeft = false;
            goRight = false;
            isGameOver = false;
            isPaused = false;
            _scoreLabel.Text = "0";
            _levelLabel.Text = "1";
            _highScoreLabel.Text = "Best Score: " + highscore;
            updateHearts();

            shieldTicks = 0;
            slowTicks = 0;
            _player.Image = normalPlayerImage;
            _powerUp.Visible = false;
            _powerLabel.Text = "";

            _player.Left = (this.ClientSize.Width - _player.Width) / 2;
            _player.Top = this.ClientSize.Height - _player.Height - 10;


            _enemyOne.Left = rand.Next(0, this.ClientSize.Width - _enemyOne.Width);
            _enemyTwo.Left = rand.Next(0, this.ClientSize.Width - _enemyTwo.Width);
            _enemyThree.Left = rand.Next(0, this.ClientSize.Width - _enemyThree.Width);

            _enemyOne.Top = rand.Next(-300, 0);
            _enemyTwo.Top = rand.Next(-500, 0);
            _enemyThree.Top = rand.Next(-700, 0);

            clearBullets();
            spaceHeld = false;
            ticksSinceLastShot = shotCooldown; // Allow immediate shooting after reset
        }

        private void startGame()
        {

            resetGame();
            gameStarted = true;
            _messageLabel.Visible = false;
            _gameTimer.Start();

        }

        private void pauseGame()
        {
            isPaused = true;
            _gameTimer.Stop(); //this is what actually freezes the game
            goLeft = false;
            goRight = false;
            spaceHeld = false; //so nothing is stuck held when game is resuned
            _messageLabel.Text = "Game Paused\nPress P to resume";
            _messageLabel.Visible = true;
            _messageLabel.BringToFront();
        }
        private void resumeGame()
        {
            isPaused = false;
            _messageLabel.Visible = false;
            _gameTimer.Start();
        }

        private void WindowLostFocus(object sender, EventArgs e)
        {
            if (gameStarted && !isGameOver && !isPaused) // game is running and not over and not alr paused 
            {
                pauseGame();
            }
        }

        private int loadHighScore()
        {
            if (File.Exists(highScoreFile))
            {
                string content = File.ReadAllText(highScoreFile);
                if (int.TryParse(content, out int savedScore)) //turns text into number 
                {
                    return savedScore;
                }
            }
            return 0; // Default high score if file doesn't exist or is invalid
        }
        
        private bool updateHighScore()
        {
            if (score <= highscore)
            {
                return false; 
            }
            highscore = score;
            File.WriteAllText(highScoreFile, highscore.ToString());
            _highScoreLabel.Text = "Best Score: " + highscore;
            return true;
        }
        
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            updateHighScore();
            base.OnFormClosing(e);
        }
        
        private void makeControlSeeThrough()
        {
            _scoreLabel.BackColor = Color.Transparent;
            _levelLabel.BackColor = Color.Transparent;
            _highScoreLabel.BackColor = Color.Transparent;
            _powerLabel.BackColor = Color.Transparent;
        }
        //nouran
        private void shoot()
        {
            PictureBox bullet = new PictureBox();
            bullet.Image = Properties.Resources.bullet;
            bullet.SizeMode = PictureBoxSizeMode.AutoSize;
            bullet.Left = _player.Left + (_player.Width - bullet.Width) / 2;
            bullet.Top = _player.Top - bullet.Height;
            bullets.Add(bullet); // Add the bullet to the list of bullets
            this.Controls.Add(bullet); // Makes the added bullet visible on the form 
            bullet.BringToFront();
            playSound(shootSound);
            bullet.BackColor = Color.Transparent;
        }
        //nouran
        private void removeBullet(int index)
        {
                
            this.Controls.Remove(bullets[index]); //renoves bullet from screen 
            bullets[index].Dispose(); //free it from memory 
            bullets.RemoveAt(index); //take it out of the list 
            
        }
        //nouran
        private void clearBullets() 
        {
            for(int i = bullets.Count - 1; i >= 0; i--) // Loop backwards to avoid index issues when removing bullets
            {
                removeBullet(i);
            }
        }
        //Omar
        private void loadSounds()
        {
            shootSound = new SoundPlayer(Properties.Resources.shoot); 
            explosionSound = new SoundPlayer(Properties.Resources.explosion);
            hurtSound = new SoundPlayer(Properties.Resources.hurt);
            powerUpSound = new SoundPlayer(Properties.Resources.powerup);
            levelUpSound = new SoundPlayer(Properties.Resources.levelup);
            gameOverSound = new SoundPlayer(Properties.Resources.gameover);
        }
        //  I don't know if it works yet. I will test it later.
        //Omar
        private SoundPlayer makeSound(System.IO.Stream stream)
        {
            try
            {
                SoundPlayer player = new SoundPlayer(stream);
                player.Load();
                return player;
            }
            catch
            {
                return null;        //if a sound can't load, the game simply runs without it
            }
        }
        //Omar
        private void playSound(SoundPlayer sound)
        {
            try // try and catch are used to handle exceptions, which are errors that can occur during the execution.
            {
                if (sound != null)
                {
                    sound.Play();   //Play() does not freeze the game, it plays in the background
                }
            }
            catch
            {
                //no sound card / sound busy: ignore it, the game must keep running
            }
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------
        // This area had some of AI instructions to make the background move downwards.
        // The build background method I had used Ai into making it out of curiosity, plus its an extra to the extra requirements.
        private void buildBackground()
        {
            Image source = Properties.Resources.Final_background; // Load the background image from resources
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            float windowRatio = (float)w / h; // Calculate the aspect ratio, why? because the background image might not have the same aspect ratio as the window.
            int cropW = source.Width; 
            int cropH = (int)(source.Height / windowRatio);
            if (cropH > source.Height)
            {
                cropH = source.Height;
                cropW = (int)(source.Width * windowRatio);
            }
            Rectangle crop = new Rectangle((source.Width - cropW) / 2, (source.Height - cropH) / 2, cropW, cropH); // Crop the image to fit the window's aspect ratio

            using (Bitmap one = new Bitmap(w, h)) // 
            {
                using (Graphics g = Graphics.FromImage(one)) 
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(source, new Rectangle(0, 0, w, h), crop, GraphicsUnit.Pixel);
                }

                backgroundTile = new Bitmap(w, h * 2);
                using (Graphics g = Graphics.FromImage(backgroundTile))
                {
                    g.DrawImage(one, new Rectangle(0, 0, w, h));            //top half: the picture
                    one.RotateFlip(RotateFlipType.RotateNoneFlipY);
                    g.DrawImage(one, new Rectangle(0, h, w, h));            //bottom half: the flipped picture
                }
            }
            backgroundOffset = 0;
        }

        protected override void OnPaintBackground(PaintEventArgs e) 
        {
            if (backgroundTile == null)
            {
                base.OnPaintBackground(e);
                return;
            }
            int w = backgroundTile.Width;
            int h = backgroundTile.Height;
            e.Graphics.DrawImage(backgroundTile, new Rectangle(0, backgroundOffset - h, w, h));
            e.Graphics.DrawImage(backgroundTile, new Rectangle(0, backgroundOffset, w, h));
        }

        //Makes the whole form draw its controls together, which stops the flickering
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;       //WS_EX_COMPOSITED
                return cp;
            }
        }

       
    }
}
