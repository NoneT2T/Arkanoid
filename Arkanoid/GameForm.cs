using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace ArkanoidGame
{
    public class GameForm : Form
    {
        /// <summary>
        /// ПЕРЕМЕННЫЕ ИГРЫ
        /// </summary>
        private int paddleX = 350;// Позиция платформы по горизонтали (X)
        private int ballX = 400;// Позиция мяча по горизонтали (X)
        private int ballY = 500;// Позиция мяча по вертикали (Y)
        private int ballSpeedX = 3;// Скорость мяча по X
        private int ballSpeedY = -3;// Скорость мяча по Y
        private int score = 0;// Счет игрока
        private int lives = 3;// Количество жизней
        
        /// <summary>
        /// КОНСТАНТЫ РАЗМЕРОВ
        /// </summary>
        private const int PADDLE_WIDTH = 100;// Ширина платформы
        private const int PADDLE_HEIGHT = 15;// Высота платформы
        private const int BALL_SIZE = 10;// Размер стороны мяча
        private const int BRICK_WIDTH = 60;// Ширина кирпича
        private const int BRICK_HEIGHT = 20;// Высота кирпича
        
        /// <summary>
        ///СПИСКИ ДЛЯ КИРПИЧЕЙ
        /// </summary>
        private List<Rectangle> bricks = new List<Rectangle>();// Список кирпичей
        private List<bool> brickAlive = new List<bool>();// Список состояний (жив/умер)
        
        /// <summary>
        /// ТАЙМЕР
        /// </summary>
        private Timer gameTimer;
        
        /// <summary>
        /// ДЛЯ РИСОВАНИЯ
        /// </summary>
        private Graphics graphics;
        private BufferedGraphicsContext context;
        private BufferedGraphics bufferedGraphics;
        
        /// <summary>
        /// СОЗДЕМ ФОРМУ
        /// </summary>
        public GameForm()
        {
            // Настройка окна
            this.Text = "Арканоид";
            this.Size = new Size(800, 600);   
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = false;
            this.BackColor = Color.Black;
            
            // Создаем кирпичи
            CreateBricks();
            
            // НАСТРОЙКА БУФЕРИЗАЦИИ
            context = BufferedGraphicsManager.Current;
            context.MaximumBuffer = new Size(this.Width + 1, this.Height + 1);
            bufferedGraphics = context.Allocate(this.CreateGraphics(), new Rectangle(0, 0, this.Width, this.Height));
            graphics = bufferedGraphics.Graphics;
            
            // НАСТРОЙКА ТАЙМЕРА
            gameTimer = new Timer();     
            gameTimer.Interval = 16;   
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
            
            // СОБЫТИЯ
            this.MouseMove += MovePaddle;// Движение мыши -> двигаем платформу
            this.KeyDown += RestartGame;// Нажатие клавиши -> перезапуск игры
            
            // ОТКЛЮЧАЕМ СТАНДАРТНУЮ ОТРИСОВКУ
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
                              ControlStyles.UserPaint |             
                              ControlStyles.OptimizedDoubleBuffer, false); 
        }
        
        // ФУНКЦИЯ СОЗДАНИЯ КИРПИЧЕЙ
        private void CreateBricks()
        {
            bricks.Clear();      
            brickAlive.Clear();  
            
            var startX = 100;// Начальная позиция по X
            var startY = 50;// Начальная позиция по Y
            
            // Создаем 5 рядов кирпичей
            for (var row = 0; row < 5; row++)
            {
                for (var col = 0; col < 10; col++)
                {
                    // Вычисляем позицию кирпича
                    var x = startX + col * (BRICK_WIDTH + 5);// X = отступ + колонка * (ширина + промежуток 5)
                    var y = startY + row * (BRICK_HEIGHT + 5);// Y = отступ + ряд * (высота + промежуток 5)
                    
                    // Добавляем прямоугольник кирпича в список
                    bricks.Add(new Rectangle(x, y, BRICK_WIDTH, BRICK_HEIGHT));
                    brickAlive.Add(true);// Помечаем кирпич как живой
                }
            }
        }
        
        // ИГРОВОЙ ЦИКЛ
        private void GameLoop(object sender, EventArgs e)
        {
            if (lives <= 0) return;// Если жизни кончились, ничего не делаем
            
            // ДВИЖЕНИЕ МЯЧА
            ballX += ballSpeedX;// Изменяем позицию X
            ballY += ballSpeedY;// Изменяем позицию Y
            
            // ОТСКОК ОТ СТЕН
            // Проверка левой и правой границ
            if (ballX <= 0 || ballX >= this.ClientSize.Width - BALL_SIZE)
                ballSpeedX = -ballSpeedX; // Меняем направление по X на противоположное
            // Проверка верхней границы
            if (ballY <= 0)
                ballSpeedY = -ballSpeedY; // Меняем направление по Y на противоположное
            
            // ОТСКОК ОТ ПЛАТФОРМЫ
            // Создаем прямоугольник для мяча
            Rectangle ballRect = new Rectangle(ballX, ballY, BALL_SIZE, BALL_SIZE);
            // Создаем прямоугольник для платформы
            Rectangle paddleRect = new Rectangle(paddleX, this.ClientSize.Height - 50, PADDLE_WIDTH, PADDLE_HEIGHT);
            
            // Проверяем, пересекаются ли мяч и платформа
            if (ballRect.IntersectsWith(paddleRect))
            {
                ballSpeedY = -Math.Abs(ballSpeedY);
            }
            
            // ПРОВЕРКА СТОЛКНОВЕНИЯ С КИРПИЧАМИ
            for (var i = 0; i < bricks.Count; i++)// Проходим по всем кирпичам
            {
                // Если кирпич жив и мяч пересекается с ним
                if (brickAlive[i] && ballRect.IntersectsWith(bricks[i]))
                {
                    brickAlive[i] = false;
                    ballSpeedY = -ballSpeedY;
                    score += 10;
                    
                    // ПРОВЕРКА ПОБЕДЫ
                    bool allBricksDead = true;
                    foreach (bool alive in brickAlive)
                    {
                        if (alive)
                        {
                            allBricksDead = false;
                            break;
                        }
                    }
                    
                    // Если все кирпичи уничтожены
                    if (allBricksDead)
                    {
                        gameTimer.Stop();
                        MessageBox.Show("Ты выиграл! Счет: " + score);
                    }
                    
                    break;
                }
            }
            
            // ПРОВЕРКА ПАДЕНИЯ МЯЧА
            if (ballY > this.ClientSize.Height)// Если мяч упал ниже экрана
            {
                lives--;
                
                if (lives > 0)// Если жизни еще есть
                {
                    // Возвращаемяч на м платформу
                    ballX = paddleX + PADDLE_WIDTH / 2;
                    ballY = this.ClientSize.Height - 70;
                    ballSpeedX = 3;
                    ballSpeedY = -3;
                }
                else// Если жизни кончились
                {
                    gameTimer.Stop();
                    MessageBox.Show("Игра окончена! Счет: " + score);
                }
            }
            
            // ОТРИСОВКА
            DrawGame();
        }
        
        // ФУНКЦИЯ ОТРИСОВКИ
        private void DrawGame()
        {
            // Очищаем буфер черным цветом
            graphics.Clear(Color.Black);
            
            // РИСУЕМ ПЛАТФОРМУ
            graphics.FillRectangle(Brushes.White, paddleX, this.ClientSize.Height - 50, PADDLE_WIDTH, PADDLE_HEIGHT);
            
            // РИСУЕМ МЯЧ
            graphics.FillEllipse(Brushes.Red, ballX, ballY, BALL_SIZE, BALL_SIZE);
            
            // РИСУЕМ КИРПИЧИ
            for (var i = 0; i < bricks.Count; i++)
            {
                if (brickAlive[i])
                {
                    Color brickColor = GetBrickColor(i);
                    using (SolidBrush brush = new SolidBrush(brickColor))
                    {
                        graphics.FillRectangle(brush, bricks[i]);
                    }
                    graphics.DrawRectangle(Pens.White, bricks[i]);
                }
            }
            
            // РИСУЕМ СЧЕТ И ЖИЗНИ
            graphics.DrawString("Счет: " + score, SystemFonts.DefaultFont, Brushes.White, 10, 10);
            graphics.DrawString("Жизни: " + lives, SystemFonts.DefaultFont, Brushes.White, 10, 30);
            
            //РИСУЕМ СООБЩЕНИЕ ОБ ОКОНЧАНИИ ИГРЫ
            if (lives <= 0)
            {
                var text = "ИГРА ОКОНЧЕНА";
                SizeF textSize = graphics.MeasureString(text, SystemFonts.DefaultFont);
                graphics.DrawString(text, SystemFonts.DefaultFont, Brushes.Red, 
                    (this.ClientSize.Width - textSize.Width) / 2,
                    this.ClientSize.Height / 2);
            }
            
            // ВЫВОДИМ БУФЕР НА ЭКРАН
            bufferedGraphics.Render();
        }
        
        // ФУНКЦИЯ ПОЛУЧЕНИЯ ЦВЕТА КИРПИЧА ПО ИНДЕКСУ
        private Color GetBrickColor(int index)
        {
            var row = index / 10;
            switch (row)
            {
                case 0: return Color.Red;     // 1-й ряд
                case 1: return Color.Orange;  // 2-й ряд
                case 2: return Color.Yellow;  // 3-й ряд
                case 3: return Color.Green;   // 4-й ряд
                case 4: return Color.Blue;    // 5-й ряд
                default: return Color.Black;
            }
        }
        
        // ФУНКЦИЯ ДВИЖЕНИЯ ПЛАТФОРМЫ
        private void MovePaddle(object sender, MouseEventArgs e)
        {
            paddleX = e.X - PADDLE_WIDTH / 2;
            
            if (paddleX < 0) paddleX = 0;
            if (paddleX > this.ClientSize.Width - PADDLE_WIDTH)
                paddleX = this.ClientSize.Width - PADDLE_WIDTH;
        }
        
        // ФУНКЦИЯ ПЕРЕЗАПУСКА ИГРЫ
        private void RestartGame(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && (lives <= 0 || !gameTimer.Enabled))
            {
                // Сбрасываем все игровые переменные
                lives = 3;      // Восстанавливаем жизни
                score = 0;      // Обнуляем счет
                ballX = 400;    // Ставим мяч по центру
                ballY = 500;    // Ставим мяч над платформой
                ballSpeedX = 3;  // Сбрасываем скорость X
                ballSpeedY = -3; // Сбрасываем скорость Y
                
                CreateBricks(); // Заново создаем кирпичи
                
                if (!gameTimer.Enabled) // Если таймер остановлен
                    gameTimer.Start();  // Запускаем его
            }
        }
        
        // ОСВОБОЖДЕНИЕ РЕСУРСОВ
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                gameTimer?.Dispose();
                bufferedGraphics?.Dispose();
                context?.Dispose();
                graphics?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}