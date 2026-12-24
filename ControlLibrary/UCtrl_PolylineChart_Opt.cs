using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ControlLibrary
{
    /// <summary>Настройки графика полилинией (PolylineChartSettings)</summary>
    public partial class UCtrl_PolylineChart_Opt : UserControl
    {
        private bool setValue; // режим задания параметров
        private List<string> ListImagesFullName = new List<string>(); // перечень путей к файлам с картинками
        public Object _ChartSettings;
        private int[] CustomColors = { }; // пользовательские цвета

        // режимы отображения панели, с настройками графика (Extended_view, Curve_style) не связаны
        private bool ExtendedView_mode = true;
        private bool LineColor_mode = true;
        private bool LineWidth_mode = true;
        private bool ColorFrom_mode = true;
        private bool ColorFromAlpha_mode = true;
        private bool ColorTo_mode = true;
        private bool ColorToAlpha_mode = true;
        private bool CurveStyle_mode = true;
        private bool Smoothing_mode = true;

        public UCtrl_PolylineChart_Opt()
        {
            InitializeComponent();
            setValue = false;
            SetExtendedEnabled(checkBox_extended_view.Checked);
            SetSmoothingEnabled(checkBox_curve_style.Checked);
        }

        /// <summary>Отображение переключателя расширенных настроек и всех элементов под ним</summary>
        [Description("Отображение переключателя расширенных настроек и всех элементов под ним")]
        public virtual bool ExtendedView
        {
            get
            {
                return ExtendedView_mode;
            }
            set
            {
                ExtendedView_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение цвета линии</summary>
        [Description("Отображение цвета линии")]
        public virtual bool LineColor
        {
            get
            {
                return LineColor_mode;
            }
            set
            {
                LineColor_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение толщины линии</summary>
        [Description("Отображение толщины линии")]
        public virtual bool LineWidth
        {
            get
            {
                return LineWidth_mode;
            }
            set
            {
                LineWidth_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение начального цвета заливки</summary>
        [Description("Отображение начального цвета заливки")]
        public virtual bool ColorFrom
        {
            get
            {
                return ColorFrom_mode;
            }
            set
            {
                ColorFrom_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение прозрачности начального цвета заливки</summary>
        [Description("Отображение прозрачности начального цвета заливки")]
        public virtual bool ColorFromAlpha
        {
            get
            {
                return ColorFromAlpha_mode;
            }
            set
            {
                ColorFromAlpha_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение конечного цвета заливки</summary>
        [Description("Отображение конечного цвета заливки")]
        public virtual bool ColorTo
        {
            get
            {
                return ColorTo_mode;
            }
            set
            {
                ColorTo_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение прозрачности конечного цвета заливки</summary>
        [Description("Отображение прозрачности конечного цвета заливки")]
        public virtual bool ColorToAlpha
        {
            get
            {
                return ColorToAlpha_mode;
            }
            set
            {
                ColorToAlpha_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение сглаживания (переключатель и величина)</summary>
        [Description("Отображение сглаживания (переключатель и величина)")]
        public virtual bool CurveStyle
        {
            get
            {
                return CurveStyle_mode;
            }
            set
            {
                CurveStyle_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Отображение величины сглаживания. Видна только вместе с переключателем сглаживания</summary>
        [Description("Отображение величины сглаживания (только вместе с переключателем сглаживания)")]
        public virtual bool Smoothing
        {
            get
            {
                return Smoothing_mode;
            }
            set
            {
                Smoothing_mode = value;
                UpdateElementsVisible();
            }
        }

        /// <summary>Показывает элементы согласно режимам отображения. Все элементы под переключателем расширенных настроек
        /// видны только вместе с ним. Ряд без видимых элементов скрывается целиком, и ряды под ним поднимаются</summary>
        private void UpdateElementsVisible()
        {
            label_line_colour.Visible = LineColor_mode;
            comboBox_line_colour.Visible = LineColor_mode;
            label_lineWidth.Visible = LineWidth_mode;
            numericUpDown_lineWidth.Visible = LineWidth_mode;

            label_from_colour.Visible = ColorFrom_mode;
            comboBox_from_colour.Visible = ColorFrom_mode;
            label_from_alpha.Visible = ColorFromAlpha_mode;
            numericUpDown_from_alpha.Visible = ColorFromAlpha_mode;

            label_to_colour.Visible = ColorTo_mode;
            comboBox_to_colour.Visible = ColorTo_mode;
            label_to_alpha.Visible = ColorToAlpha_mode;
            numericUpDown_to_alpha.Visible = ColorToAlpha_mode;

            panel_extended_view.Visible = ExtendedView_mode;
            panel_line.Visible = ExtendedView_mode && (LineColor_mode || LineWidth_mode);
            panel_color_from.Visible = ExtendedView_mode && (ColorFrom_mode || ColorFromAlpha_mode);
            panel_color_to.Visible = ExtendedView_mode && (ColorTo_mode || ColorToAlpha_mode);
            panel_curve_style.Visible = ExtendedView_mode && CurveStyle_mode;
            panel_smoothing.Visible = ExtendedView_mode && CurveStyle_mode && Smoothing_mode;
        }

        private void checkBox_extended_view_CheckedChanged(object sender, EventArgs e)
        {
            SetExtendedEnabled(checkBox_extended_view.Checked);

            if (ValueChanged != null && !setValue)
            {
                EventArgs eventArgs = new EventArgs();
                ValueChanged(this, eventArgs);
            }
        }

        /// <summary>Элементы под переключателем активны только когда расширенные настройки включены</summary>
        private void SetExtendedEnabled(bool enabled)
        {
            panel_line.Enabled = enabled;
            panel_color_from.Enabled = enabled;
            panel_color_to.Enabled = enabled;
            panel_curve_style.Enabled = enabled;
            panel_smoothing.Enabled = enabled;
        }

        private void checkBox_curve_style_CheckedChanged(object sender, EventArgs e)
        {
            SetSmoothingEnabled(checkBox_curve_style.Checked);

            if (ValueChanged != null && !setValue)
            {
                EventArgs eventArgs = new EventArgs();
                ValueChanged(this, eventArgs);
            }
        }

        /// <summary>Величина сглаживания активна только когда сглаживание включено</summary>
        private void SetSmoothingEnabled(bool enabled)
        {
            numericUpDown_smoothing.Enabled = enabled;
            label_smoothing.Enabled = enabled;
            label_smoothing_hint.Enabled = enabled;
        }

        /// <summary>Задает цвет линии графика</summary>
        public void SetLineColour(Color color)
        {
            comboBox_line_colour.BackColor = color;
        }
        /// <summary>Возвращает цвет линии графика</summary>
        public Color GetLineColour()
        {
            return comboBox_line_colour.BackColor;
        }

        /// <summary>Задает начальный цвет заливки (Color_from)</summary>
        public void SetFillStartColour(Color color)
        {
            comboBox_from_colour.BackColor = color;
        }
        /// <summary>Возвращает начальный цвет заливки (Color_from)</summary>
        public Color GetFillStartColour()
        {
            return comboBox_from_colour.BackColor;
        }

        /// <summary>Задает конечный цвет заливки (Color_to)</summary>
        public void SetFillEndColour(Color color)
        {
            comboBox_to_colour.BackColor = color;
        }
        /// <summary>Возвращает конечный цвет заливки (Color_to)</summary>
        public Color GetFillEndColour()
        {
            return comboBox_to_colour.BackColor;
        }

        [Browsable(true)]
        [Description("Происходит при изменении выбора элемента")]
        public event ValueChangedHandler ValueChanged;
        public delegate void ValueChangedHandler(object sender, EventArgs eventArgs);

        [Browsable(true)]
        [Description("Происходит при изменении пользовательских цветов")]
        public event CustomColorsChangedHandler CustomColorsChanged;
        public delegate void CustomColorsChangedHandler(int[] customColors);

        public void SetBackground(string value)
        {
            comboBox_image.Text = value;
            if (comboBox_image.SelectedIndex < 0) comboBox_image.Text = "";
        }

        /// <summary>Возвращает название выбранной картинки</summary>
        public string GetBackground()
        {
            if (comboBox_image.SelectedIndex < 0) return "";
            return comboBox_image.Text;
        }

        /// <summary>Возвращает SelectedIndex выпадающего списка</summary>
        public int comboBoxGetSelectedIndexBackground()
        {
            return comboBox_image.SelectedIndex;
        }

        #region Standard events

        private void comboBox_color_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            ComboBox comboBox_color = sender as ComboBox;
            colorDialog.Color = comboBox_color.BackColor;
            colorDialog.FullOpen = true;

            colorDialog.CustomColors = CustomColors;


            if (colorDialog.ShowDialog() == DialogResult.Cancel) return;

            // установка цвета формы
            comboBox_color.BackColor = colorDialog.Color;
            if (CustomColors != colorDialog.CustomColors)
            {
                CustomColors = colorDialog.CustomColors;

                if (CustomColorsChanged != null && !setValue)
                {
                    CustomColorsChanged(CustomColors);
                }
            }

            if (ValueChanged != null)
            {
                EventArgs eventArgs = new EventArgs();
                ValueChanged(this, eventArgs);
            }
        }

        private void comboBox_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) || (e.KeyCode == Keys.Back))
            {
                ComboBox comboBox = sender as ComboBox;
                comboBox.Text = "";
                comboBox.SelectedIndex = -1;
                if (ValueChanged != null && !setValue)
                {
                    EventArgs eventArgs = new EventArgs();
                    ValueChanged(this, eventArgs);
                }
            }
        }

        private void comboBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void comboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            //if (comboBox.Items.Count < 5) comboBox.DropDownHeight = comboBox.Items.Count * 35;
            //else comboBox.DropDownHeight = 106;
            float size = comboBox.Font.Size;
            Font myFont;
            FontFamily family = comboBox.Font.FontFamily;
            e.DrawBackground();
            int itemWidth = e.Bounds.Height;
            int itemHeight = e.Bounds.Height - 4;

            if (e.Index >= 0)
            {
                try
                {
                    using (FileStream stream = new FileStream(ListImagesFullName[e.Index], FileMode.Open, FileAccess.Read))
                    {
                        Image image = Image.FromStream(stream);
                        float scale = (float)itemWidth / image.Width;
                        if ((float)itemHeight / image.Height < scale) scale = (float)itemHeight / image.Height;
                        float itemWidthRec = image.Width * scale;
                        float itemHeightRec = image.Height * scale;
                        Rectangle rectangle = new Rectangle((int)(itemWidth - itemWidthRec) / 2 + 2,
                            e.Bounds.Top + (int)(itemHeight - itemHeightRec) / 2 + 2, (int)itemWidthRec, (int)itemHeightRec);
                        e.Graphics.DrawImage(image, rectangle);
                    }
                }
                catch { }
            }
            myFont = new Font(family, size);
            StringFormat lineAlignment = new StringFormat(); ;
            lineAlignment.LineAlignment = StringAlignment.Center;
            if (e.Index >= 0)
                e.Graphics.DrawString(comboBox.Items[e.Index].ToString(), myFont, System.Drawing.Brushes.Black, new RectangleF(e.Bounds.X + itemWidth, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height), lineAlignment);
            e.DrawFocusRectangle();
        }

        private void comboBox_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = 35;
        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValueChanged != null && !setValue)
            {
                EventArgs eventArgs = new EventArgs();
                ValueChanged(this, eventArgs);
            }
        }

        #endregion

        #region Settings Set/Clear
        /// <summary>Добавляет ссылки на картинки в выпадающие списки</summary>
        public void ComboBoxAddItems(List<string> ListImages, List<string> _ListImagesFullName)
        {
            comboBox_image.Items.Clear();

            comboBox_image.Items.AddRange(ListImages.ToArray());
            ListImagesFullName = _ListImagesFullName;

            int count = ListImages.Count;
            if (count == 0)
            {
                comboBox_image.DropDownHeight = 1;
            }
            else if (count < 5)
            {
                comboBox_image.DropDownHeight = 35 * count + 1;
            }
            else
            {
                comboBox_image.DropDownHeight = 106;
            }
        }

        /// <summary>Очищает выпадающие списки с картинками, сбрасывает данные на значения по умолчанию</summary>
        public void SettingsClear(int[] customColors)
        {
            setValue = true;

            CustomColors = customColors;

            comboBox_image.Text = null;

            numericUpDown_posX.Value = 0;
            numericUpDown_posY.Value = 0;

            numericUpDown_width.Value = 300;
            numericUpDown_height.Value = 80;

            comboBox_line_colour.BackColor = Color.FromArgb(0xE6, 0x00, 0x39);
            numericUpDown_lineWidth.Value = 3;

            checkBox_extended_view.Checked = false;
            comboBox_from_colour.BackColor = Color.FromArgb(0xE6, 0x00, 0x39);
            numericUpDown_from_alpha.Value = 55;
            comboBox_to_colour.BackColor = Color.Black;
            numericUpDown_to_alpha.Value = 255;
            checkBox_curve_style.Checked = false;
            numericUpDown_smoothing.Value = 1;

            setValue = false;
        }

        #endregion

        #region contextMenu
        private void contextMenuStrip_X_Opening(object sender, CancelEventArgs e)
        {
            if ((MouseCoordinates.X < 0) || (MouseCoordinates.Y < 0))
            {
                contextMenuStrip_X.Items[0].Enabled = false;
            }
            else
            {
                contextMenuStrip_X.Items[0].Enabled = true;
            }
            decimal i = 0;
            if ((Clipboard.ContainsText() == true) && (decimal.TryParse(Clipboard.GetText(), out i)))
            {
                contextMenuStrip_X.Items[2].Enabled = true;
            }
            else
            {
                contextMenuStrip_X.Items[2].Enabled = false;
            }
        }

        private void contextMenuStrip_Y_Opening(object sender, CancelEventArgs e)
        {
            if ((MouseCoordinates.X < 0) || (MouseCoordinates.Y < 0))
            {
                contextMenuStrip_Y.Items[0].Enabled = false;
            }
            else
            {
                contextMenuStrip_Y.Items[0].Enabled = true;
            }
            decimal i = 0;
            if ((Clipboard.ContainsText() == true) && (decimal.TryParse(Clipboard.GetText(), out i)))
            {
                contextMenuStrip_Y.Items[2].Enabled = true;
            }
            else
            {
                contextMenuStrip_Y.Items[2].Enabled = false;
            }
        }

        private void вставитьКоординатуХToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Try to cast the sender to a ToolStripItem
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    NumericUpDown numericUpDown = sourceControl as NumericUpDown;
                    numericUpDown.Value = MouseCoordinates.X;
                }
            }
        }

        private void вставитьКоординатуYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Try to cast the sender to a ToolStripItem
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    NumericUpDown numericUpDown = sourceControl as NumericUpDown;
                    numericUpDown.Value = MouseCoordinates.Y;
                }
            }
        }

        private void копироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Try to cast the sender to a ToolStripItem
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    NumericUpDown numericUpDown = sourceControl as NumericUpDown;
                    Clipboard.SetText(numericUpDown.Value.ToString());
                }
            }
        }

        private void вставитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripItem menuItem = sender as ToolStripItem;
            if (menuItem != null)
            {
                // Retrieve the ContextMenuStrip that owns this ToolStripItem
                ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                if (owner != null)
                {
                    // Get the control that is displaying this context menu
                    Control sourceControl = owner.SourceControl;
                    NumericUpDown numericUpDown = sourceControl as NumericUpDown;
                    //Если в буфере обмен содержится текст
                    if (Clipboard.ContainsText() == true)
                    {
                        //Извлекаем (точнее копируем) его и сохраняем в переменную
                        decimal i = 0;
                        if (decimal.TryParse(Clipboard.GetText(), out i))
                        {
                            if (i > numericUpDown.Maximum) i = numericUpDown.Maximum;
                            if (i < numericUpDown.Minimum) i = numericUpDown.Minimum;
                            numericUpDown.Value = i;
                        }
                    }

                }
            }
        }
        #endregion

        #region numericUpDown
        private void numericUpDown_picturesX_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (MouseCoordinates.X < 0) return;
            NumericUpDown numericUpDown = sender as NumericUpDown;
            if (e.X <= numericUpDown.Controls[1].Width + 1)
            {
                // Click is in text area
                numericUpDown.Value = MouseCoordinates.X;
            }
        }

        private void numericUpDown_picturesY_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (MouseCoordinates.Y < 0) return;
            NumericUpDown numericUpDown = sender as NumericUpDown;
            if (e.X <= numericUpDown.Controls[1].Width + 1)
            {
                // Click is in text area
                numericUpDown.Value = MouseCoordinates.Y;
            }
        }

        private void numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (ValueChanged != null && !setValue)
            {
                EventArgs eventArgs = new EventArgs();
                ValueChanged(this, eventArgs);
            }
        }

        #endregion

        private void numericUpDown_pos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
            {
                NumericUpDown numericUpDown = sender as NumericUpDown;
                if (e.KeyCode == Keys.Up && numericUpDown.Name == "numericUpDown_posX")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_posY.DownButton();
                }
                if (e.KeyCode == Keys.Down && numericUpDown.Name == "numericUpDown_posX")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_posY.UpButton();
                }

                if (e.KeyCode == Keys.Up && numericUpDown.Name == "numericUpDown_posY")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_posY.DownButton();
                }
                if (e.KeyCode == Keys.Down && numericUpDown.Name == "numericUpDown_posY")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_posY.UpButton();
                }

                if (e.KeyCode == Keys.Left && (numericUpDown.Name == "numericUpDown_posX" || numericUpDown.Name == "numericUpDown_posY"))
                    numericUpDown_posX.DownButton();
                if (e.KeyCode == Keys.Right && (numericUpDown.Name == "numericUpDown_posX" || numericUpDown.Name == "numericUpDown_posY"))
                    numericUpDown_posX.UpButton();

                e.Handled = true;
            }
        }

        private void numericUpDown_size_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
            {
                NumericUpDown numericUpDown = sender as NumericUpDown;
                if (e.KeyCode == Keys.Up && numericUpDown.Name == "numericUpDown_width")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_height.DownButton();
                }
                if (e.KeyCode == Keys.Down && numericUpDown.Name == "numericUpDown_width")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_height.UpButton();
                }

                if (e.KeyCode == Keys.Up && numericUpDown.Name == "numericUpDown_height")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_height.DownButton();
                }
                if (e.KeyCode == Keys.Down && numericUpDown.Name == "numericUpDown_height")
                {
                    e.SuppressKeyPress = false;
                    numericUpDown_height.UpButton();
                }

                if (e.KeyCode == Keys.Left && (numericUpDown.Name == "numericUpDown_width" || numericUpDown.Name == "numericUpDown_height"))
                    numericUpDown_width.DownButton();
                if (e.KeyCode == Keys.Right && (numericUpDown.Name == "numericUpDown_width" || numericUpDown.Name == "numericUpDown_height"))
                    numericUpDown_width.UpButton();

                e.Handled = true;
            }
        }

        private void numericUpDown_width_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (MouseCoordinates.X < 0) return;
            NumericUpDown numericUpDown = sender as NumericUpDown;
            if (e.X <= numericUpDown.Controls[1].Width + 1)
            {
                // Click is in text area
                decimal size = MouseCoordinates.X - numericUpDown_posX.Value;
                if (size > numericUpDown.Maximum) size = numericUpDown.Maximum;
                if (size < numericUpDown.Minimum) size = numericUpDown.Minimum;
                numericUpDown.Value = size;
            }
        }

        private void numericUpDown_height_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (MouseCoordinates.Y < 0) return;
            NumericUpDown numericUpDown = sender as NumericUpDown;
            if (e.X <= numericUpDown.Controls[1].Width + 1)
            {
                // Click is in text area
                decimal size = MouseCoordinates.Y - numericUpDown_posY.Value;
                if (size > numericUpDown.Maximum) size = numericUpDown.Maximum;
                if (size < numericUpDown.Minimum) size = numericUpDown.Minimum;
                numericUpDown.Value = size;
            }
        }
    }
}
