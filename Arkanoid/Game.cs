using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Arkanoid;

public partial class Game : Form
{
    /// <summary>
    /// Основные переменные игры
    /// </summary>
    private int paddleX = 350; // Позиция платформы по горизонтали (Х)
    private int ballX = 400; // Позиция мяча по горизонтали (Х)
    private int ballY = 500; // Позиция мяча по вертикали (Y)
    private int ballSpeedX = 3; // Скорость мяча по X (положительно = вправо)
    private int ballSpeedY = -3; // Скорость мяча по Y (отрицательно = вверх)
    private int score = 0; // Счетчик очков
    private int lives = 3; // Жизни
    private int ballDamage = 1; // Урон получаемый от мяча
    
    /// <summary>
    /// Константы размеров плиточек
    /// </summary>
    
    private const int PADDLE_WIDTH = 100;    // Ширина платформы
    private const int PADDLE_HEIGHT = 15;    // Высота платформы
    private const int BALL_SIZE = 10;        // Размер стороны мяча (квадрат)
    private const int BRICK_WIDTH = 60;      // Ширина кирпича
    private const int BRICK_HEIGHT = 20;     // Высота кирпича

    /// <summary>
    /// Списки кирпичей
    /// </summary>

    private List<Rectangle> bricks = new List<Rectangle>(); // Список кирпичей
    private List<bool> brickAlive = new List<bool>(); // Список сломан или не сломан
    
    /// <summary>
    /// Таймер
    /// </summary>
    
    private Timer gameTimer;
    
    /// <summary>
    /// Константы для рисования
    /// </summary>
    
    private Graphics graphics;
    private BufferedGraphicsContext context;
    private BufferedGraphics bufferedGraphics;
    
    public Game()
    {
        InitializeComponent();
    }
}