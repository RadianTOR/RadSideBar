// Created by Visual Studio 2022
// User: Amirzyanov M. H.( RadianTOR )
// Date: 2026
//
// Copyright (c) Amirzyanov M.H. ( amagsum@gmail.com ) All rights reserved.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace panel
{
    [Serializable]
    public class SettingsClass
    {
        private int pause = 2000;
        [Category("1. Panel Behavior")]
        [DisplayName("Hide Delay (ms)")]
        [Description("The delay time in milliseconds before the panel starts to slide away.")]
        public int Pause
        {
            get { return pause; }
            set { pause = value; }
        }

        private int hideStep = 2;
        [Category("1. Panel Behavior")]
        [DisplayName("Animation Speed")]
        [Description("The step size in pixels for panel movement per timer tick. Higher values mean faster animation.")]
        public int HideStep
        {
            get { return hideStep; }
            set { hideStep = value; }
        }

        private int panelMinWidth = 0;
        [Category("2. Panel Geometry")]
        [DisplayName("Minimum Width")]
        [Description("The width of the panel when it is completely collapsed/hidden.")]
        public int PanelMinWidth
        {
            get { return panelMinWidth; }
            set { panelMinWidth = value; }
        }

        private int panelTop = 65;
        [Category("2. Panel Geometry")]
        [DisplayName("Top Offset (Y)")]
        [Description("The vertical starting position of the buttons layout inside the panel.")]
        public int PanelTop
        {
            get { return panelTop; }
            set { panelTop = value; }
        }

        private int formWidth = 150;
        [Category("2. Panel Geometry")]
        [DisplayName("Maximum Width")]
        [Description("The width of the panel when it is fully expanded.")]
        public int FormWidth
        {
            get { return formWidth; }
            set { formWidth = value; }
        }

        private int formHeight = 100;
        [Category("2. Panel Geometry")]
        [DisplayName("Form Height")]
        [Description("The height of the form window.")]
        public int FormHeight
        {
            get { return formHeight; }
            set { formHeight = value; }
        }

        private int formLeft = 0;
        [Category("2. Panel Geometry")]
        [DisplayName("Form Left Offset (X)")]
        [Description("Horizontal offset distance from the right edge of the screen.")]
        public int FormLeft
        {
            get { return formLeft; }
            set { formLeft = value; }
        }

        private int panelOpacity = 75;
        [Category("3. Visual Style")]
        [DisplayName("Panel Opacity (%)")]
        [Description("The opacity of the main side panel form. Values from 10 to 100.")]
        public int PanelOpacity
        {
            get { return panelOpacity; }
            set { panelOpacity = value; }
        }
        private int buttonMarginLeft = 5;
        [Category("4. Button Layout")]
        [DisplayName("Left Margin")]
        [Description("Padding space on the left side of each button.")]
        public int ButtonMarginLeft
        {
            get { return buttonMarginLeft; }
            set { buttonMarginLeft = value; }
        }

        private int buttonMarginRight = 30;
        [Category("4. Button Layout")]
        [DisplayName("Right Margin")]
        [Description("Padding space on the right side of each button.")]
        public int ButtonMarginRight
        {
            get { return buttonMarginRight; }
            set { buttonMarginRight = value; }
        }

        private int buttonMarginTop = 1;
        [Category("4. Button Layout")]
        [DisplayName("Top Margin")]
        [Description("Vertical spacing gap between adjacent buttons.")]
        public int ButtonMarginTop
        {
            get { return buttonMarginTop; }
            set { buttonMarginTop = value; }
        }

        private int buttonHeight = 25;
        [Category("4. Button Layout")]
        [DisplayName("Button Height")]
        [Description("The height of each button on the panel.")]
        public int ButtonHeight
        {
            get { return buttonHeight; }
            set { buttonHeight = value; }
        }

        private int hoverJumpOffset = 0;
        [Category("4. Button Layout")]
        [DisplayName("Hover Slide Offset")]
        [Description("How many pixels the button shifts to the left when hovered by the mouse.")]
        public int HoverJumpOffset
        {
            get { return hoverJumpOffset; }
            set { hoverJumpOffset = value; }
        }

        private int buttonBorderSize = 0;
        [Category("4. Button Layout")]
        [DisplayName("Border Size")]
        [Description("Thickness of the flat button border.")]
        public int ButtonBorderSize
        {
            get { return buttonBorderSize; }
            set { buttonBorderSize = value; }
        }

        private Font panelFont = new Font("Arial", 8);

        [XmlIgnore] // PropertyGrid будет работать с этим свойством
        [Category("3. Visual Style")]
        [DisplayName("Panel Font")]
        [Description("The font family and size used for all button labels on the panel.")]
        public Font PanelFont
        {
            get { return panelFont; }
            set { panelFont = value; }
        }

        // ОДНА строка в XML, которая автоматически сохранит абсолютно всё (и имя, и размер, и стили!)
        [Browsable(false)] // Скрываем от глаз пользователя в PropertyGrid
        [XmlElement("PanelFontString")] // Так свойство будет называться в вашем config.cfg
        public string PanelFontString
        {
            get
            {
                if (panelFont == null) return null;
                // Превращаем шрифт в строку вида "Arial, 8.25pt, style=Bold"
                var converter = TypeDescriptor.GetConverter(typeof(Font));
                return converter.ConvertToString(panelFont);
            }
            set
            {
                if (string.IsNullOrEmpty(value)) return;
                // Восстанавливаем полноценный шрифт из строки при загрузке XML
                var converter = TypeDescriptor.GetConverter(typeof(Font));
                panelFont = (Font)converter.ConvertFromString(value);
            }
        }

        private Color waitColor = Color.White;
        [XmlIgnore]
        [Category("3. Visual Style")]
        [DisplayName("Active/Wait Color")]
        [Description("Color applied to a button when it is performing an operation.")]
        public Color WaitColor
        {
            get { return waitColor; }
            set { waitColor = value; }
        }

        [Browsable(false)]
        [XmlElement("WaitColor")]
        public string WaitColorHtml
        {
            get { return ColorTranslator.ToHtml(waitColor); }
            set { waitColor = ColorTranslator.FromHtml(value); }
        }

        private Color buttonOverColor = Color.Yellow;
        [XmlIgnore]
        [Category("3. Visual Style")]
        [DisplayName("Hover Background Color")]
        [Description("Background color of a button when the mouse cursor is directly over it.")]
        public Color ButtonOverColor
        {
            get { return buttonOverColor; }
            set { buttonOverColor = value; }
        }

        [Browsable(false)]
        [XmlElement("ButtonOverColor")]
        public string ButtonOverColorHtml
        {
            get { return ColorTranslator.ToHtml(buttonOverColor); }
            set { buttonOverColor = ColorTranslator.FromHtml(value); }
        }

        private Color triggerColor = Color.FromArgb(0, 153, 255);
        [XmlIgnore]
        [Category("5. Trigger Icon")]
        [DisplayName("Trigger Color")]
        [Description("The background tint color of the floating trigger icon form.")]
        public Color TriggerColor
        {
            get { return triggerColor; }
            set { triggerColor = value; }
        }

        [Browsable(false)]
        [XmlElement("TriggerColor")]
        public string TriggerColorHtml
        {
            get { return ColorTranslator.ToHtml(triggerColor); }
            set { triggerColor = ColorTranslator.FromHtml(value); }
        }

        private int triggerOpacity = 60;
        [Category("5. Trigger Icon")]
        [DisplayName("Trigger Opacity (%)")]
        [Description("Transparency level of the floating trigger icon form (0 to 100).")]
        public int TriggerOpacity
        {
            get { return triggerOpacity; }
            set { triggerOpacity = value; }
        }

        private Rectangle triggerRect = new Rectangle(0, 0, 50, 50);
        [Category("5. Trigger Icon")]
        [DisplayName("Trigger Geometry")]
        [Description("The position and bounding size coordinates of the trigger icon window.")]
        public Rectangle TriggerRect
        {
            get { return triggerRect; }
            set { triggerRect = value; }
        }

        private List<folderInfo> folders = new List<folderInfo>();
        [Category("6. Data")]
        [DisplayName("Launch Elements Collection")]
        [Description("Click the ellipsis (...) button to manage shortcuts, labels, and colors.")]
        public List<folderInfo> Folders
        {
            get { return folders; }
            set { folders = value; }
        }

        public class folderInfo
        {
            private Color itemColor = Color.DarkSeaGreen;

            [Category("Shortcut Properties")]
            [DisplayName("Target Path")]
            [Description("Absolute local filesystem path, UNC network share, or executable file location.")]
            [Editor(typeof(UniversalPathEditor), typeof(System.Drawing.Design.UITypeEditor))]
            public string path { get; set; }

            [Category("Shortcut Properties")]
            [DisplayName("Display Text")]
            [Description("The short caption label printed on the button UI surface.")]
            public string text { get; set; }

            [Category("Shortcut Properties")]
            [DisplayName("Tooltip Hint")]
            [Description("Informative descriptive text that appears when hovering the element.")]
            public string tittle { get; set; }

            [XmlIgnore]
            [Category("Shortcut Properties")]
            [DisplayName("Button Color")]
            [Description("Custom surface color assigned to this specific shortcut item button.")]
            public Color color
            {
                get { return itemColor; }
                set { itemColor = value; }
            }

            [Browsable(false)]
            [XmlElement("color")]
            public string ColorHtml
            {
                get { return ColorTranslator.ToHtml(itemColor); }
                set { itemColor = ColorTranslator.FromHtml(value); }
            }

            public override string ToString()
            {
                return string.IsNullOrEmpty(text) ? "New Button Item" : text;
            }
        }
    }
}
