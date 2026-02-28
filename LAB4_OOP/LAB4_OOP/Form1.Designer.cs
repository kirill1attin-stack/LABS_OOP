namespace LAB4_OOP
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
            pictureBoxBomber = new PictureBox();
            buttonCreate = new Button();
            buttonCheckBorders = new Button();
            buttonUp = new Button();
            buttonLeft = new Button();
            buttonDown = new Button();
            buttonRight = new Button();
            buttonCreateAdvanced = new Button();
            // Новые элементы для 2-й лабораторной работы
            comboBoxDestination = new ComboBox();
            buttonStep = new Button();

            ((System.ComponentModel.ISupportInitialize)pictureBoxBomber).BeginInit();
            SuspendLayout();

            // pictureBoxBomber
            pictureBoxBomber.Dock = DockStyle.Fill;
            pictureBoxBomber.Location = new Point(0, 0);
            pictureBoxBomber.Name = "pictureBoxBomber";
            pictureBoxBomber.Size = new Size(884, 461);
            pictureBoxBomber.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxBomber.TabIndex = 0;
            pictureBoxBomber.TabStop = false;

            // buttonCreate
            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(12, 426);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(75, 23);
            buttonCreate.TabIndex = 1;
            buttonCreate.Text = "Создать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += ButtonCreateSimple_Click; // Добавляем событие

            // buttonCheckBorders
            buttonCheckBorders.Location = new Point(13, 12);
            buttonCheckBorders.Name = "buttonCheckBorders";
            buttonCheckBorders.Size = new Size(122, 23);
            buttonCheckBorders.TabIndex = 2;
            buttonCheckBorders.Text = "Проверка границ";
            buttonCheckBorders.UseVisualStyleBackColor = true;
            buttonCheckBorders.Click += ButtonCheckBorders_Click;

            // buttonUp
            buttonUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUp.BackgroundImage = Properties.Resources.Black_Up_Arrow;
            buttonUp.BackgroundImageLayout = ImageLayout.Zoom;
            buttonUp.Location = new Point(792, 373);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new Size(30, 30);
            buttonUp.TabIndex = 3;
            buttonUp.UseVisualStyleBackColor = true;
            buttonUp.Click += ButtonMove_Click;

            // buttonLeft
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackgroundImage = Properties.Resources.Black_Left_Arrow;
            buttonLeft.BackgroundImageLayout = ImageLayout.Zoom;
            buttonLeft.Location = new Point(756, 409);
            buttonLeft.Name = "buttonLeft";
            buttonLeft.Size = new Size(30, 30);
            buttonLeft.TabIndex = 4;
            buttonLeft.UseVisualStyleBackColor = true;
            buttonLeft.Click += ButtonMove_Click;

            // buttonDown
            buttonDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDown.BackgroundImage = Properties.Resources.Black_Down_Arrow;
            buttonDown.BackgroundImageLayout = ImageLayout.Zoom;
            buttonDown.Location = new Point(792, 409);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new Size(30, 30);
            buttonDown.TabIndex = 5;
            buttonDown.UseVisualStyleBackColor = true;
            buttonDown.Click += ButtonMove_Click;

            // buttonRight
            buttonRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRight.BackgroundImage = Properties.Resources.Black_Right_Arrow;
            buttonRight.BackgroundImageLayout = ImageLayout.Zoom;
            buttonRight.Location = new Point(828, 409);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(30, 30);
            buttonRight.TabIndex = 6;
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += ButtonMove_Click;

            // buttonCreateAdvanced
            buttonCreateAdvanced.Location = new Point(93, 426);
            buttonCreateAdvanced.Name = "buttonCreateAdvanced";
            buttonCreateAdvanced.Size = new Size(166, 23);
            buttonCreateAdvanced.TabIndex = 7;
            buttonCreateAdvanced.Text = "Создать продвинутый";
            buttonCreateAdvanced.UseVisualStyleBackColor = true;
            buttonCreateAdvanced.Click += ButtonCreateAdvanced_Click; // Добавляем событие

            // comboBoxDestination - новый элемент для выбора цели
            comboBoxDestination.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxDestination.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDestination.FormattingEnabled = true;
            comboBoxDestination.Location = new Point(680, 12);
            comboBoxDestination.Name = "comboBoxDestination";
            comboBoxDestination.Size = new Size(150, 23);
            comboBoxDestination.TabIndex = 8;
            comboBoxDestination.SelectedIndexChanged += ComboBoxDestination_SelectedIndexChanged;

            // buttonStep - новая кнопка для шага перемещения
            buttonStep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonStep.Location = new Point(680, 41);
            buttonStep.Name = "buttonStep";
            buttonStep.Size = new Size(150, 23);
            buttonStep.TabIndex = 9;
            buttonStep.Text = "Шаг перемещения";
            buttonStep.UseVisualStyleBackColor = true;
            buttonStep.Click += ButtonStep_Click;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(buttonStep);
            Controls.Add(comboBoxDestination);
            Controls.Add(buttonCreateAdvanced);
            Controls.Add(buttonRight);
            Controls.Add(buttonDown);
            Controls.Add(buttonLeft);
            Controls.Add(buttonUp);
            Controls.Add(buttonCheckBorders);
            Controls.Add(buttonCreate);
            Controls.Add(pictureBoxBomber);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Бомбардировщик";

            ((System.ComponentModel.ISupportInitialize)pictureBoxBomber).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxBomber;
        private Button buttonCreate;
        private Button buttonCheckBorders;
        private Button buttonUp;
        private Button buttonLeft;
        private Button buttonDown;
        private Button buttonRight;
        private Button buttonCreateAdvanced;
        // Добавляем новые элементы
        private ComboBox comboBoxDestination;
        private Button buttonStep;
    }
}