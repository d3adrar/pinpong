using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace PongGame
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer gameTimer;
        private bool isGameRunning = false;
        private double ballSpeedX = 5, ballSpeedY = 3;
        private int leftScore = 0, rightScore = 0;
        private bool upPressed = false, downPressed = false;

        private const double SPEED_MULTIPLIER = 1.05;  // Коэффициент ускорения мяча
        private const double MAX_BALL_SPEED = 12;      // Максимальная скорость мяча

        public MainWindow()
        {
            InitializeComponent();
            gameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.W) upPressed = true;
            if (e.Key == Key.S) downPressed = true;
            if (e.Key == Key.Space && !isGameRunning)
            {
                StartGame();
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.W) upPressed = false;
            if (e.Key == Key.S) downPressed = false;
        }

        private void StartGame()
        {
            isGameRunning = true;
            Instructions.Visibility = Visibility.Hidden;
            ResetBall();
            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            MovePaddles();
            MoveBall();
            CheckCollisions();
            UpdateScore();
        }

        private void MovePaddles()
        {
            // Левая ракетка игрока
            double leftTop = Canvas.GetTop(LeftPaddle);
            if (upPressed && leftTop > 0) Canvas.SetTop(LeftPaddle, leftTop - 6);
            if (downPressed && leftTop < GameCanvas.Height - LeftPaddle.Height) Canvas.SetTop(LeftPaddle, leftTop + 6);

            // Правая ракетка - простой ИИ (следит за мячом)
            double rightTop = Canvas.GetTop(RightPaddle);
            double ballTop = Canvas.GetTop(Ball);
            if (rightTop + RightPaddle.Height / 2 < ballTop) Canvas.SetTop(RightPaddle, rightTop + 4);
            else if (rightTop + RightPaddle.Height / 2 > ballTop) Canvas.SetTop(RightPaddle, rightTop - 4);
        }

        private void MoveBall()
        {
            double ballLeft = Canvas.GetLeft(Ball) + ballSpeedX;
            double ballTop = Canvas.GetTop(Ball) + ballSpeedY;
            Canvas.SetLeft(Ball, ballLeft);
            Canvas.SetTop(Ball, ballTop);
        }

        private void CheckCollisions()
        {
            double ballLeft = Canvas.GetLeft(Ball);
            double ballTop = Canvas.GetTop(Ball);
            double ballRight = ballLeft + Ball.Width;
            double ballBottom = ballTop + Ball.Height;

            
            if (ballTop <= 0 || ballBottom >= GameCanvas.Height)
                ballSpeedY = -ballSpeedY;

            
            if (ballLeft <= 50 && ballTop >= Canvas.GetTop(LeftPaddle) && ballBottom <= Canvas.GetTop(LeftPaddle) + LeftPaddle.Height)
            {
                ballSpeedX = -ballSpeedX;
                AccelerateBall();
            }

            
            if (ballRight >= 730 && ballTop >= Canvas.GetTop(RightPaddle) && ballBottom <= Canvas.GetTop(RightPaddle) + RightPaddle.Height)
            {
                ballSpeedX = -ballSpeedX;
                AccelerateBall();
            }

            
            if (ballLeft < 0)
            {
                rightScore++;
                ResetBall();
            }
            if (ballRight > GameCanvas.Width)
            {
                leftScore++;
                ResetBall();
            }
        }

        private void AccelerateBall()
        {
            ballSpeedX *= SPEED_MULTIPLIER;
            ballSpeedY *= SPEED_MULTIPLIER;

            
            if (Math.Abs(ballSpeedX) > MAX_BALL_SPEED)
                ballSpeedX = Math.Sign(ballSpeedX) * MAX_BALL_SPEED;
            if (Math.Abs(ballSpeedY) > MAX_BALL_SPEED)
                ballSpeedY = Math.Sign(ballSpeedY) * MAX_BALL_SPEED;
        }

        private void ResetBall()
        {
            Canvas.SetLeft(Ball, GameCanvas.Width / 2 - 10);
            Canvas.SetTop(Ball, GameCanvas.Height / 2 - 10);

            
            ballSpeedX = 5 * (ballSpeedX > 0 ? 1 : -1);
            ballSpeedY = (new Random()).Next(-3, 4);
        }

        private void UpdateScore()
        {
            ScoreText.Text = $"{leftScore} : {rightScore}";
        }
    }
}
