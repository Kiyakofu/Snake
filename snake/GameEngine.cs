using System;
using System.Collections.Generic;
using System.Text;

namespace snake
{
    public class GameEngine
    {
        private readonly Board _board;
        private readonly ISnake _snake;
        private readonly IFood _food;
        private readonly IScoreSaver _scoreSaver;
        private int _score;
        private bool _isGameOver;

        public GameEngine(Board board, ISnake snake, IFood food, IScoreSaver scoreSaver)
        {
            _board = board;
            _snake = snake;
            _food = food;
            _scoreSaver = scoreSaver;
            _score = 0;
            _isGameOver = false;
        }
        public void Run()
        {
            Console.CursorVisible = false;
            _board.Draw();
            _food.Respawn(_board.Width, _board.Height, _snake.Body);

            while (!_isGameOver)
            {
                HandleInput();
                Update();
                Render();
                Thread.Sleep(150);
            }

            _scoreSaver.SaveScore(_score);

            ShowGameOverScreen();
        }

        private void HandleInput()
        {
            if (!Console.KeyAvailable) return;

            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _snake.ChangeDirection(Direction.Up);
                    break;
                case ConsoleKey.DownArrow:
                    _snake.ChangeDirection(Direction.Down);
                    break;
                case ConsoleKey.LeftArrow:
                    _snake.ChangeDirection(Direction.Left);
                    break;
                case ConsoleKey.RightArrow:
                    _snake.ChangeDirection(Direction.Right);
                    break;
            }
        }

        private void Update()
        {
            _snake.Move();

            if (_board.IsWallCollision(_snake.Head) || _snake.CheckSelfCollision())
            {
                _isGameOver = true;
                return;
            }

            if (_snake.Head == _food.Position)
            {
                _score += 10;
                _snake.Grow();
                _food.Respawn(_board.Width, _board.Height, _snake.Body);
            }
        }

        private void Render()
        {
            _food.Draw();
            _snake.Draw();

            Console.SetCursorPosition(0, _board.Height);
            Console.Write($"Счет: {_score}   ");
        }

        private void ShowGameOverScreen()
        {
            int highScore = _scoreSaver.GetHighScore();

            Console.Clear();
            Console.SetCursorPosition(_board.Width / 2 - 7, _board.Height / 2 - 1);
            Console.WriteLine("Конец игры");
            Console.SetCursorPosition(_board.Width / 2 - 7, _board.Height / 2);
            Console.WriteLine($"Ваш счет: {_score}");
            Console.SetCursorPosition(_board.Width / 2 - 7, _board.Height / 2 + 1);
            Console.WriteLine($"Лучший рекорд: {highScore}");
        }
    }

}
