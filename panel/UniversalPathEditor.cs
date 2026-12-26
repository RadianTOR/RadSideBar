// Created by Visual Studio 2022
// User: Amirzyanov M. H.( RadianTOR )
// Date: 2026
//
// Copyright (c) Amirzyanov M.H. ( amagsum@gmail.com ) All rights reserved.

using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace panel
{
    public class UniversalPathEditor : UITypeEditor
    {
        // 1. Говорим PropertyGrid отображать это поле как Выпадающий Список (DropDown)
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown;
        }

        // 2. Логика наполнения и обработки выпадающего списка
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            IWindowsFormsEditorService edSvc = (IWindowsFormsEditorService)provider?.GetService(typeof(IWindowsFormsEditorService));
            if (edSvc == null) return value;

            // Создаем стандартный список элементов управления Windows Forms
            ListBox listBox = new ListBox();
            listBox.BorderStyle = BorderStyle.None;

            // Наполняем его: первый пункт — для открытия проводника, остальные — заготовки
            listBox.Items.Add("[ Browse File/Folder ... ]");
            listBox.Items.Add("shell:MyComputerFolder");
            listBox.Items.Add("shell:NetworkPlacesFolder");
            listBox.Items.Add("shell:ControlPanelFolder");
            listBox.Items.Add("shell:RecycleBinFolder");
            listBox.Items.Add("C:\\");
            listBox.Items.Add("D:\\");
            listBox.Items.Add("E:\\");

            // Переменная для хранения итогового выбранного пути
            object selectedValue = value;

            // Обработчик клика по элементу в выпадающем списке
            listBox.SelectedIndexChanged += (s, args) =>
            {
                if (listBox.SelectedItem == null) return;
                string chosen = listBox.SelectedItem.ToString();

                if (chosen == "[ Browse File/Folder ... ]")
                {
                    // Закрываем выпадающий список, чтобы открыть полноценный диалог Проводника
                    edSvc.CloseDropDown();

                    using (OpenFileDialog openFileDialog = new OpenFileDialog())
                    {
                        openFileDialog.Title = "Select File or Folder";
                        openFileDialog.CheckFileExists = false;
                        openFileDialog.FileName = "This Folder";
                        openFileDialog.Filter = "All Files (*.*)|*.*";

                        if (openFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            string finalPath = openFileDialog.FileName;
                            if (Path.GetFileName(finalPath) == "This Folder")
                            {
                                finalPath = Path.GetDirectoryName(finalPath);
                            }
                            selectedValue = finalPath;
                        }
                    }
                }
                else
                {
                    // Если выбрана обычная заготовка (например, shell-папка)
                    selectedValue = chosen;
                    edSvc.CloseDropDown();
                }
            };

            // Показываем наш кастомный список listBox внутри PropertyGrid
            edSvc.DropDownControl(listBox);

            // === БЛОК АВТОЗАПОЛНЕНИЯ (Срабатывает после того, как выбор сделан) ===
            string resultPath = selectedValue as string;
            if (!string.IsNullOrEmpty(resultPath) && context != null && context.Instance is SettingsClass.folderInfo)
            {
                SettingsClass.folderInfo currentItem = (SettingsClass.folderInfo)context.Instance;
                string cleanName = "";

                if (resultPath.StartsWith(@"\\"))
                {
                    string[] parts = resultPath.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 0) cleanName = parts[parts.Length - 1];
                }
                else if (resultPath.StartsWith("shell:", StringComparison.OrdinalIgnoreCase))
                {
                    if (resultPath.Equals("shell:MyComputerFolder", StringComparison.OrdinalIgnoreCase)) cleanName = "My Computer";
                    else if (resultPath.Equals("shell:NetworkPlacesFolder", StringComparison.OrdinalIgnoreCase)) cleanName = "Network";
                    else if (resultPath.Equals("shell:ControlPanelFolder", StringComparison.OrdinalIgnoreCase)) cleanName = "Control Panel";
                    else if (resultPath.Equals("shell:RecycleBinFolder", StringComparison.OrdinalIgnoreCase)) cleanName = "Recycle Bin";
                    else cleanName = resultPath.Substring(6);
                }
                else if (Directory.Exists(resultPath))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(resultPath);
                    cleanName = (dirInfo.Parent == null) ? "Drive " + dirInfo.Name.Replace("\\", "") : dirInfo.Name;
                }
                else if (File.Exists(resultPath))
                {
                    cleanName = Path.GetFileNameWithoutExtension(resultPath);
                }

                // Запись результатов в объект
                if (!string.IsNullOrEmpty(cleanName))
                {
                    cleanName = cleanName.Replace("_", " ");
                    cleanName = char.ToUpper(cleanName[0]) + cleanName.Substring(1);

                    if (string.IsNullOrEmpty(currentItem.text) || currentItem.text == "New Button Item")
                    {
                        currentItem.text = cleanName;
                    }
                }
                currentItem.tittle = resultPath; // Подсказка всегда содержит полный путь
            }

            return selectedValue;
        }
    }
}
