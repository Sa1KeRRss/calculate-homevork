using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace AvaloniaApplication2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            BtnCircle.Click += BtnSquare_Click;
            BtnRectangle.Click += BtnRectangle_Click;
            BtnCircle.Click += BtnCircle_Click;
            BtnTriangle.Click += BtnTriangle_Click;
            BtnParallelogram.Click += BtnParallelogram_Click;
            BtnRhombus.Click += BtnRhombus_Click;
            BtnPerimeterSquare.Click += BtnPerimeterSquare_Click;
            BtnPerimeterRectangle.Click += BtnPerimeterRectangle_Click;
            BtnClear.Click += BtnClear_Click;

        }

        private double GetInputNumber()
        {
            if (double.TryParse(InputValue.Text, out double result)) ;
            {
                return result ;
                
            }
            throw new System.Exception("Введите число!");
        }
        private void BtnSquare_Click(Object? sender, RoutedEventArgs e)
        {
            try
            {
                double a = GetInputNumber();
                double area = a * a;
                ResultText.Text = $"Площадь квадарата: {area:F2}";
            }
            catch { ResultText.Text = "ошибка введите число!"; }
        }
        private void BtnRectangle_Click(Object? sender, RoutedEventArgs e)
        {

            try
            {
                double a = GetInputNumber();
                double b = a / 2;
                double area = a * 2;
               
                ResultText.Text = $"Площадь прямоугольника: (стороны {a} и {b:F2}):";
                ResultText.Text = $"площадь прямоугольника: {area:F2}):";
            }
            catch { ResultText.Text = "ошибка введите число!"; }

        }
        private void BtnCircle_Click(Object? sender, RoutedEventArgs e)
        {

            try
            {
                double r = GetInputNumber();
                double area = Math.PI * r * r;
                

                
                ResultText.Text = $"площадь круга: {area:F2}):";
            }
            catch { ResultText.Text = "ошибка введите число!"; }

        }
        private void BtnTriangle_Click(Object? sender, RoutedEventArgs e)
        {

            try
            {
                double baseLen = GetInputNumber();
                double height = baseLen / 2;
                double area = baseLen * height;
                ResultText.Text = $"Площадь паралелограмма: {area:F2}):";
            }
            catch { ResultText.Text = "ошибка введите число!"; }

        }
        private void BtnParallelogram_Click(Object? sender, RoutedEventArgs e)
        {

            try
            {
                double a = GetInputNumber();
                double height = a;
                double area = 0.5 * a * height;
                ResultText.Text = $"Площадь треугольника: {area:F2}):";
            }
            catch { ResultText.Text = "ошибка введите число!"; }

        }
        private void BtnTreangle_Click(Object? sender, RoutedEventArgs e)
        {

            try
            {
                double a = GetInputNumber();
                double height = a;
                double area = 0.5 * a * height;
                ResultText.Text = $"Площадь треугольника: {area:F2}):";
            }
            catch { ResultText.Text = "ошибка введите число!"; }

        }
    }