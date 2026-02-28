using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB4_OOP
{
    public partial class Form1 : Form
    {
        private readonly CanvasForBomber _canvas;
        private BaseTemplateMovement? _templateMovement;
        private DirectionType _checkBordersState = DirectionType.None;

        public Form1()
        {
            InitializeComponent();
            _canvas = new CanvasForBomber();
            _canvas.SetPictureSize(pictureBoxBomber.Width, pictureBoxBomber.Height);

            // Заполняем ComboBox вариантами перемещения (если он есть на форме)
            if (comboBoxDestination != null)
            {
                comboBoxDestination.Items.Add("В центр");
                comboBoxDestination.Items.Add("В правый нижний угол");
                comboBoxDestination.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBoxDestination.Enabled = false;
            }
        }

        private void Draw() => pictureBoxBomber.Image = _canvas.DrawCanvas();

        // Кнопка создания простого бомбардировщика
        private void ButtonCreateSimple_Click(object sender, EventArgs e)
        {
            CreateObject(false);
        }

        // Кнопка создания продвинутого бомбардировщика
        private void ButtonCreateAdvanced_Click(object sender, EventArgs e)
        {
            CreateObject(true);
        }

        // Общий метод создания объекта
        private void CreateObject(bool isAdvanced)
        {
            Random rnd = new();
            DrawingBomber? bomber = null;

            if (!isAdvanced)
            {
                // Простой бомбардировщик - используем конструктор, а не Init!
                bomber = new DrawingBomber(
                    speed: rnd.Next(100, 300),
                    weight: rnd.Next(1000, 3000),
                    bodyColor: Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256))
                );
            }
            else
            {
                // Продвинутый бомбардировщик - используем конструктор!
                bomber = new DrawingAdvancedBomber(
                    speed: rnd.Next(100, 300),
                    weight: rnd.Next(1000, 3000),
                    bodyColor: Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256)),
                    additionalColor: Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256)),
                    hasBombs: rnd.Next(2) == 1,        // случайно true/false
                    hasAdditionalFuelTanks: rnd.Next(2) == 1
                );
            }

            if (bomber != null && _canvas.InsertBomber(bomber))
            {
                _canvas.SetBomberPosition(rnd.Next(10, 100), rnd.Next(10, 100));

                // Активируем ComboBox для выбора цели
                if (comboBoxDestination != null)
                {
                    comboBoxDestination.Enabled = true;
                    comboBoxDestination.SelectedIndex = -1;
                }

                _templateMovement = null;
                Draw();
            }
        }

        // Обработка кнопок перемещения (вверх, вниз, влево, вправо)
        private void ButtonMove_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            // Важно: преобразуем DirectionType в MovementDirection
            MovementDirection direction = btn.Name switch
            {
                "buttonUp" => MovementDirection.Up,
                "buttonDown" => MovementDirection.Down,
                "buttonLeft" => MovementDirection.Left,
                "buttonRight" => MovementDirection.Right,
                _ => MovementDirection.Up
            };

            // Используем MoveBomber с MovementDirection
            if (_canvas.MoveBomber(direction))
            {
                Draw();
            }
        }

        // Кнопка проверки границ
        private void ButtonCheckBorders_Click(object sender, EventArgs e)
        {
            Random rnd = new();

            switch (_checkBordersState)
            {
                case DirectionType.None:
                case DirectionType.Down:
                    _canvas.SetBomberPosition(-100, rnd.Next(10, 100));
                    _checkBordersState = DirectionType.Left;
                    break;
                case DirectionType.Left:
                    _canvas.SetBomberPosition(rnd.Next(10, 100), -100);
                    _checkBordersState = DirectionType.Up;
                    break;
                case DirectionType.Up:
                    _canvas.SetBomberPosition(pictureBoxBomber.Width + 100, rnd.Next(10, 100));
                    _checkBordersState = DirectionType.Right;
                    break;
                case DirectionType.Right:
                    _canvas.SetBomberPosition(rnd.Next(10, 100), pictureBoxBomber.Height + 100);
                    _checkBordersState = DirectionType.Down;
                    break;
            }

            Draw();
        }

        // Обработка выбора цели из выпадающего списка
        private void ComboBoxDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_canvas is null || _canvas.DrawingBomber is null || comboBoxDestination == null)
                return;

            _templateMovement = comboBoxDestination.SelectedIndex switch
            {
                0 => new MoveToCenter(),
                1 => new MoveToRightBottom(),
                _ => null
            };

            if (_templateMovement is null)
                return;

            // Важно: используем адаптер для связи с DrawingBomber
            _templateMovement.SetData(
                new MoveableAdapterBomber(_canvas.DrawingBomber),
                pictureBoxBomber.Width,
                pictureBoxBomber.Height
            );

            comboBoxDestination.Enabled = false;
        }

        // Кнопка выполнения шага перемещения к цели
        private void ButtonStep_Click(object sender, EventArgs e)
        {
            if (_templateMovement is null)
                return;

            _templateMovement.MakeStep();

            if (_templateMovement.IsFinishReached)
            {
                if (comboBoxDestination != null)
                {
                    comboBoxDestination.Enabled = true;
                    comboBoxDestination.SelectedIndex = -1;
                }
                _templateMovement = null;
            }

            Draw();
        }
    }

}
