using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlLibrary
{
    /// <summary>Барометр. Максимум, минимум и среднее собраны в группы давления и высоты</summary>
    public partial class UCtrl_Altimeter_Elm_v2 : UserControl
    {
        private bool setValue; // режим задания параметров

        bool visibility_elements = false; // развернут список с элементами
        bool visibilityElement = true; // элемент оторажается на предпросмотре

        public int position = -1; // позиция в наборе элеменетов
        public string selectedElement; // название выбраного элемента

        // параметры и группы в списке сверху вниз
        private static readonly string[] optionsOrder =
        {
            "Number", "Number_Font", "Text_rotation", "Text_circle",
            "Pressure", "Pressure_Font", "Text_rotation_Pressure", "Text_circle_Pressure", "Chart_Pressure", "Group_Pressure",
            "Number_Target", "Number_Target_Font", "Text_rotation_Target", "Text_circle_Target", "Chart_Altitude", "Group_Altitude",
            "Pointer", "Trend_Pressure", "Icon"
        };

        Point cursorPos = new Point(0, 0);

        public UCtrl_Altimeter_Elm_v2()
        {
            InitializeComponent();
            setValue = false;

            button_ElementName.Controls.Add(pictureBox_Arrow_Right);
            button_ElementName.Controls.Add(pictureBox_Arrow_Down);
            button_ElementName.Controls.Add(pictureBox_NotShow);
            button_ElementName.Controls.Add(pictureBox_Show);
            button_ElementName.Controls.Add(pictureBox_Del);

            pictureBox_Arrow_Right.Location = new Point(1, 2);
            pictureBox_Arrow_Right.BackColor = Color.Transparent;

            pictureBox_Arrow_Down.Location = new Point(1, 2);
            pictureBox_Arrow_Down.BackColor = Color.Transparent;

            pictureBox_NotShow.BackColor = Color.Transparent;
            pictureBox_Show.BackColor = Color.Transparent;

            pictureBox_Del.BackColor = Color.Transparent;

            button_Group_Pressure.Controls.Add(pictureBox_Arrow_Right_Group_Pressure);
            button_Group_Pressure.Controls.Add(pictureBox_Arrow_Down_Group_Pressure);
            pictureBox_Arrow_Right_Group_Pressure.Location = new Point(1, 2);
            pictureBox_Arrow_Right_Group_Pressure.BackColor = Color.Transparent;
            pictureBox_Arrow_Down_Group_Pressure.Location = new Point(1, 2);
            pictureBox_Arrow_Down_Group_Pressure.BackColor = Color.Transparent;

            button_Group_Altitude.Controls.Add(pictureBox_Arrow_Right_Group_Altitude);
            button_Group_Altitude.Controls.Add(pictureBox_Arrow_Down_Group_Altitude);
            pictureBox_Arrow_Right_Group_Altitude.Location = new Point(1, 2);
            pictureBox_Arrow_Right_Group_Altitude.BackColor = Color.Transparent;
            pictureBox_Arrow_Down_Group_Altitude.Location = new Point(1, 2);
            pictureBox_Arrow_Down_Group_Altitude.BackColor = Color.Transparent;

            if (!AppUtils.IsLightTheme())
            {
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is PictureBox pb)
                    {
                        if (pb.Image != null) pb.Image = AppUtils.InvertColors(pb.Image);
                        if (pb.BackgroundImage != null) pb.BackgroundImage = AppUtils.InvertColors(pb.BackgroundImage);
                    }
                    if (ctrl is Button btn)
                    {
                        if (btn.Image != null) btn.Image = AppUtils.InvertColors(btn.Image);
                        foreach (Control ctrl_btn in btn.Controls)
                        {
                            if (ctrl_btn is PictureBox pb_btn)
                            {
                                if (pb_btn.Image != null) pb_btn.Image = AppUtils.InvertColors(pb_btn.Image);
                                if (pb_btn.BackgroundImage != null) pb_btn.BackgroundImage = AppUtils.InvertColors(pb_btn.BackgroundImage);
                            }
                        }
                    }
                }
            }
        }

        [Browsable(true)]
        [Description("Происходит при изменении видимости элемента")]
        public event VisibleElementChangedHandler VisibleElementChanged;
        public delegate void VisibleElementChangedHandler(object sender, EventArgs eventArgs, bool visible);

        [Browsable(true)]
        [Description("Происходит при изменении видимости отдельного параметра в элементе")]
        public event VisibleOptionsChangedHandler VisibleOptionsChanged;
        public delegate void VisibleOptionsChangedHandler(object sender, EventArgs eventArgs);

        [Browsable(true)]
        [Description("Происходит при изменении положения параметров в элементе")]
        public event OptionsMovedHandler OptionsMoved;
        public delegate void OptionsMovedHandler(object sender, EventArgs eventArgs, Dictionary<string, int> elementOptions);

        [Browsable(true)]
        [Description("Происходит при изменении выбора элемента")]
        public event SelectChangedHandler SelectChanged;
        public delegate void SelectChangedHandler(object sender, EventArgs eventArgs);

        [Browsable(true)]
        [Description("Происходит при удалении элемента")]
        public event DelElementHandler DelElement;
        public delegate void DelElementHandler(object sender, EventArgs eventArgs);

        private void button_ElementName_Click(object sender, EventArgs e)
        {
            visibility_elements = !visibility_elements;
            tableLayoutPanel1.Visible = visibility_elements;
            label_note.Visible = visibility_elements;
            Controls.SetChildIndex(label_note, 0); // при первом показе порядок меняется, и примечание оказывается над таблицей
            pictureBox_Arrow_Down.Visible = visibility_elements;
            pictureBox_Arrow_Right.Visible = !visibility_elements;
        }

        private void button_Group_Pressure_Click(object sender, EventArgs e)
        {
            Show_Group_Pressure(!tableLayoutPanel_Group_Pressure.Visible);
        }

        /// <summary>Разворачивает или сворачивает группу</summary>
        private void Show_Group_Pressure(bool show)
        {
            tableLayoutPanel_Group_Pressure.Visible = show;
            pictureBox_Arrow_Down_Group_Pressure.Visible = show;
            pictureBox_Arrow_Right_Group_Pressure.Visible = !show;
        }

        private void button_Group_Altitude_Click(object sender, EventArgs e)
        {
            Show_Group_Altitude(!tableLayoutPanel_Group_Altitude.Visible);
        }

        /// <summary>Разворачивает или сворачивает группу</summary>
        private void Show_Group_Altitude(bool show)
        {
            tableLayoutPanel_Group_Altitude.Visible = show;
            pictureBox_Arrow_Down_Group_Altitude.Visible = show;
            pictureBox_Arrow_Right_Group_Altitude.Visible = !show;
        }

        public void ResetHighlightState()
        {
            selectedElement = "";
            SelectElement();
        }

        /// <summary>Строки с параметрами: отдельные и внутри групп</summary>
        private IEnumerable<Control> GetOptionPanels()
        {
            foreach (Control panel in tableLayoutPanel1.Controls)
            {
                TableLayoutPanel group = panel.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
                if (group == null) yield return panel;
                else
                {
                    foreach (Control groupPanel in group.Controls) yield return groupPanel;
                }
            }
        }

        /// <summary>Подсвечивает выбранный параметр</summary>
        private void SelectElement()
        {
            foreach (Control panel in GetOptionPanels())
            {
                Color color = panel.Name == "panel_" + selectedElement ? SystemColors.ActiveCaption : SystemColors.Control;
                panel.BackColor = color;
                foreach (Button button in panel.Controls.OfType<Button>())
                {
                    button.FlatAppearance.MouseOverBackColor = color;
                    button.FlatAppearance.MouseDownBackColor = color;
                }
            }
        }

        /// <summary>Выбор параметра щелчком по строке или по кнопке в ней</summary>
        private void panel_Option_Click(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            Control panel = control is Panel ? control : control.Parent;
            selectedElement = panel.Name.Substring("panel_".Length);

            SelectElement();

            if (SelectChanged != null)
            {
                EventArgs eventArgs = new EventArgs();
                SelectChanged(this, eventArgs);
            }
        }

        /// <summary>Переключатель видимости параметра. Если такого параметра нет, возвращает null</summary>
        private CheckBox GetOptionCheckBox(string name)
        {
            Control panel = GetOptionPanels().FirstOrDefault(p => p.Name == "panel_" + name);
            return panel == null ? null : panel.Controls["checkBox_" + name] as CheckBox;
        }

        #region перетягиваем элементы
        private void Control_MouseDown(object sender, MouseEventArgs e)
        {
            Control control = (Control)sender;
            Panel panel;
            if (control.GetType().Name == "Panel") panel = (Panel)sender;
            else panel = (Panel)control.Parent;
            if (panel != null)
            {
                panel.Tag = new object();
                cursorPos = Cursor.Position;
            }
        }

        private void Control_MouseMove(object sender, MouseEventArgs e)
        {
            Control control = (Control)sender;
            Panel panel;
            if (control.GetType().Name == "Panel") panel = (Panel)sender;
            else panel = (Panel)control.Parent;
            if (panel != null && panel.Tag != null)
            {
                int cursorX = Cursor.Position.X;
                int cursorY = Cursor.Position.Y;
                int dX = Math.Abs(cursorX - cursorPos.X);
                int dY = Math.Abs(cursorY - cursorPos.Y);
                if (dX > 5 || dY > 5)
                    panel.DoDragDrop(sender, DragDropEffects.Move);
            }
        }

        private void Control_MouseUp(object sender, MouseEventArgs e)
        {
            Control control = (Control)sender;
            Panel panel;
            if (control.GetType().Name == "Panel") panel = (Panel)sender;
            else panel = (Panel)control.Parent;
            if (panel != null && panel.Tag != null) panel.Tag = null;
        }

        private void tableLayoutPanel1_DragDrop(object sender, DragEventArgs e)
        {
            int cursorX = Cursor.Position.X;
            int cursorY = Cursor.Position.Y;
            int dX = Math.Abs(cursorX - cursorPos.X);
            int dY = Math.Abs(cursorY - cursorPos.Y);
            if (dX > 5 || dY > 5)
            {
                if (OptionsMoved != null)
                {
                    EventArgs eventArgs = new EventArgs();
                    OptionsMoved(this, eventArgs, GetOptionsPosition());
                }
            }
        }

        private void tableLayoutPanel1_DragOver(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(Button)) && !e.Data.GetDataPresent(typeof(Panel)))
                return;

            e.Effect = e.AllowedEffect;
            Panel draggedPanel = (Panel)e.Data.GetData(typeof(Panel));
            if (draggedPanel == null)
            {
                Button draggedButton = (Button)e.Data.GetData(typeof(Button));
                if (draggedButton != null) draggedPanel = (Panel)draggedButton.Parent;
            }
            if (draggedPanel == null) return;

            Point pt = tableLayoutPanel1.PointToClient(new Point(e.X, e.Y));
            Control control = tableLayoutPanel1.GetChildAtPoint(pt);

            if (control != null)
            {
                int row = tableLayoutPanel1.GetRow(control);
                int rowOld = tableLayoutPanel1.GetRow(draggedPanel);
                // строки разной высоты: развернутая группа выше отдельного параметра
                if (row < rowOld && pt.Y < control.Location.Y + draggedPanel.Height * 0.4) MovePanel(draggedPanel, row);
                if (row > rowOld && pt.Y > control.Location.Y + control.Height * 0.6) MovePanel(draggedPanel, row);
                draggedPanel.Tag = null;
            }
        }

        /// <summary>Переставляет строку, остальные строки сдвигаются</summary>
        private void MovePanel(Control panel, int row)
        {
            int step = row > tableLayoutPanel1.GetRow(panel) ? 1 : -1;
            for (int i = tableLayoutPanel1.GetRow(panel); i != row; i += step)
            {
                Control nextPanel = tableLayoutPanel1.GetControlFromPosition(0, i + step);
                if (nextPanel == null) return;
                tableLayoutPanel1.SetRow(nextPanel, i);
                tableLayoutPanel1.SetRow(panel, i + step);
            }
        }

        private void button_ElementName_MouseDown(object sender, MouseEventArgs e)
        {
            base.OnMouseDown(e);
        }

        private void button_ElementName_MouseMove(object sender, MouseEventArgs e)
        {
            base.OnMouseMove(e);
        }

        private void button_ElementName_MouseUp(object sender, MouseEventArgs e)
        {
            base.OnMouseUp(e);
        }

        #endregion

        private void button_ElementName_SizeChanged(object sender, EventArgs e)
        {
            pictureBox_NotShow.Location = new Point(button_ElementName.Width - pictureBox_Show.Width * 2 - 6, 2);
            pictureBox_Show.Location = new Point(button_ElementName.Width - pictureBox_Show.Width * 2 - 6, 2);

            pictureBox_Del.Location = new Point(button_ElementName.Width - pictureBox_Del.Width - 4, 2);

            // 936 - высота списка с развернутыми группами при масштабе экрана 100%
            if (tableLayoutPanel1.Height > 1170)
            {
                float currentDPI = tableLayoutPanel1.Height / 936f;
                Size imageSize = new Size((int)(16 * currentDPI), (int)(16 * currentDPI));
                List<Button> buttons = GetOptionPanels().Concat(tableLayoutPanel1.Controls.Cast<Control>())
                    .SelectMany(panel => panel.Controls.OfType<Button>()).Distinct().ToList();
                buttons.Add(button_ElementName);
                foreach (Button button in buttons)
                {
                    if (button.Image != null) button.Image = new Bitmap(button.Image, imageSize);
                    foreach (PictureBox pictureBox in button.Controls.OfType<PictureBox>()) pictureBox.BackgroundImageLayout = ImageLayout.Zoom;
                }
            }
        }

        private void pictureBox_Show_Click(object sender, EventArgs e)
        {
            visibilityElement = false;
            pictureBox_Show.Visible = false;
            pictureBox_NotShow.Visible = true;
            SetColorActive();

            if (VisibleElementChanged != null)
            {
                EventArgs eventArgs = new EventArgs();
                VisibleElementChanged(this, eventArgs, visibilityElement);
            }
        }

        private void pictureBox_NotShow_Click(object sender, EventArgs e)
        {
            visibilityElement = true;
            pictureBox_Show.Visible = true;
            pictureBox_NotShow.Visible = false;
            SetColorActive();

            if (VisibleElementChanged != null)
            {
                EventArgs eventArgs = new EventArgs();
                VisibleElementChanged(this, eventArgs, visibilityElement);
            }
        }

        private void pictureBox_Del_Click(object sender, EventArgs e)
        {
            if (DelElement != null)
            {
                EventArgs eventArgs = new EventArgs();
                DelElement(this, eventArgs);
            }
        }

        private void checkBox_Elements_CheckedChanged(object sender, EventArgs e)
        {
            if (VisibleOptionsChanged != null && !setValue)
            {
                EventArgs eventArgs = new EventArgs();
                VisibleOptionsChanged(sender, eventArgs);
            }
        }

        /// <summary>Устанавливаем статус видимости для всего элемента</summary>
        public void SetVisibilityElementStatus(bool status)
        {
            visibilityElement = status;
            pictureBox_NotShow.Visible = !visibilityElement;
            pictureBox_Show.Visible = visibilityElement;
            SetColorActive();
        }

        /// <summary>Устанавливаем статус вкл/выкл для отдельной опции в элементе</summary>
        public void SetVisibilityOptionsStatus(string name, bool status)
        {
            CheckBox checkBox = GetOptionCheckBox(name);
            if (checkBox == null) return;

            setValue = true;
            checkBox.Checked = status;
            setValue = false;
        }

        /// <summary>Возвращаем статус вкл/выкл для отдельной опции в элементе</summary>
        public bool GetVisibilityOptionsStatus(string name)
        {
            CheckBox checkBox = GetOptionCheckBox(name);
            return checkBox != null && checkBox.Checked;
        }

        /// <summary>Устанавливаем порядок опций и групп в элементе</summary>
        public void SetOptionsPosition(Dictionary<int, string> elementOptions)
        {
            int elementCount = tableLayoutPanel1.RowCount;
            for (int row = elementCount - 1; row >= 0; row--)
            {
                if (!elementOptions.ContainsKey(elementCount - row)) continue;
                Control panel = tableLayoutPanel1.Controls["panel_" + elementOptions[elementCount - row]];
                if (panel != null) MovePanel(panel, row);
            }
        }

        /// <summary>Получаем порядок опций и групп в элементе</summary>
        public Dictionary<string, int> GetOptionsPosition()
        {
            Dictionary<string, int> elementOptions = new Dictionary<string, int>();
            int count = tableLayoutPanel1.RowCount;
            for (int i = 0; i < count; i++)
            {
                Control panel = tableLayoutPanel1.GetControlFromPosition(0, i);
                elementOptions.Add(panel.Name.Substring("panel_".Length), count - i);
            }
            return elementOptions;
        }

        public void SettingsClear()
        {
            setValue = true;

            Dictionary<int, string> elementOptions = new Dictionary<int, string>();
            for (int i = 0; i < optionsOrder.Length; i++) elementOptions.Add(optionsOrder.Length - i, optionsOrder[i]);
            SetOptionsPosition(elementOptions);

            foreach (Control panel in GetOptionPanels())
            {
                foreach (CheckBox checkBox in panel.Controls.OfType<CheckBox>()) checkBox.Checked = false;
            }

            Show_Group_Pressure(false);
            Show_Group_Altitude(false);

            visibility_elements = false;
            tableLayoutPanel1.Visible = visibility_elements;
            label_note.Visible = visibility_elements;
            pictureBox_Arrow_Down.Visible = visibility_elements;
            pictureBox_Arrow_Right.Visible = !visibility_elements;

            visibilityElement = true;
            pictureBox_Show.Visible = visibilityElement;
            pictureBox_NotShow.Visible = !visibilityElement;
            SetColorActive();

            setValue = false;
        }

        private void SetColorActive()
        {
            if (visibilityElement)
            {
                button_ElementName.ForeColor = SystemColors.ControlText;
                button_ElementName.BackColor = SystemColors.Control;
            }
            else
            {
                button_ElementName.ForeColor = SystemColors.GrayText;
                button_ElementName.BackColor = SystemColors.ControlLight;
            }
        }
    }
}
