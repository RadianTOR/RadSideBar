// Created by Visual Studio 2022
// User: Amirzyanov M. H.( RadianTOR )
// Date: 2026
//
// Copyright (c) Amirzyanov M.H. ( amagsum@gmail.com ) All rights reserved.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace panel
{
    /// <summary>
    /// Description of MainForm.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly MainForm mainForm;
        Form triggerForm = null; //ссылка на текущее окно триггера
        int currentPanelWidth = 0;
        int panelMinWidth = 35;
        int panelWidth = 100; //absolute form width
        int panelTop = 0;
        int formHeight = 100;//absolute form height
        int panelLeft = 0;//absolute form X pos
        int buttonMarginLeft = 5;
        int buttonMarginRight = 15;
        int buttonMarginTop = 1;
        int hideStep = 2;
        int hoverJumpOffset = 5;
        int buttonBorderSize = 3;
        int buttonHeight = 22;
        int panelOpacity = 75;
        Rectangle triggerRect;
        Color triggerColor = Color.FromArgb(255, 255, 255, 255);
        int triggerOpacity = 50;

        Rectangle screen;
        Font font;
        public SettingsClass settings;
        string configFile;// = "config.cfg";
        Color waitColor = Color.FromArgb(255, 255, 255, 255);
        Color buttonOverColor = Color.Empty;

        [DllImport("user32.dll", SetLastError = true)]
        static extern UInt32 GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        public MainForm()
        {
            //
            // The InitializeComponent() call is required for Windows Forms designer support.
            //
            InitializeComponent();
            //
            // TODO: Add constructor code after the InitializeComponent() call.
            //
        }

        void MainFormLoad(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(2000); //задержка
            // Получаем путь к папке C:\Users\Имя_Пользователя\AppData\Roaming
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            // Создаем путь к нашей персональной папке: AppData\Roaming\RadSideBar
            string companyFolder = Path.Combine(appDataPath, "RadSideBar");
            // Если папки еще нет (первый запуск), создаем её автоматически
            if (!Directory.Exists(companyFolder))
            {
                Directory.CreateDirectory(companyFolder);
            }
            // Полный путь к файлу настроек
            configFile = Path.Combine(companyFolder, "config.cfg");
            // Если файла настроек в папке пользователя еще нет, но он есть рядом с .exe, 
            // можем скопировать его как шаблон по умолчанию
            if (!File.Exists(configFile) && File.Exists("config.cfg"))
            {
                File.Copy("config.cfg", configFile);
            }
            screen = Screen.PrimaryScreen.Bounds;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            settings = new SettingsClass();

            LoadSettings();         // Загружаем настройки из XML
            ApplyUpdatedSettings(); // Передаем управление единому методу отрисовки панели и триггера
                                    // ПОДПИСКА НА СОБЫТИЕ: Пересчитывать координаты при изменении разрешения экрана
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
        }

        private void SystemEvents_DisplaySettingsChanged(object sender, EventArgs e)
        {
            // Обновляем переменную экрана актуальными данными
            screen = Screen.PrimaryScreen.Bounds;

            // Вызываем ваш единый метод для пересчета координат панели и триггера
            ApplyUpdatedSettings();
        }
        public void ApplyUpdatedSettings()
        {
            // 1. Применяем шрифты, прозрачность и базовые переменные
            this.Font = settings.PanelFont;
            buttonMarginLeft = settings.ButtonMarginLeft;
            buttonMarginRight = settings.ButtonMarginRight;
            buttonMarginTop = settings.ButtonMarginTop;
            buttonHeight = settings.ButtonHeight;
            buttonOverColor = settings.ButtonOverColor;
            hideStep = settings.HideStep;
            currentPanelWidth = settings.FormWidth;
            panelTop = settings.PanelTop;
            panelWidth = settings.FormWidth;
            panelMinWidth = settings.PanelMinWidth;
            formHeight = settings.FormHeight;
            waitColor = settings.WaitColor;
            hoverJumpOffset = settings.HoverJumpOffset;
            buttonBorderSize = settings.ButtonBorderSize;
            panelOpacity = settings.PanelOpacity;
            triggerRect = settings.TriggerRect;
            triggerColor = settings.TriggerColor;
            triggerOpacity = settings.TriggerOpacity;

            // 2. Позиционируем саму панель
            screen = Screen.PrimaryScreen.Bounds;
            this.Opacity = panelOpacity / 100.0f;
            this.Left = screen.Width - panelWidth - settings.FormLeft;
            this.Top = 0;
            this.Height = screen.Height;
            panelLeft = this.Left;

            // 3. Удаляем старые кнопки (если они были)
            List<Control> toRemove = new List<Control>();
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is RoudedButton) toRemove.Add(ctrl);
            }
            foreach (Control ctrl in toRemove)
            {
                this.Controls.Remove(ctrl);
                ctrl.Dispose();
            }

            // 4. Отрисовываем новые кнопки
            CreateButtons(settings.Folders);

            // 5. Пересчитываем и пересоздаем иконку-триггер
            if (triggerRect.X < 0) triggerRect.X = screen.Width + triggerRect.X - triggerRect.Width;
            if (triggerRect.Y < 0) triggerRect.Y = screen.Height + triggerRect.Y - triggerRect.Height;

            // Если триггер уже существует (например, вызван повторно после настроек) — закрываем старый
            if (triggerForm != null && !triggerForm.IsDisposed)
            {
                triggerForm.Close();
            }

            // Создаем триггер заново с актуальными параметрами
            CreateTrigger(triggerRect.X, triggerRect.Y, triggerRect.Width, triggerRect.Height, triggerColor, triggerOpacity);
        }

        void Button1Click(object sender, EventArgs e)
        {
            if (sender is Button)
            {
                Button btn = sender as Button;
                if (btn.Tag != null)
                {
                    Color oldColor = btn.BackColor;
                    //btnPressInfoStruct btnInfo = (btnPressInfoStruct)btn.Tag;
                    BackgroundWorker bgw = new BackgroundWorker();
                    //System.ComponentModel.DoWorkEventArgs e = new System.ComponentModel.DoWorkEventArgs(path);
                    bgw.DoWork += new DoWorkEventHandler(BackgroundWorker1DoWork);
                    bgw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(BackgroundWorker1RunWorkerCompleted);
                    bgw.RunWorkerAsync(btn);
                    Application.DoEvents();
                    //backgroundWorker1.RunWorkerAsync(path);
                }
            }
        }

        void CreateTrigger(int X, int Y, int W, int H, Color C, int O)
        {
            Form frm = new Form();
            triggerForm = frm; // ВАЖНО: сохраняем ссылку на форму в переменную класса

            frm.FormBorderStyle = FormBorderStyle.None;
            frm.BackColor = C;
            frm.Opacity = O / 100.0f;
            frm.ShowInTaskbar = false;
            frm.TopMost = true;

            // Проверяем наличие иконки перед загрузкой, чтобы программа не вылетала
            if (System.IO.File.Exists("icon.png"))
            {
                frm.BackgroundImage = Image.FromFile("icon.png");
                frm.BackgroundImageLayout = ImageLayout.Stretch;
            }

            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(1, 1, W - 3, H - 3);
            frm.Region = new Region(gp);

            frm.Show();
            frm.Left = X;
            frm.Top = Y;
            frm.Width = W;
            frm.Height = H;

            uint initialStyle = GetWindowLong(frm.Handle, -20);
            SetWindowLong(frm.Handle, -20, (IntPtr)(initialStyle | 0x80000 | 0x20));
        }

        void CreateButtons(List<SettingsClass.folderInfo> folders)
        {
            int i = 0;
            Rectangle pos = new Rectangle();
            foreach (SettingsClass.folderInfo fi in folders)
            {
                if (fi.path == "") { continue; }
                pos.Width = panelWidth - buttonMarginRight;// - buttonMarginLeft*2 - buttonMarginRight;
                pos.Height = buttonHeight;
                pos.X = buttonMarginLeft;
                pos.Y = (buttonMarginTop + pos.Height) * i + panelTop;
                CreateButton(pos, fi.color, fi.text, fi.tittle, fi.path);
                i++;
            }
        }

        void CreateButton(Rectangle pos, Color color, string text, string hint, string path)
        {
            RoudedButton btn = new RoudedButton();
            btn.Parent = this;
            btn.Left = pos.X;
            btn.Top = pos.Y;
            btn.Width = pos.Width;
            btn.Height = pos.Height;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = buttonBorderSize;
            btn.BackColor = color;
            if (buttonOverColor != Color.Empty)
            {
                btn.FlatAppearance.MouseOverBackColor = buttonOverColor;
            }
            //btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml(color);
            /*btn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
									| System.Windows.Forms.AnchorStyles.Right)));*/

            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Tag = path;
            toolTip1.InitialDelay = 2000;
            toolTip1.SetToolTip(btn, hint + Environment.NewLine + path);
            btn.ContextMenuStrip = contextMenu;
            btn.MouseEnter += MainFormMouseHover;
            btn.MouseHover += MainFormMouseHover;
            btn.MouseMove += MainFormMouseHover;
            btn.MouseLeave += MainFormMouseLeave;
            btn.MouseClick += Button1Click;
            btn.hrgn = RoudedButton.CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 4, 4);
            btn.Region = System.Drawing.Region.FromHrgn(btn.hrgn);
        }

        void StepHidingPanel()
        {
            if (currentPanelWidth > panelMinWidth)
            {
                currentPanelWidth -= hideStep;
                if (currentPanelWidth < panelMinWidth)
                {
                    currentPanelWidth = panelMinWidth;
                    timer1.Interval = 300;
                }
                this.Left = panelLeft - currentPanelWidth + panelWidth;
                this.Width = currentPanelWidth;
                timer1.Interval = 15;
            }
        }

        void ShowPanel()
        {
            currentPanelWidth = panelWidth;
            this.Left = panelLeft;
            this.Width = currentPanelWidth;
            timer1.Stop();
            timer1.Interval = settings.Pause;
            timer1.Start();
        }

        void HidePanel()
        {
            timer1.Stop();
            timer1.Interval = settings.Pause;
            timer1.Start();
        }

        bool intersectRect(Point a, Rectangle b)
        {
            if ((a.X >= b.X) && (a.X <= (b.X + b.Width)))
            {
                if ((a.Y >= b.Y) && (a.Y <= (b.Y + b.Height)))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        void Timer1Tick(object sender, EventArgs e)
        {
            StepHidingPanel();
            Point mousePos = Cursor.Position;
            if (intersectRect(mousePos, triggerRect))
            {
                ShowPanel();
            }
        }

        public void LoadSettings()
        {
            try
            {
                // Проверяем существование файла в AppData по нашей переменной configFile
                if (File.Exists(configFile))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(SettingsClass));
                    using (StreamReader reader = new StreamReader(configFile))
                    {
                        settings = (SettingsClass)serializer.Deserialize(reader);
                    }
                }
                else
                {
                    // Если файла нет, инициализируем настройки по умолчанию
                    settings = new SettingsClass();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки настроек: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                settings = new SettingsClass();
            }
        }

        public void SaveSettings(SettingsClass s)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(SettingsClass));
                using (StreamWriter writer = new StreamWriter(configFile))
                {
                    serializer.Serialize(writer, s);
                }
                // Обновляем локальную ссылку в MainForm
                settings = s;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения настроек: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void MainFormMouseHover(object sender, EventArgs e)
        {
            if (sender is Button)
            {
                ((Button)sender).Left = buttonMarginLeft - hoverJumpOffset;
            }
            ShowPanel();
        }

        void Button1MouseMove(object sender, MouseEventArgs e)
        {
            ShowPanel();
        }

        void MainFormMouseLeave(object sender, EventArgs e)
        {
            if (sender is Button)
            {
                ((Button)sender).Left = buttonMarginLeft;
            }
            HidePanel();
        }

        void BackgroundWorker1DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            if (e.Argument is Button)
            {
                Button btn = e.Argument as Button;
                string path = (string)btn.Tag;
                Color oldColor = btn.BackColor;
                btn.BackColor = waitColor;
                btn.FlatAppearance.BorderColor = waitColor;
                try
                {
                    System.Diagnostics.Process.Start(path);
                }
                //System.Diagnostics.Process.Start(@path);
                finally
                {
                    btn.BackColor = oldColor;
                    btn.FlatAppearance.BorderColor = oldColor;
                }
            }
        }

        void BackgroundWorker1RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
        }

        void MenuItemCloseClick(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItemSettings_Click(object sender, EventArgs e)
        {
            properties_form PropForm = new properties_form();
            PropForm.props = this.settings;
            PropForm.mainForm = this;
            PropForm.ShowDialog();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;
        }
    }
}
