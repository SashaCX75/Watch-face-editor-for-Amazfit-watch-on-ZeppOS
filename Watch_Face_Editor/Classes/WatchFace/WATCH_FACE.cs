using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Watch_Face_Editor
{
    public class WATCH_FACE
    {
        /// <summary>Модель часов и ID циферблата</summary>
        public WatchFace_Info WatchFace_Info { get; set; }

        /// <summary>Основной экран</summary>
        public ScreenNormal ScreenNormal { get; set; }

        /// <summary>Редактируемые стрелки</summary>
        public ScreenAOD ScreenAOD { get; set; }

        /// <summary>Редактируемые элементы</summary>
        public EditableElements Editable_Elements { get; set; }

        /// <summary>AOD экран</summary>
        public ElementEditablePointers ElementEditablePointers { get; set; }

        public DisconnectAlert DisconnectAlert { get; set; }

        public RepeatAlert RepeatAlert { get; set; }

        public TopImage TopImage { get; set; }

        public ElementShortcuts Shortcuts { get; set; }

        public ElementButtons Buttons { get; set; }

        public ElementSwitchBackground SwitchBackground { get; set; }

        public ElementSwitchBG_Color SwitchBG_Color { get; set; }
}

    public class WatchFace_Info
    {
        /// <summary> Название модели часов</summary>
        public string DeviceName { get; set; }

        /// <summary>Id циферблата</summary>
        public long WatchFaceId { get; set; } = 1234567;

        /// <summary>Изображение предпросмотра</summary>
        public string Preview { get; set; }

        /// <summary>Имя циферблата</summary>
        public string WatchFaceName { get; set; }

        /// <summary>Версия циферблата</summary>
        public int WatchFaceVersion { get; set; } = 1;
    }

    public class ScreenNormal
    {
        /// <summary>Задний фон</summary>
        public Background Background { get; set; }

        /// <summary>Набор элементов</summary>
        public List<Object> Elements { get; set; }
    }

    public class ScreenAOD
    {
        /// <summary>Задний фон</summary>
        public Background Background { get; set; }

        /// <summary>Набор элементов</summary>
        public List<Object> Elements { get; set; }
    }

    public class Background : ICloneable
    {
        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        /// <summary>Изображение заднего фона</summary>
        public hmUI_widget_IMG BackgroundImage { get; set; }

        /// <summary>Цвет фона</summary>
        public hmUI_widget_FILL_RECT BackgroundColor { get; set; }

        /// <summary>Редактируемый задний фон</summary>
        public Editable_Background Editable_Background { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG BackgroundImage = null;
            if (this.BackgroundImage != null)
            {
                BackgroundImage = new hmUI_widget_IMG
                {
                    src = this.BackgroundImage.src,
                    x = this.BackgroundImage.x,
                    auto_scale = this.BackgroundImage.auto_scale,
                    y = this.BackgroundImage.y,
                    h = this.BackgroundImage.h,
                    w = this.BackgroundImage.w,

                    position = this.BackgroundImage.position,
                    visible = this.BackgroundImage.visible,
                    show_level = this.BackgroundImage.show_level,
                };
            }

            hmUI_widget_FILL_RECT BackgroundColor = null;
            if (this.BackgroundColor != null)
            {
                BackgroundColor = new hmUI_widget_FILL_RECT
                {
                    x = this.BackgroundColor.x,
                    y = this.BackgroundColor.y,
                    h = this.BackgroundColor.h,
                    w = this.BackgroundColor.w,

                    //position = this.BackgroundImage.position,
                    //enable = this.BackgroundImage.enable,
                    color = this.BackgroundColor.color,
                    show_level = this.BackgroundColor.show_level,
                };
            }

            return new Background
            {
                visible = this.visible,
                BackgroundImage = BackgroundImage,
                BackgroundColor = BackgroundColor
            };
        }
    }

    public class Editable_Background
    {
        /// <summary>Использовать ли в циферблате редактируемый фон</summary>
        public bool enable_edit_bg = true;

        /// <summary>Выбраный задний фон</summary>
        public int selected_background = 0;

        /// <summary>Координаты фона (на всякий случай)</summary>
        public int x = 0;

        /// <summary>Координаты фона (на всякий случай)</summary>
        public int y = 0;

        /// <summary>Размер фона (для определения модели)</summary>
        public int h = 0;

        /// <summary>Размер фона (для определения модели)</summary>
        public int w = 0;

        /// <summary>Перечень картинок для фона</summary>
        public List<BackgroundList> BackgroundList { get; set; }

        /// <summary>Перечень картинок для предпросмотра фона</summary>
        //public List<string> BackgroundPreviewList { get; set; }

        /// <summary>Фон пояснительной надписи</summary>
        public string tips_bg { get; set; }

        /// <summary>Координаты пояснительной надписи</summary>
        public int tips_x { get; set; }

        /// <summary>Координаты пояснительной надписи</summary>
        public int tips_y { get; set; }

        /// <summary>Рамка выделения</summary>
        public string fg { get; set; }

        /// <summary>Отображать редактируемый фон в режиме АОД</summary>
        public bool AOD_show { get; set; } = false;

        /// <summary>Отображать в режиме редактирования</summary>
        public bool showEeditMode { get; set; } = false;
    }

    public class ElementDigitalTime : ICloneable
    {
        public string elementName = "DigitalTime";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_NUMBER Second { get; set; }
        public hmUI_widget_IMG_NUMBER Minute { get; set; }
        public hmUI_widget_IMG_NUMBER Hour { get; set; }
        public hmUI_widget_IMG_TIME_am_pm AmPm { get; set; }

        public hmUI_widget_TEXT Second_Font { get; set; }
        public hmUI_widget_TEXT Minute_Font { get; set; }
        public hmUI_widget_TEXT Hour_Font { get; set; }
        public hmUI_widget_TEXT Hour_min_Font { get; set; }
        public hmUI_widget_TEXT Hour_min_sec_Font { get; set; }

        public hmUI_widget_IMG_NUMBER Second_rotation { get; set; }
        public hmUI_widget_IMG_NUMBER Minute_rotation { get; set; }
        public hmUI_widget_IMG_NUMBER Hour_rotation { get; set; }
        public Text_Circle Second_circle { get; set; }
        public Text_Circle Minute_circle { get; set; }
        public Text_Circle Hour_circle { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Second = null;
            if (this.Second != null)
            {
                Second = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Second.imageX,
                    imageY = this.Second.imageY,
                    space = this.Second.space,
                    angle = this.Second.angle,
                    zero = this.Second.zero,
                    align = this.Second.align,
                    img_First = this.Second.img_First,
                    unit = this.Second.unit,
                    imperial_unit = this.Second.imperial_unit,
                    icon = this.Second.icon,
                    iconPosX = this.Second.iconPosX,
                    iconPosY = this.Second.iconPosY,
                    negative_image = this.Second.negative_image,
                    invalid_image = this.Second.invalid_image,
                    dot_image = this.Second.dot_image,
                    follow = this.Second.follow,
                    alpha = this.Second.alpha,
                    icon_alpha = this.Second.icon_alpha,

                    position = this.Second.position,
                    visible = this.Second.visible,
                    show_level = this.Second.show_level,
                    type = this.Second.type,
                };
            }

            hmUI_widget_TEXT Second_Font = null;
            if (this.Second_Font != null)
            {
                Second_Font = new hmUI_widget_TEXT
                {
                    x = this.Second_Font.x,
                    y = this.Second_Font.y,
                    w = this.Second_Font.w,
                    h = this.Second_Font.h,
                    color = this.Second_Font.color,
                    color_2 = this.Second_Font.color_2,
                    use_color_2 = this.Second_Font.use_color_2,
                    align_h = this.Second_Font.align_h,
                    align_v = this.Second_Font.align_v,
                    text_size = this.Second_Font.text_size,
                    text_style = this.Second_Font.text_style,
                    line_space = this.Second_Font.line_space,
                    char_space = this.Second_Font.char_space,
                    font = this.Second_Font.font,
                    padding = this.Second_Font.padding,
                    unit_type = this.Second_Font.unit_type,
                    unit_string = this.Second_Font.unit_string,
                    unit_end = this.Second_Font.unit_end,
                    centreHorizontally = this.Second_Font.centreHorizontally,
                    centreVertically = this.Second_Font.centreVertically,
                    alpha = this.Second_Font.alpha,

                    use_text_circle = this.Second_Font.use_text_circle,
                    radius = this.Second_Font.radius,
                    start_angle = this.Second_Font.start_angle,
                    end_angle = this.Second_Font.end_angle,
                    mode = this.Second_Font.mode,

                    position = this.Second_Font.position,
                    visible = this.Second_Font.visible,
                    show_level = this.Second_Font.show_level,
                    type = this.Second_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Minute = null;
            if (this.Minute != null)
            {
                Minute = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Minute.imageX,
                    imageY = this.Minute.imageY,
                    space = this.Minute.space,
                    angle = this.Minute.angle,
                    zero = this.Minute.zero,
                    align = this.Minute.align,
                    img_First = this.Minute.img_First,
                    unit = this.Minute.unit,
                    imperial_unit = this.Minute.imperial_unit,
                    icon = this.Minute.icon,
                    iconPosX = this.Minute.iconPosX,
                    iconPosY = this.Minute.iconPosY,
                    negative_image = this.Minute.negative_image,
                    invalid_image = this.Minute.invalid_image,
                    dot_image = this.Minute.dot_image,
                    follow = this.Minute.follow,
                    alpha = this.Minute.alpha,
                    icon_alpha = this.Minute.icon_alpha,

                    position = this.Minute.position,
                    visible = this.Minute.visible,
                    show_level = this.Minute.show_level,
                    type = this.Minute.type,
                };
            }

            hmUI_widget_TEXT Minute_Font = null;
            if (this.Minute_Font != null)
            {
                Minute_Font = new hmUI_widget_TEXT
                {
                    x = this.Minute_Font.x,
                    y = this.Minute_Font.y,
                    w = this.Minute_Font.w,
                    h = this.Minute_Font.h,
                    color = this.Minute_Font.color,
                    color_2 = this.Minute_Font.color_2,
                    use_color_2 = this.Minute_Font.use_color_2,
                    align_h = this.Minute_Font.align_h,
                    align_v = this.Minute_Font.align_v,
                    text_size = this.Minute_Font.text_size,
                    text_style = this.Minute_Font.text_style,
                    line_space = this.Minute_Font.line_space,
                    char_space = this.Minute_Font.char_space,
                    font = this.Minute_Font.font,
                    padding = this.Minute_Font.padding,
                    unit_type = this.Minute_Font.unit_type,
                    unit_string = this.Minute_Font.unit_string,
                    unit_end = this.Minute_Font.unit_end,
                    centreHorizontally = this.Minute_Font.centreHorizontally,
                    centreVertically = this.Minute_Font.centreVertically,
                    alpha = this.Minute_Font.alpha,

                    use_text_circle = this.Minute_Font.use_text_circle,
                    radius = this.Minute_Font.radius,
                    start_angle = this.Minute_Font.start_angle,
                    end_angle = this.Minute_Font.end_angle,
                    mode = this.Minute_Font.mode,

                    position = this.Minute_Font.position,
                    visible = this.Minute_Font.visible,
                    show_level = this.Minute_Font.show_level,
                    type = this.Minute_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Hour = null;
            if (this.Hour != null)
            {
                Hour = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Hour.imageX,
                    imageY = this.Hour.imageY,
                    space = this.Hour.space,
                    angle = this.Hour.angle,
                    zero = this.Hour.zero,
                    align = this.Hour.align,
                    img_First = this.Hour.img_First,
                    unit = this.Hour.unit,
                    imperial_unit = this.Hour.imperial_unit,
                    icon = this.Hour.icon,
                    iconPosX = this.Hour.iconPosX,
                    iconPosY = this.Hour.iconPosY,
                    negative_image = this.Hour.negative_image,
                    invalid_image = this.Hour.invalid_image,
                    dot_image = this.Hour.dot_image,
                    follow = this.Hour.follow,
                    alpha = this.Hour.alpha,
                    icon_alpha = this.Hour.icon_alpha,

                    position = this.Hour.position,
                    visible = this.Hour.visible,
                    show_level = this.Hour.show_level,
                    type = this.Hour.type,
                };
            }

            hmUI_widget_TEXT Hour_Font = null;
            if (this.Hour_Font != null)
            {
                Hour_Font = new hmUI_widget_TEXT
                {
                    x = this.Hour_Font.x,
                    y = this.Hour_Font.y,
                    w = this.Hour_Font.w,
                    h = this.Hour_Font.h,
                    color = this.Hour_Font.color,
                    color_2 = this.Hour_Font.color_2,
                    use_color_2 = this.Hour_Font.use_color_2,
                    align_h = this.Hour_Font.align_h,
                    align_v = this.Hour_Font.align_v,
                    text_size = this.Hour_Font.text_size,
                    text_style = this.Hour_Font.text_style,
                    line_space = this.Hour_Font.line_space,
                    char_space = this.Hour_Font.char_space,
                    font = this.Hour_Font.font,
                    padding = this.Hour_Font.padding,
                    unit_type = this.Hour_Font.unit_type,
                    unit_string = this.Hour_Font.unit_string,
                    unit_end = this.Hour_Font.unit_end,
                    centreHorizontally = this.Hour_Font.centreHorizontally,
                    centreVertically = this.Hour_Font.centreVertically,
                    alpha = this.Hour_Font.alpha,

                    use_text_circle = this.Hour_Font.use_text_circle,
                    radius = this.Hour_Font.radius,
                    start_angle = this.Hour_Font.start_angle,
                    end_angle = this.Hour_Font.end_angle,
                    mode = this.Hour_Font.mode,

                    position = this.Hour_Font.position,
                    visible = this.Hour_Font.visible,
                    show_level = this.Hour_Font.show_level,
                    type = this.Hour_Font.type,
                };
            }

            hmUI_widget_TEXT Hour_min_Font = null;
            if (this.Hour_min_Font != null)
            {
                Hour_min_Font = new hmUI_widget_TEXT
                {
                    x = this.Hour_min_Font.x,
                    y = this.Hour_min_Font.y,
                    w = this.Hour_min_Font.w,
                    h = this.Hour_min_Font.h,
                    color = this.Hour_min_Font.color,
                    color_2 = this.Hour_min_Font.color_2,
                    use_color_2 = this.Hour_min_Font.use_color_2,
                    align_h = this.Hour_min_Font.align_h,
                    align_v = this.Hour_min_Font.align_v,
                    text_size = this.Hour_min_Font.text_size,
                    text_style = this.Hour_min_Font.text_style,
                    line_space = this.Hour_min_Font.line_space,
                    char_space = this.Hour_min_Font.char_space,
                    font = this.Hour_min_Font.font,
                    padding = this.Hour_min_Font.padding,
                    unit_type = this.Hour_min_Font.unit_type,
                    unit_string = this.Hour_min_Font.unit_string,
                    unit_end = this.Hour_min_Font.unit_end,
                    centreHorizontally = this.Hour_min_Font.centreHorizontally,
                    centreVertically = this.Hour_min_Font.centreVertically,
                    alpha = this.Hour_min_Font.alpha,

                    use_text_circle = this.Hour_min_Font.use_text_circle,
                    radius = this.Hour_min_Font.radius,
                    start_angle = this.Hour_min_Font.start_angle,
                    end_angle = this.Hour_min_Font.end_angle,
                    mode = this.Hour_min_Font.mode,

                    position = this.Hour_min_Font.position,
                    visible = this.Hour_min_Font.visible,
                    show_level = this.Hour_min_Font.show_level,
                    type = this.Hour_min_Font.type,
                };
            }

            hmUI_widget_TEXT Hour_min_sec_Font = null;
            if (this.Hour_min_sec_Font != null)
            {
                Hour_min_sec_Font = new hmUI_widget_TEXT
                {
                    x = this.Hour_min_sec_Font.x,
                    y = this.Hour_min_sec_Font.y,
                    w = this.Hour_min_sec_Font.w,
                    h = this.Hour_min_sec_Font.h,
                    color = this.Hour_min_sec_Font.color,
                    color_2 = this.Hour_min_sec_Font.color_2,
                    use_color_2 = this.Hour_min_sec_Font.use_color_2,
                    align_h = this.Hour_min_sec_Font.align_h,
                    align_v = this.Hour_min_sec_Font.align_v,
                    text_size = this.Hour_min_sec_Font.text_size,
                    text_style = this.Hour_min_sec_Font.text_style,
                    line_space = this.Hour_min_sec_Font.line_space,
                    char_space = this.Hour_min_sec_Font.char_space,
                    font = this.Hour_min_sec_Font.font,
                    padding = this.Hour_min_sec_Font.padding,
                    unit_type = this.Hour_min_sec_Font.unit_type,
                    unit_string = this.Hour_min_sec_Font.unit_string,
                    unit_end = this.Hour_min_sec_Font.unit_end,
                    centreHorizontally = this.Hour_min_sec_Font.centreHorizontally,
                    centreVertically = this.Hour_min_sec_Font.centreVertically,
                    alpha = this.Hour_min_sec_Font.alpha,

                    use_text_circle = this.Hour_min_sec_Font.use_text_circle,
                    radius = this.Hour_min_sec_Font.radius,
                    start_angle = this.Hour_min_sec_Font.start_angle,
                    end_angle = this.Hour_min_sec_Font.end_angle,
                    mode = this.Hour_min_sec_Font.mode,

                    position = this.Hour_min_sec_Font.position,
                    visible = this.Hour_min_sec_Font.visible,
                    show_level = this.Hour_min_sec_Font.show_level,
                    type = this.Hour_min_sec_Font.type,
                };
            }

            hmUI_widget_IMG_TIME_am_pm AmPm = null;
            if (this.AmPm != null)
            {
                AmPm = new hmUI_widget_IMG_TIME_am_pm
                {
                    am_x = this.AmPm.am_x,
                    am_y = this.AmPm.am_y,
                    am_img = this.AmPm.am_img,
                    pm_x = this.AmPm.pm_x,
                    pm_y = this.AmPm.pm_y,
                    pm_img = this.AmPm.pm_img,

                    position = this.AmPm.position,
                    visible = this.AmPm.visible,
                    show_level = this.AmPm.show_level,
                };
            }

            hmUI_widget_IMG_NUMBER Second_rotation = null;
            if (this.Second_rotation != null)
            {
                Second_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Second_rotation.imageX,
                    imageY = this.Second_rotation.imageY,
                    space = this.Second_rotation.space,
                    angle = this.Second_rotation.angle,
                    zero = this.Second_rotation.zero,
                    align = this.Second_rotation.align,
                    img_First = this.Second_rotation.img_First,
                    unit = this.Second_rotation.unit,
                    imperial_unit = this.Second_rotation.imperial_unit,
                    icon = this.Second_rotation.icon,
                    iconPosX = this.Second_rotation.iconPosX,
                    iconPosY = this.Second_rotation.iconPosY,
                    negative_image = this.Second_rotation.negative_image,
                    invalid_image = this.Second_rotation.invalid_image,
                    dot_image = this.Second_rotation.dot_image,
                    unit_in_alignment = this.Second_rotation.unit_in_alignment,
                    alpha = this.Second_rotation.alpha,
                    icon_alpha = this.Second_rotation.icon_alpha,

                    position = this.Second_rotation.position,
                    visible = this.Second_rotation.visible,
                    show_level = this.Second_rotation.show_level,
                    type = this.Second_rotation.type,
                };
            }

            hmUI_widget_IMG_NUMBER Minute_rotation = null;
            if (this.Minute_rotation != null)
            {
                Minute_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Minute_rotation.imageX,
                    imageY = this.Minute_rotation.imageY,
                    space = this.Minute_rotation.space,
                    angle = this.Minute_rotation.angle,
                    zero = this.Minute_rotation.zero,
                    align = this.Minute_rotation.align,
                    img_First = this.Minute_rotation.img_First,
                    unit = this.Minute_rotation.unit,
                    imperial_unit = this.Minute_rotation.imperial_unit,
                    icon = this.Minute_rotation.icon,
                    iconPosX = this.Minute_rotation.iconPosX,
                    iconPosY = this.Minute_rotation.iconPosY,
                    negative_image = this.Minute_rotation.negative_image,
                    invalid_image = this.Minute_rotation.invalid_image,
                    dot_image = this.Minute_rotation.dot_image,
                    unit_in_alignment = this.Minute_rotation.unit_in_alignment,
                    alpha = this.Minute_rotation.alpha,
                    icon_alpha = this.Minute_rotation.icon_alpha,

                    position = this.Minute_rotation.position,
                    visible = this.Minute_rotation.visible,
                    show_level = this.Minute_rotation.show_level,
                    type = this.Minute_rotation.type,
                };
            }

            hmUI_widget_IMG_NUMBER Hour_rotation = null;
            if (this.Hour_rotation != null)
            {
                Hour_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Hour_rotation.imageX,
                    imageY = this.Hour_rotation.imageY,
                    space = this.Hour_rotation.space,
                    angle = this.Hour_rotation.angle,
                    zero = this.Hour_rotation.zero,
                    align = this.Hour_rotation.align,
                    img_First = this.Hour_rotation.img_First,
                    unit = this.Hour_rotation.unit,
                    imperial_unit = this.Hour_rotation.imperial_unit,
                    icon = this.Hour_rotation.icon,
                    iconPosX = this.Hour_rotation.iconPosX,
                    iconPosY = this.Hour_rotation.iconPosY,
                    negative_image = this.Hour_rotation.negative_image,
                    invalid_image = this.Hour_rotation.invalid_image,
                    dot_image = this.Hour_rotation.dot_image,
                    unit_in_alignment = this.Hour_rotation.unit_in_alignment,
                    alpha = this.Hour_rotation.alpha,
                    icon_alpha = this.Hour_rotation.icon_alpha,

                    position = this.Hour_rotation.position,
                    visible = this.Hour_rotation.visible,
                    show_level = this.Hour_rotation.show_level,
                    type = this.Hour_rotation.type,
                };
            }

            Text_Circle Second_circle = null;
            if (this.Second_circle != null)
            {
                Second_circle = new Text_Circle
                {
                    circle_center_X = this.Second_circle.circle_center_X,
                    circle_center_Y = this.Second_circle.circle_center_Y,
                    radius = this.Second_circle.radius,
                    angle = this.Second_circle.angle,
                    char_space_angle = this.Second_circle.char_space_angle,
                    zero = this.Second_circle.zero,
                    img_First = this.Second_circle.img_First,
                    unit = this.Second_circle.unit,
                    imperial_unit = this.Second_circle.imperial_unit,
                    dot_image = this.Second_circle.dot_image,
                    error_image = this.Second_circle.error_image,
                    //error_width = this.Second_circle.error_width,
                    vertical_alignment = this.Second_circle.vertical_alignment,
                    horizontal_alignment = this.Second_circle.horizontal_alignment,
                    reverse_direction = this.Second_circle.reverse_direction,
                    unit_in_alignment = this.Second_circle.unit_in_alignment,

                    position = this.Second_circle.position,
                    visible = this.Second_circle.visible,
                    show_level = this.Second_circle.show_level,
                    type = this.Second_circle.type,
                };
            }

            Text_Circle Minute_circle = null;
            if (this.Minute_circle != null)
            {
                Minute_circle = new Text_Circle
                {
                    circle_center_X = this.Minute_circle.circle_center_X,
                    circle_center_Y = this.Minute_circle.circle_center_Y,
                    radius = this.Minute_circle.radius,
                    angle = this.Minute_circle.angle,
                    char_space_angle = this.Minute_circle.char_space_angle,
                    zero = this.Minute_circle.zero,
                    img_First = this.Minute_circle.img_First,
                    unit = this.Minute_circle.unit,
                    imperial_unit = this.Minute_circle.imperial_unit,
                    dot_image = this.Minute_circle.dot_image,
                    error_image = this.Minute_circle.error_image,
                    //error_width = this.Minute_circle.error_width,
                    vertical_alignment = this.Minute_circle.vertical_alignment,
                    horizontal_alignment = this.Minute_circle.horizontal_alignment,
                    reverse_direction = this.Minute_circle.reverse_direction,
                    unit_in_alignment = this.Minute_circle.unit_in_alignment,

                    position = this.Minute_circle.position,
                    visible = this.Minute_circle.visible,
                    show_level = this.Second_circle.show_level,
                    type = this.Minute_circle.type,
                };
            }

            Text_Circle Hour_circle = null;
            if (this.Hour_circle != null)
            {
                Hour_circle = new Text_Circle
                {
                    circle_center_X = this.Hour_circle.circle_center_X,
                    circle_center_Y = this.Hour_circle.circle_center_Y,
                    radius = this.Hour_circle.radius,
                    angle = this.Hour_circle.angle,
                    char_space_angle = this.Hour_circle.char_space_angle,
                    zero = this.Hour_circle.zero,
                    img_First = this.Hour_circle.img_First,
                    unit = this.Hour_circle.unit,
                    imperial_unit = this.Hour_circle.imperial_unit,
                    dot_image = this.Hour_circle.dot_image,
                    error_image = this.Hour_circle.error_image,
                    //error_width = this.Hour_circle.error_width,
                    vertical_alignment = this.Hour_circle.vertical_alignment,
                    horizontal_alignment = this.Hour_circle.horizontal_alignment,
                    reverse_direction = this.Hour_circle.reverse_direction,
                    unit_in_alignment = this.Hour_circle.unit_in_alignment,

                    position = this.Hour_circle.position,
                    visible = this.Hour_circle.visible,
                    show_level = this.Second_circle.show_level,
                    type = this.Hour_circle.type,
                };
            }


            return new ElementDigitalTime
            {
                elementName = this.elementName,
                visible = this.visible,
                Second = Second,
                Minute = Minute,
                Hour = Hour,
                AmPm = AmPm,

                Second_Font = Second_Font,
                Minute_Font = Minute_Font,
                Hour_Font = Hour_Font,
                Hour_min_Font = Hour_min_Font,
                Hour_min_sec_Font = Hour_min_sec_Font,

                Second_rotation = Second_rotation,
                Minute_rotation = Minute_rotation,
                Hour_rotation = Hour_rotation,

                Second_circle = Second_circle,
                Minute_circle = Minute_circle,
                Hour_circle = Hour_circle,
            };
        }
    }

    public class ElementDigitalTime_v2 : ICloneable
    {
        public string elementName = "DigitalTime_v2";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public DigitalTimeGroup Group_Second { get; set; }
        public DigitalTimeGroup Group_Minute { get; set; }
        public DigitalTimeGroup Group_Hour { get; set; }

        public hmUI_widget_IMG_TIME_am_pm AmPm { get; set; }

        public hmUI_widget_TEXT Hour_Min_Font { get; set; }
        public hmUI_widget_TEXT Hour_Min_Sec_Font { get; set; }

        public object Clone()
        {
            DigitalTimeGroup Group_Second = null;
            if (this.Group_Second != null)
            {
                Group_Second = (DigitalTimeGroup)this.Group_Second.Clone();
            }
            DigitalTimeGroup Group_Minute = null;
            if (this.Group_Minute != null)
            {
                Group_Minute = (DigitalTimeGroup)this.Group_Minute.Clone();
            }
            DigitalTimeGroup Group_Hour = null;
            if (this.Group_Hour != null)
            {
                Group_Hour = (DigitalTimeGroup)this.Group_Hour.Clone();
            }

            hmUI_widget_TEXT Hour_Min_Font = null;
            if (this.Hour_Min_Font != null)
            {
                Hour_Min_Font = new hmUI_widget_TEXT
                {
                    x = this.Hour_Min_Font.x,
                    y = this.Hour_Min_Font.y,
                    w = this.Hour_Min_Font.w,
                    h = this.Hour_Min_Font.h,
                    color = this.Hour_Min_Font.color,
                    color_2 = this.Hour_Min_Font.color_2,
                    use_color_2 = this.Hour_Min_Font.use_color_2,
                    align_h = this.Hour_Min_Font.align_h,
                    align_v = this.Hour_Min_Font.align_v,
                    text_size = this.Hour_Min_Font.text_size,
                    text_style = this.Hour_Min_Font.text_style,
                    line_space = this.Hour_Min_Font.line_space,
                    char_space = this.Hour_Min_Font.char_space,
                    font = this.Hour_Min_Font.font,
                    padding = this.Hour_Min_Font.padding,
                    unit_type = this.Hour_Min_Font.unit_type,
                    unit_string = this.Hour_Min_Font.unit_string,
                    unit_end = this.Hour_Min_Font.unit_end,
                    centreHorizontally = this.Hour_Min_Font.centreHorizontally,
                    centreVertically = this.Hour_Min_Font.centreVertically,
                    alpha = this.Hour_Min_Font.alpha,

                    use_text_circle = this.Hour_Min_Font.use_text_circle,
                    radius = this.Hour_Min_Font.radius,
                    start_angle = this.Hour_Min_Font.start_angle,
                    end_angle = this.Hour_Min_Font.end_angle,
                    mode = this.Hour_Min_Font.mode,

                    position = this.Hour_Min_Font.position,
                    visible = this.Hour_Min_Font.visible,
                    show_level = this.Hour_Min_Font.show_level,
                    type = this.Hour_Min_Font.type,
                };
            }

            hmUI_widget_TEXT Hour_Min_Sec_Font = null;
            if (this.Hour_Min_Sec_Font != null)
            {
                Hour_Min_Sec_Font = new hmUI_widget_TEXT
                {
                    x = this.Hour_Min_Sec_Font.x,
                    y = this.Hour_Min_Sec_Font.y,
                    w = this.Hour_Min_Sec_Font.w,
                    h = this.Hour_Min_Sec_Font.h,
                    color = this.Hour_Min_Sec_Font.color,
                    color_2 = this.Hour_Min_Sec_Font.color_2,
                    use_color_2 = this.Hour_Min_Sec_Font.use_color_2,
                    align_h = this.Hour_Min_Sec_Font.align_h,
                    align_v = this.Hour_Min_Sec_Font.align_v,
                    text_size = this.Hour_Min_Sec_Font.text_size,
                    text_style = this.Hour_Min_Sec_Font.text_style,
                    line_space = this.Hour_Min_Sec_Font.line_space,
                    char_space = this.Hour_Min_Sec_Font.char_space,
                    font = this.Hour_Min_Sec_Font.font,
                    padding = this.Hour_Min_Sec_Font.padding,
                    unit_type = this.Hour_Min_Sec_Font.unit_type,
                    unit_string = this.Hour_Min_Sec_Font.unit_string,
                    unit_end = this.Hour_Min_Sec_Font.unit_end,
                    centreHorizontally = this.Hour_Min_Sec_Font.centreHorizontally,
                    centreVertically = this.Hour_Min_Sec_Font.centreVertically,
                    alpha = this.Hour_Min_Sec_Font.alpha,

                    use_text_circle = this.Hour_Min_Sec_Font.use_text_circle,
                    radius = this.Hour_Min_Sec_Font.radius,
                    start_angle = this.Hour_Min_Sec_Font.start_angle,
                    end_angle = this.Hour_Min_Sec_Font.end_angle,
                    mode = this.Hour_Min_Sec_Font.mode,

                    position = this.Hour_Min_Sec_Font.position,
                    visible = this.Hour_Min_Sec_Font.visible,
                    show_level = this.Hour_Min_Sec_Font.show_level,
                    type = this.Hour_Min_Sec_Font.type,
                };
            }

            hmUI_widget_IMG_TIME_am_pm AmPm = null;
            if (this.AmPm != null)
            {
                AmPm = new hmUI_widget_IMG_TIME_am_pm
                {
                    am_x = this.AmPm.am_x,
                    am_y = this.AmPm.am_y,
                    am_img = this.AmPm.am_img,
                    pm_x = this.AmPm.pm_x,
                    pm_y = this.AmPm.pm_y,
                    pm_img = this.AmPm.pm_img,

                    position = this.AmPm.position,
                    visible = this.AmPm.visible,
                    show_level = this.AmPm.show_level,
                };
            }



            return new ElementDigitalTime_v2
            {
                elementName = this.elementName,
                visible = this.visible,

                Group_Second = Group_Second,
                Group_Minute = Group_Minute,
                Group_Hour = Group_Hour,

                AmPm = AmPm,

                Hour_Min_Font = Hour_Min_Font,
                Hour_Min_Sec_Font = Hour_Min_Sec_Font,
            };
        }
    }

    public class DigitalTimeGroup : ICloneable
    {
        /// <summary>Позиция в наборе элементов</summary>
        public int position = -1;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    //image_width = this.Text_circle.image_width,
                    //image_height = this.Text_circle.image_height,
                    unit = this.Text_circle.unit,
                    //unit_width = this.Text_circle.unit_width,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    //dot_image_width = this.Text_circle.dot_image_width,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            return new DigitalTimeGroup
            {
                position = this.position,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
            };
        }
    }

    public class ElementAnalogTime : ICloneable
    {
        public string elementName = "AnalogTime";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_POINTER Second { get; set; }
        public hmUI_widget_IMG_POINTER Minute { get; set; }
        public hmUI_widget_IMG_POINTER Hour { get; set; }

        /// <summary>Основной экран или AOD</summary>
        public string show_level = "";

        public object Clone()
        {
            hmUI_widget_IMG_POINTER Second = null;
            if (this.Second != null)
            {
                Second = new hmUI_widget_IMG_POINTER
                {
                    src = this.Second.src,
                    center_x = this.Second.center_x,
                    center_y = this.Second.center_y,
                    pos_x = this.Second.pos_x,
                    pos_y = this.Second.pos_y,
                    start_angle = this.Second.start_angle,
                    end_angle = this.Second.end_angle,
                    cover_path = this.Second.cover_path,
                    cover_x = this.Second.cover_x,
                    cover_y = this.Second.cover_y,
                    scale = this.Second.scale,
                    scale_x = this.Second.scale_x,
                    scale_y = this.Second.scale_y,

                    position = this.Second.position,
                    visible = this.Second.visible,
                    show_level = this.Second.show_level,
                    type = this.Second.type,
                };
            }

            hmUI_widget_IMG_POINTER Minute = null;
            if (this.Minute != null)
            {
                Minute = new hmUI_widget_IMG_POINTER
                {
                    src = this.Minute.src,
                    center_x = this.Minute.center_x,
                    center_y = this.Minute.center_y,
                    pos_x = this.Minute.pos_x,
                    pos_y = this.Minute.pos_y,
                    start_angle = this.Minute.start_angle,
                    end_angle = this.Minute.end_angle,
                    cover_path = this.Minute.cover_path,
                    cover_x = this.Minute.cover_x,
                    cover_y = this.Minute.cover_y,
                    scale = this.Minute.scale,
                    scale_x = this.Minute.scale_x,
                    scale_y = this.Minute.scale_y,

                    position = this.Minute.position,
                    visible = this.Minute.visible,
                    show_level = this.Minute.show_level,
                    type = this.Minute.type,
                };
            }

            hmUI_widget_IMG_POINTER Hour = null;
            if (this.Hour != null)
            {
                Hour = new hmUI_widget_IMG_POINTER
                {
                    src = this.Hour.src,
                    center_x = this.Hour.center_x,
                    center_y = this.Hour.center_y,
                    pos_x = this.Hour.pos_x,
                    pos_y = this.Hour.pos_y,
                    start_angle = this.Hour.start_angle,
                    end_angle = this.Hour.end_angle,
                    cover_path = this.Hour.cover_path,
                    cover_x = this.Hour.cover_x,
                    cover_y = this.Hour.cover_y,
                    scale = this.Hour.scale,
                    scale_x = this.Hour.scale_x,
                    scale_y = this.Hour.scale_y,

                    position = this.Hour.position,
                    visible = this.Hour.visible,
                    show_level = this.Hour.show_level,
                    type = this.Hour.type,
                };
            }

            return new ElementAnalogTime
            {
                elementName = this.elementName,
                visible = this.visible,
                Second = Second,
                Minute = Minute,
                Hour = Hour,
            };
        }
    }

    public class ElementAnalogTimePro : ICloneable
    {
        public string elementName = "AnalogTimePro";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_POINTER Second { get; set; }
        public hmUI_widget_IMG_POINTER Minute { get; set; }
        public hmUI_widget_IMG_POINTER Hour { get; set; }

        public Smooth_Second SmoothSecond { get; set; }

        public bool Format_24hour { get; set; } = false;

        public int Format_24hour_position = -1;


        /// <summary>Основной экран или AOD</summary>
        public string show_level = "";

        public object Clone()
        {
            Smooth_Second SmoothSecond = null;
            if (this.SmoothSecond != null)
            {
                SmoothSecond = new Smooth_Second
                {
                    position = this.SmoothSecond.position,
                    enable = this.SmoothSecond.enable,
                    type = this.SmoothSecond.type,
                    fps = this.SmoothSecond.fps,
                };
            }

            hmUI_widget_IMG_POINTER Second = null;
            if (this.Second != null)
            {
                Second = new hmUI_widget_IMG_POINTER
                {
                    src = this.Second.src,
                    center_x = this.Second.center_x,
                    center_y = this.Second.center_y,
                    pos_x = this.Second.pos_x,
                    pos_y = this.Second.pos_y,
                    start_angle = this.Second.start_angle,
                    end_angle = this.Second.end_angle,
                    cover_path = this.Second.cover_path,
                    cover_x = this.Second.cover_x,
                    cover_y = this.Second.cover_y,
                    scale = this.Second.scale,
                    scale_x = this.Second.scale_x,
                    scale_y = this.Second.scale_y,

                    position = this.Second.position,
                    visible = this.Second.visible,
                    show_level = this.Second.show_level,
                    type = this.Second.type,
                };
            }

            hmUI_widget_IMG_POINTER Minute = null;
            if (this.Minute != null)
            {
                Minute = new hmUI_widget_IMG_POINTER
                {
                    src = this.Minute.src,
                    center_x = this.Minute.center_x,
                    center_y = this.Minute.center_y,
                    pos_x = this.Minute.pos_x,
                    pos_y = this.Minute.pos_y,
                    start_angle = this.Minute.start_angle,
                    end_angle = this.Minute.end_angle,
                    cover_path = this.Minute.cover_path,
                    cover_x = this.Minute.cover_x,
                    cover_y = this.Minute.cover_y,
                    scale = this.Minute.scale,
                    scale_x = this.Minute.scale_x,
                    scale_y = this.Minute.scale_y,

                    position = this.Minute.position,
                    visible = this.Minute.visible,
                    show_level = this.Minute.show_level,
                    type = this.Minute.type,
                };
            }

            hmUI_widget_IMG_POINTER Hour = null;
            if (this.Hour != null)
            {
                Hour = new hmUI_widget_IMG_POINTER
                {
                    src = this.Hour.src,
                    center_x = this.Hour.center_x,
                    center_y = this.Hour.center_y,
                    pos_x = this.Hour.pos_x,
                    pos_y = this.Hour.pos_y,
                    start_angle = this.Hour.start_angle,
                    end_angle = this.Hour.end_angle,
                    cover_path = this.Hour.cover_path,
                    cover_x = this.Hour.cover_x,
                    cover_y = this.Hour.cover_y,
                    scale = this.Hour.scale,
                    scale_x = this.Hour.scale_x,
                    scale_y = this.Hour.scale_y,

                    position = this.Hour.position,
                    visible = this.Hour.visible,
                    show_level = this.Hour.show_level,
                    type = this.Hour.type,
                };
            }

            return new ElementAnalogTimePro
            {
                elementName = this.elementName,
                visible = this.visible,
                Format_24hour = this.Format_24hour,
                Format_24hour_position = this.Format_24hour_position,
                SmoothSecond = SmoothSecond,
                Second = Second,
                Minute = Minute,
                Hour = Hour,
            };
        }
    }
    
    public class ElementTimeCircle : ICloneable
    {
        public string elementName = "TimeCircle";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public Circle_Scale Second { get; set; }
        public Circle_Scale Minute { get; set; }
        public Circle_Scale Hour { get; set; }

        public bool Smooth { get; set; } = false;

        public int Smooth_position = -2;

        public bool Format_24hour { get; set; } = false;

        public int Format_24hour_position = -1;

        /// <summary>Основной экран или AOD</summary>
        public string show_level = "";

        public object Clone()
        {

            Circle_Scale Second = null;
            if (this.Second != null)
            {
                Second = new Circle_Scale
                {
                    center_x = this.Second.center_x,
                    center_y = this.Second.center_y,
                    start_angle = this.Second.start_angle,
                    end_angle = this.Second.end_angle,
                    color = this.Second.color,
                    radius = this.Second.radius,
                    line_width = this.Second.line_width,
                    line_cap = this.Second.line_cap,
                    mirror = this.Second.mirror,
                    inversion = this.Second.inversion,
                    src = this.Second.src,
                    arc_type = this.Second.arc_type,
                    alpha = this.Second.alpha,

                    position = this.Second.position,
                    visible = this.Second.visible,
                    show_level = this.Second.show_level,
                    type = this.Second.type,
                };
            }

            Circle_Scale Minute = null;
            if (this.Minute != null)
            {
                Minute = new Circle_Scale
                {
                    center_x = this.Minute.center_x,
                    center_y = this.Minute.center_y,
                    start_angle = this.Minute.start_angle,
                    end_angle = this.Minute.end_angle,
                    color = this.Minute.color,
                    radius = this.Minute.radius,
                    line_width = this.Minute.line_width,
                    line_cap = this.Minute.line_cap,
                    mirror = this.Minute.mirror,
                    inversion = this.Minute.inversion,
                    src = this.Minute.src,
                    arc_type = this.Minute.arc_type,
                    alpha = this.Minute.alpha,

                    position = this.Minute.position,
                    visible = this.Minute.visible,
                    show_level = this.Minute.show_level,
                    type = this.Minute.type,
                };
            }

            Circle_Scale Hour = null;
            if (this.Hour != null)
            {
                Hour = new Circle_Scale
                {
                    center_x = this.Hour.center_x,
                    center_y = this.Hour.center_y,
                    start_angle = this.Hour.start_angle,
                    end_angle = this.Hour.end_angle,
                    color = this.Hour.color,
                    radius = this.Hour.radius,
                    line_width = this.Hour.line_width,
                    line_cap = this.Hour.line_cap,
                    mirror = this.Hour.mirror,
                    inversion = this.Hour.inversion,
                    src = this.Hour.src,
                    arc_type = this.Hour.arc_type,
                    alpha = this.Hour.alpha,

                    position = this.Hour.position,
                    visible = this.Hour.visible,
                    show_level = this.Hour.show_level,
                    type = this.Hour.type,
                };
            }

            return new ElementTimeCircle
            {
                elementName = this.elementName,
                visible = this.visible,

                Smooth = Smooth,
                Smooth_position = Smooth_position,
                Format_24hour = this.Format_24hour,
                Format_24hour_position = this.Format_24hour_position,
                Second = Second,
                Minute = Minute,
                Hour = Hour,
            };
        }
    }

    public class ElementWorldClock : ICloneable
    {
        public string elementName = "WorldClock";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_TEXT Time { get; set; }
        public hmUI_widget_TEXT TimeZone { get; set; }
        public hmUI_widget_TEXT CityName { get; set; }
        public hmUI_widget_TEXT TimeDifference { get; set; }
        public Button ButtonNext { get; set; }
        public Button ButtonPrev { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        /// <summary>Часовая стрелка мирового времени</summary>
        public hmUI_widget_IMG_POINTER HourPointer { get; set; }

        /// <summary>Минутная стрелка мирового времени</summary>
        public hmUI_widget_IMG_POINTER MinutePointer { get; set; }

        private static hmUI_widget_IMG_POINTER ClonePointer(hmUI_widget_IMG_POINTER pointer)
        {
            if (pointer == null) return null;
            return new hmUI_widget_IMG_POINTER
            {
                src = pointer.src,
                center_x = pointer.center_x,
                center_y = pointer.center_y,
                pos_x = pointer.pos_x,
                pos_y = pointer.pos_y,
                start_angle = pointer.start_angle,
                end_angle = pointer.end_angle,
                cover_path = pointer.cover_path,
                cover_x = pointer.cover_x,
                cover_y = pointer.cover_y,
                scale = pointer.scale,
                scale_x = pointer.scale_x,
                scale_y = pointer.scale_y,

                position = pointer.position,
                visible = pointer.visible,
                show_level = pointer.show_level,
                type = pointer.type,
            };
        }

        public object Clone()
        {
            hmUI_widget_TEXT Time = null;
            if (this.Time != null)
            {
                Time = new hmUI_widget_TEXT
                {
                    x = this.Time.x,
                    y = this.Time.y,
                    w = this.Time.w,
                    h = this.Time.h,
                    color = this.Time.color,
                    color_2 = this.Time.color_2,
                    use_color_2 = this.Time.use_color_2,
                    align_h = this.Time.align_h,
                    align_v = this.Time.align_v,
                    text_size = this.Time.text_size,
                    text_style = this.Time.text_style,
                    line_space = this.Time.line_space,
                    char_space = this.Time.char_space,
                    font = this.Time.font,
                    padding = this.Time.padding,
                    unit_type = this.Time.unit_type,
                    unit_string = this.Time.unit_string,
                    unit_end = this.Time.unit_end,
                    centreHorizontally = this.Time.centreHorizontally,
                    centreVertically = this.Time.centreVertically,
                    alpha = this.Time.alpha,

                    use_text_circle = this.Time.use_text_circle,
                    radius = this.Time.radius,
                    start_angle = this.Time.start_angle,
                    end_angle = this.Time.end_angle,
                    mode = this.Time.mode,

                    position = this.Time.position,
                    visible = this.Time.visible,
                    show_level = this.Time.show_level,
                    type = this.Time.type,
                };
            }

            hmUI_widget_TEXT TimeZone = null;
            if (this.TimeZone != null)
            {
                TimeZone = new hmUI_widget_TEXT
                {
                    x = this.TimeZone.x,
                    y = this.TimeZone.y,
                    w = this.TimeZone.w,
                    h = this.TimeZone.h,
                    color = this.TimeZone.color,
                    color_2 = this.TimeZone.color_2,
                    use_color_2 = this.TimeZone.use_color_2,
                    align_h = this.TimeZone.align_h,
                    align_v = this.TimeZone.align_v,
                    text_size = this.TimeZone.text_size,
                    text_style = this.TimeZone.text_style,
                    line_space = this.TimeZone.line_space,
                    char_space = this.TimeZone.char_space,
                    font = this.TimeZone.font,
                    padding = this.TimeZone.padding,
                    unit_type = this.TimeZone.unit_type,
                    unit_string = this.TimeZone.unit_string,
                    unit_end = this.TimeZone.unit_end,
                    centreHorizontally = this.TimeZone.centreHorizontally,
                    centreVertically = this.TimeZone.centreVertically,
                    alpha = this.TimeZone.alpha,

                    use_text_circle = this.TimeZone.use_text_circle,
                    radius = this.TimeZone.radius,
                    start_angle = this.TimeZone.start_angle,
                    end_angle = this.TimeZone.end_angle,
                    mode = this.TimeZone.mode,

                    position = this.TimeZone.position,
                    visible = this.TimeZone.visible,
                    show_level = this.TimeZone.show_level,
                    type = this.TimeZone.type,
                };
            }

            hmUI_widget_TEXT CityName = null;
            if (this.CityName != null)
            {
                CityName = new hmUI_widget_TEXT
                {
                    x = this.CityName.x,
                    y = this.CityName.y,
                    w = this.CityName.w,
                    h = this.CityName.h,
                    color = this.CityName.color,
                    color_2 = this.CityName.color_2,
                    use_color_2 = this.CityName.use_color_2,
                    align_h = this.CityName.align_h,
                    align_v = this.CityName.align_v,
                    text_size = this.CityName.text_size,
                    text_style = this.CityName.text_style,
                    line_space = this.CityName.line_space,
                    char_space = this.CityName.char_space,
                    font = this.CityName.font,
                    padding = this.CityName.padding,
                    unit_type = this.CityName.unit_type,
                    unit_string = this.CityName.unit_string,
                    unit_end = this.CityName.unit_end,
                    centreHorizontally = this.CityName.centreHorizontally,
                    centreVertically = this.CityName.centreVertically,
                    alpha = this.CityName.alpha,

                    use_text_circle = this.CityName.use_text_circle,
                    radius = this.CityName.radius,
                    start_angle = this.CityName.start_angle,
                    end_angle = this.CityName.end_angle,
                    mode = this.CityName.mode,

                    position = this.CityName.position,
                    visible = this.CityName.visible,
                    show_level = this.CityName.show_level,
                    type = this.CityName.type,
                };
            }

            hmUI_widget_TEXT TimeDifference = null;
            if (this.TimeDifference != null)
            {
                TimeDifference = new hmUI_widget_TEXT
                {
                    x = this.TimeDifference.x,
                    y = this.TimeDifference.y,
                    w = this.TimeDifference.w,
                    h = this.TimeDifference.h,
                    color = this.TimeDifference.color,
                    color_2 = this.TimeDifference.color_2,
                    use_color_2 = this.TimeDifference.use_color_2,
                    align_h = this.TimeDifference.align_h,
                    align_v = this.TimeDifference.align_v,
                    text_size = this.TimeDifference.text_size,
                    text_style = this.TimeDifference.text_style,
                    line_space = this.TimeDifference.line_space,
                    char_space = this.TimeDifference.char_space,
                    font = this.TimeDifference.font,
                    padding = this.TimeDifference.padding,
                    unit_type = this.TimeDifference.unit_type,
                    unit_string = this.TimeDifference.unit_string,
                    unit_end = this.TimeDifference.unit_end,
                    centreHorizontally = this.TimeDifference.centreHorizontally,
                    centreVertically = this.TimeDifference.centreVertically,
                    alpha = this.TimeDifference.alpha,

                    use_text_circle = this.TimeDifference.use_text_circle,
                    radius = this.TimeDifference.radius,
                    start_angle = this.TimeDifference.start_angle,
                    end_angle = this.TimeDifference.end_angle,
                    mode = this.TimeDifference.mode,

                    position = this.TimeDifference.position,
                    visible = this.TimeDifference.visible,
                    show_level = this.TimeDifference.show_level,
                    type = this.TimeDifference.type,
                };
            }

            Button ButtonNext = null;
            if (this.ButtonNext != null)
            {
                ButtonNext = new Button
                {
                    x = this.ButtonNext.x,
                    y = this.ButtonNext.y,
                    w = this.ButtonNext.w,
                    h = this.ButtonNext.h,
                    text = this.ButtonNext.text,
                    color = this.ButtonNext.color,
                    text_size = this.ButtonNext.text_size,
                    press_src = this.ButtonNext.press_src,
                    normal_src = this.ButtonNext.normal_src,
                    press_color = this.ButtonNext.press_color,
                    normal_color = this.ButtonNext.normal_color,
                    radius = this.ButtonNext.radius,

                    position = this.ButtonNext.position,
                    visible = this.ButtonNext.visible,
                };
            }

            Button ButtonPrev = null;
            if (this.ButtonPrev != null)
            {
                ButtonPrev = new Button
                {
                    x = this.ButtonPrev.x,
                    y = this.ButtonPrev.y,
                    w = this.ButtonPrev.w,
                    h = this.ButtonPrev.h,
                    text = this.ButtonPrev.text,
                    color = this.ButtonPrev.color,
                    text_size = this.ButtonPrev.text_size,
                    press_src = this.ButtonPrev.press_src,
                    normal_src = this.ButtonPrev.normal_src,
                    press_color = this.ButtonPrev.press_color,
                    normal_color = this.ButtonPrev.normal_color,
                    radius = this.ButtonPrev.radius,

                    position = this.ButtonPrev.position,
                    visible = this.ButtonPrev.visible,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementWorldClock
            {
                elementName = this.elementName,
                visible = this.visible,

                Time = Time,
                TimeZone = TimeZone,
                CityName = CityName,
                TimeDifference = TimeDifference,
                ButtonNext = ButtonNext,
                ButtonPrev = ButtonPrev,
                Icon = Icon,
                HourPointer = ClonePointer(this.HourPointer),
                MinutePointer = ClonePointer(this.MinutePointer),
            };
        }
    }

    public class ElementEditablePointers
    {
        public string elementName = "ElementEditablePointers";

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        /// <summary>Выбраный набор стрелок</summary>
        public int selected_pointers = 0;

        /// <summary>Перечень наборов стрелок</summary>
        public List<PointersList> config { get; set; }

        /// <summary>Перечень картинок для предпросмотра стрелок</summary>
        //public List<string> PointersPreviewList { get; set; }

        /// <summary>Фон пояснительной даписи</summary>
        public string tips_bg { get; set; }

        /// <summary>Координаты пояснительной даписи</summary>
        public int tips_x { get; set; }

        /// <summary>Координаты пояснительной даписи</summary>
        public int tips_y { get; set; }

        /// <summary>Рамка выделения</summary>
        public string fg { get; set; }

        /// <summary>Отображать секунды в режиме АОД</summary>
        public bool AOD_show { get; set; } = false;

        /// <summary>Отображать в режиме редактирования</summary>
        public bool showEeditMode { get; set; } = false;

        /// <summary>Отображать в режиме редактирования</summary>
        public hmUI_widget_IMG cover { get; set; }
    }

    public class ElementDateDay : ICloneable
    {
        public string elementName = "DateDay";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_TEXT Day_Month_Font { get; set; }
        public hmUI_widget_TEXT Day_Month_Year_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_TEXT Day_Month_Font = null;
            if (this.Day_Month_Font != null)
            {
                Day_Month_Font = new hmUI_widget_TEXT
                {
                    x = this.Day_Month_Font.x,
                    y = this.Day_Month_Font.y,
                    w = this.Day_Month_Font.w,
                    h = this.Day_Month_Font.h,
                    color = this.Day_Month_Font.color,
                    color_2 = this.Day_Month_Font.color_2,
                    use_color_2 = this.Day_Month_Font.use_color_2,
                    align_h = this.Day_Month_Font.align_h,
                    align_v = this.Day_Month_Font.align_v,
                    text_size = this.Day_Month_Font.text_size,
                    text_style = this.Day_Month_Font.text_style,
                    line_space = this.Day_Month_Font.line_space,
                    char_space = this.Day_Month_Font.char_space,
                    font = this.Day_Month_Font.font,
                    padding = this.Day_Month_Font.padding,
                    unit_type = this.Day_Month_Font.unit_type,
                    unit_string = this.Day_Month_Font.unit_string,
                    unit_end = this.Day_Month_Font.unit_end,
                    centreHorizontally = this.Day_Month_Font.centreHorizontally,
                    centreVertically = this.Day_Month_Font.centreVertically,
                    alpha = this.Day_Month_Font.alpha,

                    use_text_circle = this.Day_Month_Font.use_text_circle,
                    radius = this.Day_Month_Font.radius,
                    start_angle = this.Day_Month_Font.start_angle,
                    end_angle = this.Day_Month_Font.end_angle,
                    mode = this.Day_Month_Font.mode,

                    position = this.Day_Month_Font.position,
                    visible = this.Day_Month_Font.visible,
                    show_level = this.Day_Month_Font.show_level,
                    type = this.Day_Month_Font.type,
                };
            }

            hmUI_widget_TEXT Day_Month_Year_Font = null;
            if (this.Day_Month_Year_Font != null)
            {
                Day_Month_Year_Font = new hmUI_widget_TEXT
                {
                    x = this.Day_Month_Year_Font.x,
                    y = this.Day_Month_Year_Font.y,
                    w = this.Day_Month_Year_Font.w,
                    h = this.Day_Month_Year_Font.h,
                    color = this.Day_Month_Year_Font.color,
                    color_2 = this.Day_Month_Year_Font.color_2,
                    use_color_2 = this.Day_Month_Year_Font.use_color_2,
                    align_h = this.Day_Month_Year_Font.align_h,
                    align_v = this.Day_Month_Year_Font.align_v,
                    text_size = this.Day_Month_Year_Font.text_size,
                    text_style = this.Day_Month_Year_Font.text_style,
                    line_space = this.Day_Month_Year_Font.line_space,
                    char_space = this.Day_Month_Year_Font.char_space,
                    font = this.Day_Month_Year_Font.font,
                    padding = this.Day_Month_Year_Font.padding,
                    unit_type = this.Day_Month_Year_Font.unit_type,
                    unit_string = this.Day_Month_Year_Font.unit_string,
                    unit_end = this.Day_Month_Year_Font.unit_end,
                    centreHorizontally = this.Day_Month_Year_Font.centreHorizontally,
                    centreVertically = this.Day_Month_Year_Font.centreVertically,
                    alpha = this.Day_Month_Year_Font.alpha,

                    use_text_circle = this.Day_Month_Year_Font.use_text_circle,
                    radius = this.Day_Month_Year_Font.radius,
                    start_angle = this.Day_Month_Year_Font.start_angle,
                    end_angle = this.Day_Month_Year_Font.end_angle,
                    mode = this.Day_Month_Year_Font.mode,

                    position = this.Day_Month_Year_Font.position,
                    visible = this.Day_Month_Year_Font.visible,
                    show_level = this.Day_Month_Year_Font.show_level,
                    type = this.Day_Month_Year_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            return new ElementDateDay
            {
                elementName = this.elementName,
                visible = this.visible,
                Pointer = Pointer,
                Number = Number,
                Number_Font = Number_Font,
                Day_Month_Font = Day_Month_Font,
                Day_Month_Year_Font = Day_Month_Year_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
            };
        }
    }

    public class ElementDateMonth : ICloneable
    {
        public string elementName = "DateMonth";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_TEXT Month_Font { get; set; }
        public hmUI_widget_TEXT Day_Month_Name_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_LEVEL Images { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_TEXT Month_Font = null;
            if (this.Month_Font != null)
            {
                Month_Font = new hmUI_widget_TEXT
                {
                    x = this.Month_Font.x,
                    y = this.Month_Font.y,
                    w = this.Month_Font.w,
                    h = this.Month_Font.h,
                    color = this.Month_Font.color,
                    color_2 = this.Month_Font.color_2,
                    use_color_2 = this.Month_Font.use_color_2,
                    align_h = this.Month_Font.align_h,
                    align_v = this.Month_Font.align_v,
                    text_size = this.Month_Font.text_size,
                    text_style = this.Month_Font.text_style,
                    line_space = this.Month_Font.line_space,
                    char_space = this.Month_Font.char_space,
                    font = this.Month_Font.font,
                    padding = this.Month_Font.padding,
                    unit_type = this.Month_Font.unit_type,
                    unit_string = this.Month_Font.unit_string,
                    unit_end = this.Month_Font.unit_end,
                    centreHorizontally = this.Month_Font.centreHorizontally,
                    centreVertically = this.Month_Font.centreVertically,
                    alpha = this.Month_Font.alpha,

                    use_text_circle = this.Month_Font.use_text_circle,
                    radius = this.Month_Font.radius,
                    start_angle = this.Month_Font.start_angle,
                    end_angle = this.Month_Font.end_angle,
                    mode = this.Month_Font.mode,

                    position = this.Month_Font.position,
                    visible = this.Month_Font.visible,
                    show_level = this.Month_Font.show_level,
                    type = this.Month_Font.type,
                };
            }

            hmUI_widget_TEXT Day_Month_Name_Font = null;
            if (this.Day_Month_Name_Font != null)
            {
                Day_Month_Name_Font = new hmUI_widget_TEXT
                {
                    x = this.Day_Month_Name_Font.x,
                    y = this.Day_Month_Name_Font.y,
                    w = this.Day_Month_Name_Font.w,
                    h = this.Day_Month_Name_Font.h,
                    color = this.Day_Month_Name_Font.color,
                    color_2 = this.Day_Month_Name_Font.color_2,
                    use_color_2 = this.Day_Month_Name_Font.use_color_2,
                    align_h = this.Day_Month_Name_Font.align_h,
                    align_v = this.Day_Month_Name_Font.align_v,
                    text_size = this.Day_Month_Name_Font.text_size,
                    text_style = this.Day_Month_Name_Font.text_style,
                    line_space = this.Day_Month_Name_Font.line_space,
                    char_space = this.Day_Month_Name_Font.char_space,
                    font = this.Day_Month_Name_Font.font,
                    padding = this.Day_Month_Name_Font.padding,
                    unit_type = this.Day_Month_Name_Font.unit_type,
                    unit_string = this.Day_Month_Name_Font.unit_string,
                    separator = this.Day_Month_Name_Font.separator,
                    unit_end = this.Day_Month_Name_Font.unit_end,
                    centreHorizontally = this.Day_Month_Name_Font.centreHorizontally,
                    centreVertically = this.Day_Month_Name_Font.centreVertically,
                    alpha = this.Day_Month_Name_Font.alpha,

                    use_text_circle = this.Day_Month_Name_Font.use_text_circle,
                    radius = this.Day_Month_Name_Font.radius,
                    start_angle = this.Day_Month_Name_Font.start_angle,
                    end_angle = this.Day_Month_Name_Font.end_angle,
                    mode = this.Day_Month_Name_Font.mode,

                    position = this.Day_Month_Name_Font.position,
                    visible = this.Day_Month_Name_Font.visible,
                    show_level = this.Day_Month_Name_Font.show_level,
                    type = this.Day_Month_Name_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            return new ElementDateMonth
            {
                elementName = this.elementName,
                visible = this.visible,
                Pointer = Pointer,
                Number = Number,
                Number_Font = Number_Font,
                Month_Font = Month_Font,
                Day_Month_Name_Font = Day_Month_Name_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Images = Images,
            };
        }
    }

    public class ElementDateYear : ICloneable
    {
        public string elementName = "DateYear";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementDateYear
            {
                elementName = this.elementName,
                visible = this.visible,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Icon = Icon,
            };
        }
    }

    public class ElementDateWeek : ICloneable
    {
        public string elementName = "DateWeek";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_TEXT DayOfWeek_Font { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_TEXT DayOfWeek_Font = null;
            if (this.DayOfWeek_Font != null)
            {
                DayOfWeek_Font = new hmUI_widget_TEXT
                {
                    x = this.DayOfWeek_Font.x,
                    y = this.DayOfWeek_Font.y,
                    w = this.DayOfWeek_Font.w,
                    h = this.DayOfWeek_Font.h,
                    color = this.DayOfWeek_Font.color,
                    color_2 = this.DayOfWeek_Font.color_2,
                    use_color_2 = this.DayOfWeek_Font.use_color_2,
                    align_h = this.DayOfWeek_Font.align_h,
                    align_v = this.DayOfWeek_Font.align_v,
                    text_size = this.DayOfWeek_Font.text_size,
                    text_style = this.DayOfWeek_Font.text_style,
                    line_space = this.DayOfWeek_Font.line_space,
                    char_space = this.DayOfWeek_Font.char_space,
                    font = this.DayOfWeek_Font.font,
                    padding = this.DayOfWeek_Font.padding,
                    unit_type = this.DayOfWeek_Font.unit_type,
                    unit_string = this.DayOfWeek_Font.unit_string,
                    unit_end = this.DayOfWeek_Font.unit_end,
                    centreHorizontally = this.DayOfWeek_Font.centreHorizontally,
                    centreVertically = this.DayOfWeek_Font.centreVertically,
                    alpha = this.DayOfWeek_Font.alpha,

                    use_text_circle = this.DayOfWeek_Font.use_text_circle,
                    radius = this.DayOfWeek_Font.radius,
                    start_angle = this.DayOfWeek_Font.start_angle,
                    end_angle = this.DayOfWeek_Font.end_angle,
                    mode = this.DayOfWeek_Font.mode,

                    position = this.DayOfWeek_Font.position,
                    visible = this.DayOfWeek_Font.visible,
                    show_level = this.DayOfWeek_Font.show_level,
                    type = this.DayOfWeek_Font.type,
                };
            }


            return new ElementDateWeek
            {
                elementName = this.elementName,
                visible = this.visible,
                Pointer = Pointer,
                Images = Images,
                DayOfWeek_Font = DayOfWeek_Font,
            };
        }
    }

    public class ElementStatuses : ICloneable
    {
        public string elementName = "ElementStatuses";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_STATUS Alarm { get; set; }
        public hmUI_widget_IMG_STATUS Bluetooth { get; set; }
        public hmUI_widget_IMG_STATUS DND { get; set; }
        public hmUI_widget_IMG_STATUS Lock { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_STATUS Alarm = null;
            if (this.Alarm != null)
            {
                Alarm = new hmUI_widget_IMG_STATUS
                {
                    x = this.Alarm.x,
                    y = this.Alarm.y,
                    src = this.Alarm.src,
                    alpha = this.Alarm.alpha,

                    position = this.Alarm.position,
                    visible = this.Alarm.visible,

                    show_level = this.Alarm.show_level,
                    type = this.Alarm.type,
                };
            }

            hmUI_widget_IMG_STATUS Bluetooth = null;
            if (this.Bluetooth != null)
            {
                Bluetooth = new hmUI_widget_IMG_STATUS
                {
                    x = this.Bluetooth.x,
                    y = this.Bluetooth.y,
                    src = this.Bluetooth.src,
                    alpha = this.Bluetooth.alpha,

                    position = this.Bluetooth.position,
                    visible = this.Bluetooth.visible,

                    show_level = this.Bluetooth.show_level,
                    type = this.Bluetooth.type,
                };
            }

            hmUI_widget_IMG_STATUS DND = null;
            if (this.DND != null)
            {
                DND = new hmUI_widget_IMG_STATUS
                {
                    x = this.DND.x,
                    y = this.DND.y,
                    src = this.DND.src,
                    alpha = this.DND.alpha,

                    position = this.DND.position,
                    visible = this.DND.visible,

                    show_level = this.DND.show_level,
                    type = this.DND.type,
                };
            }

            hmUI_widget_IMG_STATUS Lock = null;
            if (this.Lock != null)
            {
                Lock = new hmUI_widget_IMG_STATUS
                {
                    x = this.Lock.x,
                    y = this.Lock.y,
                    src = this.Lock.src,
                    alpha = this.Lock.alpha,

                    position = this.Lock.position,
                    visible = this.Lock.visible,

                    show_level = this.Lock.show_level,
                    type = this.Lock.type,
                };
            }

            return new ElementStatuses
            {
                elementName = this.elementName,
                visible = this.visible,

                Alarm = Alarm,
                Bluetooth = Bluetooth,
                DND = DND,
                Lock = Lock,
            };
        }
    }

    public class ElementShortcuts : ICloneable
    {
        public string elementName = "ElementShortcuts";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_CLICK Step { get; set; }
        public hmUI_widget_IMG_CLICK Cal { get; set; }
        public hmUI_widget_IMG_CLICK Heart { get; set; }
        public hmUI_widget_IMG_CLICK PAI { get; set; }
        public hmUI_widget_IMG_CLICK Battery { get; set; }
        public hmUI_widget_IMG_CLICK Sunrise { get; set; }
        public hmUI_widget_IMG_CLICK Moon { get; set; }
        public hmUI_widget_IMG_CLICK BodyTemp { get; set; }
        public hmUI_widget_IMG_CLICK Weather { get; set; }
        public hmUI_widget_IMG_CLICK Stand { get; set; }
        public hmUI_widget_IMG_CLICK SPO2 { get; set; }
        public hmUI_widget_IMG_CLICK Altimeter { get; set; }
        public hmUI_widget_IMG_CLICK Stress { get; set; }
        public hmUI_widget_IMG_CLICK Countdown { get; set; }
        public hmUI_widget_IMG_CLICK Stopwatch { get; set; }
        public hmUI_widget_IMG_CLICK Alarm { get; set; }
        public hmUI_widget_IMG_CLICK Sleep { get; set; }
        public hmUI_widget_IMG_CLICK Altitude { get; set; }
        public hmUI_widget_IMG_CLICK Readiness { get; set; }
        public hmUI_widget_IMG_CLICK OutdoorRunning { get; set; }
        public hmUI_widget_IMG_CLICK Walking { get; set; }
        public hmUI_widget_IMG_CLICK OutdoorCycling { get; set; }
        public hmUI_widget_IMG_CLICK FreeTraining { get; set; }
        public hmUI_widget_IMG_CLICK PoolSwimming { get; set; }
        public hmUI_widget_IMG_CLICK OpenWaterSwimming { get; set; }
        public hmUI_widget_IMG_CLICK TrainingLoad { get; set; }
        public hmUI_widget_IMG_CLICK VO2max { get; set; }
        public hmUI_widget_IMG_CLICK RecoveryTime { get; set; }
        public hmUI_widget_IMG_CLICK BreathTrain { get; set; }
        public hmUI_widget_IMG_CLICK FatBurning { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_CLICK Step = null;
            if (this.Step != null)
            {
                Step = new hmUI_widget_IMG_CLICK
                {
                    x = this.Step.x,
                    y = this.Step.y,
                    w = this.Step.w,
                    h = this.Step.h,
                    src = this.Step.src,

                    position = this.Step.position,
                    visible = this.Step.visible,

                    show_level = this.Step.show_level,
                    type = this.Step.type,
                };
            }

            hmUI_widget_IMG_CLICK Cal = null;
            if (this.Cal != null)
            {
                Cal = new hmUI_widget_IMG_CLICK
                {
                    x = this.Cal.x,
                    y = this.Cal.y,
                    w = this.Cal.w,
                    h = this.Cal.h,
                    src = this.Cal.src,

                    position = this.Cal.position,
                    visible = this.Cal.visible,

                    show_level = this.Cal.show_level,
                    type = this.Cal.type,
                };
            }

            hmUI_widget_IMG_CLICK Heart = null;
            if (this.Heart != null)
            {
                Heart = new hmUI_widget_IMG_CLICK
                {
                    x = this.Heart.x,
                    y = this.Heart.y,
                    w = this.Heart.w,
                    h = this.Heart.h,
                    src = this.Heart.src,

                    position = this.Heart.position,
                    visible = this.Heart.visible,

                    show_level = this.Heart.show_level,
                    type = this.Heart.type,
                };
            }

            hmUI_widget_IMG_CLICK PAI = null;
            if (this.PAI != null)
            {
                PAI = new hmUI_widget_IMG_CLICK
                {
                    x = this.PAI.x,
                    y = this.PAI.y,
                    w = this.PAI.w,
                    h = this.PAI.h,
                    src = this.PAI.src,

                    position = this.PAI.position,
                    visible = this.PAI.visible,

                    show_level = this.PAI.show_level,
                    type = this.PAI.type,
                };
            }

            hmUI_widget_IMG_CLICK Battery = null;
            if (this.Battery != null)
            {
                Battery = new hmUI_widget_IMG_CLICK
                {
                    x = this.Battery.x,
                    y = this.Battery.y,
                    w = this.Battery.w,
                    h = this.Battery.h,
                    src = this.Battery.src,

                    position = this.Battery.position,
                    visible = this.Battery.visible,

                    show_level = this.Battery.show_level,
                    type = this.Battery.type,
                };
            }

            hmUI_widget_IMG_CLICK Sunrise = null;
            if (this.Sunrise != null)
            {
                Sunrise = new hmUI_widget_IMG_CLICK
                {
                    x = this.Sunrise.x,
                    y = this.Sunrise.y,
                    w = this.Sunrise.w,
                    h = this.Sunrise.h,
                    src = this.Sunrise.src,

                    position = this.Sunrise.position,
                    visible = this.Sunrise.visible,

                    show_level = this.Sunrise.show_level,
                    type = this.Sunrise.type,
                };
            }

            hmUI_widget_IMG_CLICK Moon = null;
            if (this.Moon != null)
            {
                Moon = new hmUI_widget_IMG_CLICK
                {
                    x = this.Moon.x,
                    y = this.Moon.y,
                    w = this.Moon.w,
                    h = this.Moon.h,
                    src = this.Moon.src,

                    position = this.Moon.position,
                    visible = this.Moon.visible,

                    show_level = this.Moon.show_level,
                    type = this.Moon.type,
                };
            }

            hmUI_widget_IMG_CLICK BodyTemp = null;
            if (this.BodyTemp != null)
            {
                BodyTemp = new hmUI_widget_IMG_CLICK
                {
                    x = this.BodyTemp.x,
                    y = this.BodyTemp.y,
                    w = this.BodyTemp.w,
                    h = this.BodyTemp.h,
                    src = this.BodyTemp.src,

                    position = this.BodyTemp.position,
                    visible = this.BodyTemp.visible,

                    show_level = this.BodyTemp.show_level,
                    type = this.BodyTemp.type,
                };
            }

            hmUI_widget_IMG_CLICK Weather = null;
            if (this.Weather != null)
            {
                Weather = new hmUI_widget_IMG_CLICK
                {
                    x = this.Weather.x,
                    y = this.Weather.y,
                    w = this.Weather.w,
                    h = this.Weather.h,
                    src = this.Weather.src,

                    position = this.Weather.position,
                    visible = this.Weather.visible,

                    show_level = this.Weather.show_level,
                    type = this.Weather.type,
                };
            }

            hmUI_widget_IMG_CLICK Stand = null;
            if (this.Stand != null)
            {
                Stand = new hmUI_widget_IMG_CLICK
                {
                    x = this.Stand.x,
                    y = this.Stand.y,
                    w = this.Stand.w,
                    h = this.Stand.h,
                    src = this.Stand.src,

                    position = this.Stand.position,
                    visible = this.Stand.visible,

                    show_level = this.Stand.show_level,
                    type = this.Stand.type,
                };
            }

            hmUI_widget_IMG_CLICK SPO2 = null;
            if (this.SPO2 != null)
            {
                SPO2 = new hmUI_widget_IMG_CLICK
                {
                    x = this.SPO2.x,
                    y = this.SPO2.y,
                    w = this.SPO2.w,
                    h = this.SPO2.h,
                    src = this.SPO2.src,

                    position = this.SPO2.position,
                    visible = this.SPO2.visible,

                    show_level = this.SPO2.show_level,
                    type = this.SPO2.type,
                };
            }

            hmUI_widget_IMG_CLICK Altimeter = null;
            if (this.Altimeter != null)
            {
                Altimeter = new hmUI_widget_IMG_CLICK
                {
                    x = this.Altimeter.x,
                    y = this.Altimeter.y,
                    w = this.Altimeter.w,
                    h = this.Altimeter.h,
                    src = this.Altimeter.src,

                    position = this.Altimeter.position,
                    visible = this.Altimeter.visible,

                    show_level = this.Altimeter.show_level,
                    type = this.Altimeter.type,
                };
            }

            hmUI_widget_IMG_CLICK Stress = null;
            if (this.Stress != null)
            {
                Stress = new hmUI_widget_IMG_CLICK
                {
                    x = this.Stress.x,
                    y = this.Stress.y,
                    w = this.Stress.w,
                    h = this.Stress.h,
                    src = this.Stress.src,

                    position = this.Stress.position,
                    visible = this.Stress.visible,

                    show_level = this.Stress.show_level,
                    type = this.Stress.type,
                };
            }

            hmUI_widget_IMG_CLICK Countdown = null;
            if (this.Countdown != null)
            {
                Countdown = new hmUI_widget_IMG_CLICK
                {
                    x = this.Countdown.x,
                    y = this.Countdown.y,
                    w = this.Countdown.w,
                    h = this.Countdown.h,
                    src = this.Countdown.src,

                    position = this.Countdown.position,
                    visible = this.Countdown.visible,

                    show_level = this.Countdown.show_level,
                    type = this.Countdown.type,
                };
            }

            hmUI_widget_IMG_CLICK Stopwatch = null;
            if (this.Stopwatch != null)
            {
                Stopwatch = new hmUI_widget_IMG_CLICK
                {
                    x = this.Stopwatch.x,
                    y = this.Stopwatch.y,
                    w = this.Stopwatch.w,
                    h = this.Stopwatch.h,
                    src = this.Stopwatch.src,

                    position = this.Stopwatch.position,
                    visible = this.Stopwatch.visible,

                    show_level = this.Stopwatch.show_level,
                    type = this.Stopwatch.type,
                };
            }

            hmUI_widget_IMG_CLICK Alarm = null;
            if (this.Alarm != null)
            {
                Alarm = new hmUI_widget_IMG_CLICK
                {
                    x = this.Alarm.x,
                    y = this.Alarm.y,
                    w = this.Alarm.w,
                    h = this.Alarm.h,
                    src = this.Alarm.src,

                    position = this.Alarm.position,
                    visible = this.Alarm.visible,

                    show_level = this.Alarm.show_level,
                    type = this.Alarm.type,
                };
            }

            hmUI_widget_IMG_CLICK Sleep = null;
            if (this.Sleep != null)
            {
                Sleep = new hmUI_widget_IMG_CLICK
                {
                    x = this.Sleep.x,
                    y = this.Sleep.y,
                    w = this.Sleep.w,
                    h = this.Sleep.h,
                    src = this.Sleep.src,

                    position = this.Sleep.position,
                    visible = this.Sleep.visible,

                    show_level = this.Sleep.show_level,
                    type = this.Sleep.type,
                };
            }

            hmUI_widget_IMG_CLICK Altitude = null;
            if (this.Altitude != null)
            {
                Altitude = new hmUI_widget_IMG_CLICK
                {
                    x = this.Altitude.x,
                    y = this.Altitude.y,
                    w = this.Altitude.w,
                    h = this.Altitude.h,
                    src = this.Altitude.src,

                    position = this.Altitude.position,
                    visible = this.Altitude.visible,

                    show_level = this.Altitude.show_level,
                    type = this.Altitude.type,
                };
            }

            hmUI_widget_IMG_CLICK Readiness = null;
            if (this.Readiness != null)
            {
                Readiness = new hmUI_widget_IMG_CLICK
                {
                    x = this.Readiness.x,
                    y = this.Readiness.y,
                    w = this.Readiness.w,
                    h = this.Readiness.h,
                    src = this.Readiness.src,

                    position = this.Readiness.position,
                    visible = this.Readiness.visible,

                    show_level = this.Readiness.show_level,
                    type = this.Readiness.type,
                };
            }

            hmUI_widget_IMG_CLICK OutdoorRunning = null;
            if (this.OutdoorRunning != null)
            {
                OutdoorRunning = new hmUI_widget_IMG_CLICK
                {
                    x = this.OutdoorRunning.x,
                    y = this.OutdoorRunning.y,
                    w = this.OutdoorRunning.w,
                    h = this.OutdoorRunning.h,
                    src = this.OutdoorRunning.src,

                    position = this.OutdoorRunning.position,
                    visible = this.OutdoorRunning.visible,

                    show_level = this.OutdoorRunning.show_level,
                    type = this.OutdoorRunning.type,
                };
            }

            hmUI_widget_IMG_CLICK Walking = null;
            if (this.Walking != null)
            {
                Walking = new hmUI_widget_IMG_CLICK
                {
                    x = this.Walking.x,
                    y = this.Walking.y,
                    w = this.Walking.w,
                    h = this.Walking.h,
                    src = this.Walking.src,

                    position = this.Walking.position,
                    visible = this.Walking.visible,

                    show_level = this.Walking.show_level,
                    type = this.Walking.type,
                };
            }

            hmUI_widget_IMG_CLICK OutdoorCycling = null;
            if (this.OutdoorCycling != null)
            {
                OutdoorCycling = new hmUI_widget_IMG_CLICK
                {
                    x = this.OutdoorCycling.x,
                    y = this.OutdoorCycling.y,
                    w = this.OutdoorCycling.w,
                    h = this.OutdoorCycling.h,
                    src = this.OutdoorCycling.src,

                    position = this.OutdoorCycling.position,
                    visible = this.OutdoorCycling.visible,

                    show_level = this.OutdoorCycling.show_level,
                    type = this.OutdoorCycling.type,
                };
            }

            hmUI_widget_IMG_CLICK FreeTraining = null;
            if (this.FreeTraining != null)
            {
                FreeTraining = new hmUI_widget_IMG_CLICK
                {
                    x = this.FreeTraining.x,
                    y = this.FreeTraining.y,
                    w = this.FreeTraining.w,
                    h = this.FreeTraining.h,
                    src = this.FreeTraining.src,

                    position = this.FreeTraining.position,
                    visible = this.FreeTraining.visible,

                    show_level = this.FreeTraining.show_level,
                    type = this.FreeTraining.type,
                };
            }

            hmUI_widget_IMG_CLICK PoolSwimming = null;
            if (this.PoolSwimming != null)
            {
                PoolSwimming = new hmUI_widget_IMG_CLICK
                {
                    x = this.PoolSwimming.x,
                    y = this.PoolSwimming.y,
                    w = this.PoolSwimming.w,
                    h = this.PoolSwimming.h,
                    src = this.PoolSwimming.src,

                    position = this.PoolSwimming.position,
                    visible = this.PoolSwimming.visible,

                    show_level = this.PoolSwimming.show_level,
                    type = this.PoolSwimming.type,
                };
            }

            hmUI_widget_IMG_CLICK OpenWaterSwimming = null;
            if (this.OpenWaterSwimming != null)
            {
                OpenWaterSwimming = new hmUI_widget_IMG_CLICK
                {
                    x = this.OpenWaterSwimming.x,
                    y = this.OpenWaterSwimming.y,
                    w = this.OpenWaterSwimming.w,
                    h = this.OpenWaterSwimming.h,
                    src = this.OpenWaterSwimming.src,

                    position = this.OpenWaterSwimming.position,
                    visible = this.OpenWaterSwimming.visible,

                    show_level = this.OpenWaterSwimming.show_level,
                    type = this.OpenWaterSwimming.type,
                };
            }

            hmUI_widget_IMG_CLICK TrainingLoad = null;
            if (this.TrainingLoad != null)
            {
                TrainingLoad = new hmUI_widget_IMG_CLICK
                {
                    x = this.TrainingLoad.x,
                    y = this.TrainingLoad.y,
                    w = this.TrainingLoad.w,
                    h = this.TrainingLoad.h,
                    src = this.TrainingLoad.src,

                    position = this.TrainingLoad.position,
                    visible = this.TrainingLoad.visible,

                    show_level = this.TrainingLoad.show_level,
                    type = this.TrainingLoad.type,
                };
            }

            hmUI_widget_IMG_CLICK VO2max = null;
            if (this.VO2max != null)
            {
                VO2max = new hmUI_widget_IMG_CLICK
                {
                    x = this.VO2max.x,
                    y = this.VO2max.y,
                    w = this.VO2max.w,
                    h = this.VO2max.h,
                    src = this.VO2max.src,

                    position = this.VO2max.position,
                    visible = this.VO2max.visible,

                    show_level = this.VO2max.show_level,
                    type = this.VO2max.type,
                };
            }

            hmUI_widget_IMG_CLICK RecoveryTime = null;
            if (this.RecoveryTime != null)
            {
                RecoveryTime = new hmUI_widget_IMG_CLICK
                {
                    x = this.RecoveryTime.x,
                    y = this.RecoveryTime.y,
                    w = this.RecoveryTime.w,
                    h = this.RecoveryTime.h,
                    src = this.RecoveryTime.src,

                    position = this.RecoveryTime.position,
                    visible = this.RecoveryTime.visible,

                    show_level = this.RecoveryTime.show_level,
                    type = this.RecoveryTime.type,
                };
            }

            hmUI_widget_IMG_CLICK BreathTrain = null;
            if (this.BreathTrain != null)
            {
                BreathTrain = new hmUI_widget_IMG_CLICK
                {
                    x = this.BreathTrain.x,
                    y = this.BreathTrain.y,
                    w = this.BreathTrain.w,
                    h = this.BreathTrain.h,
                    src = this.BreathTrain.src,

                    position = this.BreathTrain.position,
                    visible = this.BreathTrain.visible,

                    show_level = this.BreathTrain.show_level,
                    type = this.BreathTrain.type,
                };
            }

            hmUI_widget_IMG_CLICK FatBurning = null;
            if (this.FatBurning != null)
            {
                FatBurning = new hmUI_widget_IMG_CLICK
                {
                    x = this.FatBurning.x,
                    y = this.FatBurning.y,
                    w = this.FatBurning.w,
                    h = this.FatBurning.h,
                    src = this.FatBurning.src,

                    position = this.FatBurning.position,
                    visible = this.FatBurning.visible,

                    show_level = this.FatBurning.show_level,
                    type = this.FatBurning.type,
                };
            }

            return new ElementShortcuts
            {
                elementName = this.elementName,
                visible = this.visible,

                Step = Step,
                Heart = Heart,
                Cal = Cal,
                PAI = PAI,
                Battery = Battery,
                Sunrise = Sunrise,
                Moon = Moon,
                BodyTemp = BodyTemp,
                Weather = Weather,
                Stand = Stand,
                SPO2 = SPO2,
                Altimeter = Altimeter,
                Stress = Stress,
                Countdown = Countdown,
                Stopwatch = Stopwatch,
                Alarm = Alarm,
                Sleep = Sleep,
                Altitude = Altitude,
                Readiness = Readiness,
                OutdoorRunning = OutdoorRunning,
                Walking = Walking,
                OutdoorCycling = OutdoorCycling,
                FreeTraining = FreeTraining,
                PoolSwimming = PoolSwimming,
                OpenWaterSwimming = OpenWaterSwimming,
                TrainingLoad = TrainingLoad,
                VO2max = VO2max,
                RecoveryTime = RecoveryTime,
                BreathTrain = BreathTrain,
                FatBurning = FatBurning,
            };
        }
    }



    public class ElementSteps : ICloneable
    {
        public string elementName = "ElementSteps";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        public Text_Circle Text_circle_Target { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    invalid_image = this.Number_Target.invalid_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation_Target = null;
            if (this.Text_rotation_Target != null)
            {
                Text_rotation_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation_Target.imageX,
                    imageY = this.Text_rotation_Target.imageY,
                    space = this.Text_rotation_Target.space,
                    angle = this.Text_rotation_Target.angle,
                    zero = this.Text_rotation_Target.zero,
                    align = this.Text_rotation_Target.align,
                    img_First = this.Text_rotation_Target.img_First,
                    unit = this.Text_rotation_Target.unit,
                    imperial_unit = this.Text_rotation_Target.imperial_unit,
                    icon = this.Text_rotation_Target.icon,
                    iconPosX = this.Text_rotation_Target.iconPosX,
                    iconPosY = this.Text_rotation_Target.iconPosY,
                    negative_image = this.Text_rotation_Target.negative_image,
                    invalid_image = this.Text_rotation_Target.invalid_image,
                    dot_image = this.Text_rotation_Target.dot_image,
                    unit_in_alignment = this.Text_rotation_Target.unit_in_alignment,
                    alpha = this.Text_rotation_Target.alpha,
                    icon_alpha = this.Text_rotation_Target.icon_alpha,

                    position = this.Text_rotation_Target.position,
                    visible = this.Text_rotation_Target.visible,
                    show_level = this.Text_rotation_Target.show_level,
                    type = this.Text_rotation_Target.type,
                };
            }

            Text_Circle Text_circle_Target = null;
            if (this.Text_circle_Target != null)
            {
                Text_circle_Target = new Text_Circle
                {
                    circle_center_X = this.Text_circle_Target.circle_center_X,
                    circle_center_Y = this.Text_circle_Target.circle_center_Y,
                    radius = this.Text_circle_Target.radius,
                    angle = this.Text_circle_Target.angle,
                    char_space_angle = this.Text_circle_Target.char_space_angle,
                    zero = this.Text_circle_Target.zero,
                    img_First = this.Text_circle_Target.img_First,
                    unit = this.Text_circle_Target.unit,
                    imperial_unit = this.Text_circle_Target.imperial_unit,
                    dot_image = this.Text_circle_Target.dot_image,
                    error_image = this.Text_circle_Target.error_image,
                    vertical_alignment = this.Text_circle_Target.vertical_alignment,
                    horizontal_alignment = this.Text_circle_Target.horizontal_alignment,
                    reverse_direction = this.Text_circle_Target.reverse_direction,
                    unit_in_alignment = this.Text_circle_Target.unit_in_alignment,

                    position = this.Text_circle_Target.position,
                    visible = this.Text_circle_Target.visible,
                    show_level = this.Text_circle_Target.show_level,
                    type = this.Text_circle_Target.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementSteps
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Text_rotation_Target = Text_rotation_Target,
                Text_circle_Target = Text_circle_Target,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementBattery : ICloneable
    {
        public string elementName = "ElementBattery";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementBattery
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementCalories : ICloneable
    {
        public string elementName = "ElementCalories";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        public Text_Circle Text_circle_Target { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    invalid_image = this.Number_Target.invalid_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation_Target = null;
            if (this.Text_rotation_Target != null)
            {
                Text_rotation_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation_Target.imageX,
                    imageY = this.Text_rotation_Target.imageY,
                    space = this.Text_rotation_Target.space,
                    angle = this.Text_rotation_Target.angle,
                    zero = this.Text_rotation_Target.zero,
                    align = this.Text_rotation_Target.align,
                    img_First = this.Text_rotation_Target.img_First,
                    unit = this.Text_rotation_Target.unit,
                    imperial_unit = this.Text_rotation_Target.imperial_unit,
                    icon = this.Text_rotation_Target.icon,
                    iconPosX = this.Text_rotation_Target.iconPosX,
                    iconPosY = this.Text_rotation_Target.iconPosY,
                    negative_image = this.Text_rotation_Target.negative_image,
                    invalid_image = this.Text_rotation_Target.invalid_image,
                    dot_image = this.Text_rotation_Target.dot_image,
                    unit_in_alignment = this.Text_rotation_Target.unit_in_alignment,
                    alpha = this.Text_rotation_Target.alpha,
                    icon_alpha = this.Text_rotation_Target.icon_alpha,

                    position = this.Text_rotation_Target.position,
                    visible = this.Text_rotation_Target.visible,
                    show_level = this.Text_rotation_Target.show_level,
                    type = this.Text_rotation_Target.type,
                };
            }

            Text_Circle Text_circle_Target = null;
            if (this.Text_circle_Target != null)
            {
                Text_circle_Target = new Text_Circle
                {
                    circle_center_X = this.Text_circle_Target.circle_center_X,
                    circle_center_Y = this.Text_circle_Target.circle_center_Y,
                    radius = this.Text_circle_Target.radius,
                    angle = this.Text_circle_Target.angle,
                    char_space_angle = this.Text_circle_Target.char_space_angle,
                    zero = this.Text_circle_Target.zero,
                    img_First = this.Text_circle_Target.img_First,
                    unit = this.Text_circle_Target.unit,
                    imperial_unit = this.Text_circle_Target.imperial_unit,
                    dot_image = this.Text_circle_Target.dot_image,
                    error_image = this.Text_circle_Target.error_image,
                    vertical_alignment = this.Text_circle_Target.vertical_alignment,
                    horizontal_alignment = this.Text_circle_Target.horizontal_alignment,
                    reverse_direction = this.Text_circle_Target.reverse_direction,
                    unit_in_alignment = this.Text_circle_Target.unit_in_alignment,

                    position = this.Text_circle_Target.position,
                    visible = this.Text_circle_Target.visible,
                    show_level = this.Text_circle_Target.show_level,
                    type = this.Text_circle_Target.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementCalories
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Text_rotation_Target = Text_rotation_Target,
                Text_circle_Target = Text_circle_Target,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    /// <summary>Пульс в редактируемых зонах, в старых проектах и при чтении JS. На экранах циферблата заменяется на ElementHeart_v2</summary>
    public class ElementHeart : ICloneable
    {
        public string elementName = "ElementHeart";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        /// <summary>Максимальный пульс за сегодня (картинками)</summary>
        public hmUI_widget_IMG_NUMBER Number_Max { get; set; }
        /// <summary>Максимальный пульс за сегодня (шрифтом)</summary>
        public hmUI_widget_TEXT Number_Max_Font { get; set; }
        /// <summary>Минимальный пульс за сегодня (картинками)</summary>
        public hmUI_widget_IMG_NUMBER Number_Min { get; set; }
        /// <summary>Минимальный пульс за сегодня (шрифтом)</summary>
        public hmUI_widget_TEXT Number_Min_Font { get; set; }

        /// <summary>Среднее между максимальным и минимальным пульсом за сегодня</summary>
        public hmUI_widget_IMG_NUMBER Number_Avg { get; set; }
        /// <summary>Среднее между максимальным и минимальным пульсом за сегодня (шрифтом)</summary>
        public hmUI_widget_TEXT Number_Avg_Font { get; set; }

        // Максимальный, минимальный и средний пульс под углом и по кругу
        public hmUI_widget_IMG_NUMBER Text_rotation_Max { get; set; }
        public Text_Circle Text_circle_Max { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Min { get; set; }
        public Text_Circle Text_circle_Min { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Avg { get; set; }
        public Text_Circle Text_circle_Avg { get; set; }

        /// <summary>График пульса за сегодня</summary>
        public PolylineChartSettings Chart_Today { get; set; }

        /// <summary>Количество заданных параметров под углом и по кругу для максимума, минимума и среднего</summary>
        public int StatisticTextCount()
        {
            return new object[] { Text_rotation_Max, Text_circle_Max, Text_rotation_Min, Text_circle_Min, Text_rotation_Avg, Text_circle_Avg }
                .Count(text => text != null);
        }

        internal static hmUI_widget_IMG_NUMBER CloneNumber(hmUI_widget_IMG_NUMBER source)
        {
            if (source == null) return null;
            return new hmUI_widget_IMG_NUMBER
            {
                imageX = source.imageX,
                imageY = source.imageY,
                space = source.space,
                angle = source.angle,
                zero = source.zero,
                align = source.align,
                img_First = source.img_First,
                unit = source.unit,
                unit_in_alignment = source.unit_in_alignment,
                imperial_unit = source.imperial_unit,
                icon = source.icon,
                iconPosX = source.iconPosX,
                iconPosY = source.iconPosY,
                negative_image = source.negative_image,
                invalid_image = source.invalid_image,
                dot_image = source.dot_image,
                follow = source.follow,
                alpha = source.alpha,
                icon_alpha = source.icon_alpha,

                position = source.position,
                visible = source.visible,
                show_level = source.show_level,
                type = source.type,
            };
        }

        internal static Text_Circle CloneTextCircle(Text_Circle source)
        {
            if (source == null) return null;
            return new Text_Circle
            {
                circle_center_X = source.circle_center_X,
                circle_center_Y = source.circle_center_Y,
                radius = source.radius,
                angle = source.angle,
                char_space_angle = source.char_space_angle,
                zero = source.zero,
                img_First = source.img_First,
                unit = source.unit,
                imperial_unit = source.imperial_unit,
                dot_image = source.dot_image,
                error_image = source.error_image,
                separator_image = source.separator_image,
                vertical_alignment = source.vertical_alignment,
                horizontal_alignment = source.horizontal_alignment,
                reverse_direction = source.reverse_direction,
                unit_in_alignment = source.unit_in_alignment,

                position = source.position,
                visible = source.visible,
                show_level = source.show_level,
                type = source.type,
            };
        }

        internal static hmUI_widget_TEXT CloneText(hmUI_widget_TEXT source)
        {
            if (source == null) return null;
            return new hmUI_widget_TEXT
            {
                x = source.x,
                y = source.y,
                w = source.w,
                h = source.h,
                color = source.color,
                color_2 = source.color_2,
                use_color_2 = source.use_color_2,
                align_h = source.align_h,
                align_v = source.align_v,
                text_size = source.text_size,
                text_style = source.text_style,
                line_space = source.line_space,
                char_space = source.char_space,
                font = source.font,
                padding = source.padding,
                unit_type = source.unit_type,
                unit_string = source.unit_string,
                unit_end = source.unit_end,
                centreHorizontally = source.centreHorizontally,
                centreVertically = source.centreVertically,
                alpha = source.alpha,

                use_text_circle = source.use_text_circle,
                radius = source.radius,
                start_angle = source.start_angle,
                end_angle = source.end_angle,
                mode = source.mode,

                position = source.position,
                visible = source.visible,
                show_level = source.show_level,
                type = source.type,
            };
        }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementHeart
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
                Number_Max = CloneNumber(this.Number_Max),
                Number_Max_Font = CloneText(this.Number_Max_Font),
                Number_Min = CloneNumber(this.Number_Min),
                Number_Min_Font = CloneText(this.Number_Min_Font),
                Number_Avg = CloneNumber(this.Number_Avg),
                Number_Avg_Font = CloneText(this.Number_Avg_Font),
                Text_rotation_Max = CloneNumber(this.Text_rotation_Max),
                Text_circle_Max = CloneTextCircle(this.Text_circle_Max),
                Text_rotation_Min = CloneNumber(this.Text_rotation_Min),
                Text_circle_Min = CloneTextCircle(this.Text_circle_Min),
                Text_rotation_Avg = CloneNumber(this.Text_rotation_Avg),
                Text_circle_Avg = CloneTextCircle(this.Text_circle_Avg),
                Chart_Today = (PolylineChartSettings)this.Chart_Today?.Clone(),
            };
        }
    }

    public class ElementHeart_v2 : ICloneable
    {
        public string elementName = "ElementHeart_v2";

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        /// <summary>Максимальный пульс за сегодня</summary>
        public HeartGroup Group_Max { get; set; }

        /// <summary>Среднее между максимальным и минимальным пульсом за сегодня</summary>
        public HeartGroup Group_Avg { get; set; }

        /// <summary>Минимальный пульс за сегодня</summary>
        public HeartGroup Group_Min { get; set; }

        /// <summary>График пульса за сегодня</summary>
        public PolylineChartSettings Chart_Today { get; set; }

        /// <summary>Названия групп сверху вниз без начала Group_</summary>
        public static readonly string[] GroupNames = { "Max", "Avg", "Min" };

        /// <summary>Возвращает группу по названию из GroupNames</summary>
        public HeartGroup GetGroup(string name)
        {
            return (HeartGroup)GetType().GetProperty("Group_" + name).GetValue(this);
        }

        /// <summary>Задает группу по названию из GroupNames</summary>
        public void SetGroup(string name, HeartGroup value)
        {
            GetType().GetProperty("Group_" + name).SetValue(this, value);
        }

        public object Clone()
        {
            // все параметры, кроме групп, копирует старый класс
            ElementHeart heart = (ElementHeart)new ElementHeart
            {
                Images = this.Images,
                Segments = this.Segments,
                Number = this.Number,
                Number_Font = this.Number_Font,
                Text_rotation = this.Text_rotation,
                Text_circle = this.Text_circle,
                Pointer = this.Pointer,
                Circle_Scale = this.Circle_Scale,
                Linear_Scale = this.Linear_Scale,
                Icon = this.Icon,
                Chart_Today = this.Chart_Today,
            }.Clone();

            return new ElementHeart_v2
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = heart.Images,
                Segments = heart.Segments,
                Number = heart.Number,
                Number_Font = heart.Number_Font,
                Text_rotation = heart.Text_rotation,
                Text_circle = heart.Text_circle,
                Pointer = heart.Pointer,
                Circle_Scale = heart.Circle_Scale,
                Linear_Scale = heart.Linear_Scale,
                Icon = heart.Icon,
                Chart_Today = heart.Chart_Today,
                Group_Max = (HeartGroup)this.Group_Max?.Clone(),
                Group_Avg = (HeartGroup)this.Group_Avg?.Clone(),
                Group_Min = (HeartGroup)this.Group_Min?.Clone(),
            };
        }
    }

    /// <summary>Максимальный, средний или минимальный пульс. Порядок внутри группы не меняется, положение задается для всей группы</summary>
    public class HeartGroup : ICloneable
    {
        /// <summary>Позиция в наборе элементов</summary>
        public int position = -1;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }

        public object Clone()
        {
            return new HeartGroup
            {
                position = this.position,

                Number = ElementHeart.CloneNumber(this.Number),
                Number_Font = ElementHeart.CloneText(this.Number_Font),
                Text_rotation = ElementHeart.CloneNumber(this.Text_rotation),
                Text_circle = ElementHeart.CloneTextCircle(this.Text_circle),
            };
        }
    }

    /// <summary>Максимальное, минимальное и среднее значения давления или высоты. Порядок внутри группы не меняется, положение задается для всей группы</summary>
    public class StatisticsGroup : ICloneable
    {
        /// <summary>Позиция в наборе элементов</summary>
        public int position = -1;

        public hmUI_widget_IMG_NUMBER Number_Max { get; set; }
        public hmUI_widget_TEXT Number_Max_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Min { get; set; }
        public hmUI_widget_TEXT Number_Min_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Avg { get; set; }
        public hmUI_widget_TEXT Number_Avg_Font { get; set; }

        // Давление в мм рт.ст, есть только в группе давления (Number_... - давление в гПа)
        public hmUI_widget_IMG_NUMBER Pressure_Max { get; set; }
        public hmUI_widget_TEXT Pressure_Max_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Pressure_Min { get; set; }
        public hmUI_widget_TEXT Pressure_Min_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Pressure_Avg { get; set; }
        public hmUI_widget_TEXT Pressure_Avg_Font { get; set; }

        /// <summary>Названия параметров группы сверху вниз. У каждого есть такой же параметр шрифтом (с окончанием _Font)</summary>
        public static readonly string[] Names = { "Number_Max", "Number_Min", "Number_Avg" };

        /// <summary>Возвращает параметр по названию</summary>
        public hmUI_widget_IMG_NUMBER GetNumber(string name)
        {
            return (hmUI_widget_IMG_NUMBER)GetType().GetProperty(name).GetValue(this);
        }

        /// <summary>Возвращает параметр, который отображается шрифтом</summary>
        /// <param name="name">Название без окончания _Font</param>
        public hmUI_widget_TEXT GetFont(string name)
        {
            return (hmUI_widget_TEXT)GetType().GetProperty(name + "_Font").GetValue(this);
        }

        /// <summary>Задает параметр по названию</summary>
        public void SetNumber(string name, hmUI_widget_IMG_NUMBER value)
        {
            GetType().GetProperty(name).SetValue(this, value);
        }

        /// <summary>Задает параметр, который отображается шрифтом</summary>
        /// <param name="name">Название без окончания _Font</param>
        public void SetFont(string name, hmUI_widget_TEXT value)
        {
            GetType().GetProperty(name + "_Font").SetValue(this, value);
        }

        public object Clone()
        {
            return new StatisticsGroup
            {
                position = this.position,

                Number_Max = ElementHeart.CloneNumber(this.Number_Max),
                Number_Max_Font = ElementHeart.CloneText(this.Number_Max_Font),
                Number_Min = ElementHeart.CloneNumber(this.Number_Min),
                Number_Min_Font = ElementHeart.CloneText(this.Number_Min_Font),
                Number_Avg = ElementHeart.CloneNumber(this.Number_Avg),
                Number_Avg_Font = ElementHeart.CloneText(this.Number_Avg_Font),

                Pressure_Max = ElementHeart.CloneNumber(this.Pressure_Max),
                Pressure_Max_Font = ElementHeart.CloneText(this.Pressure_Max_Font),
                Pressure_Min = ElementHeart.CloneNumber(this.Pressure_Min),
                Pressure_Min_Font = ElementHeart.CloneText(this.Pressure_Min_Font),
                Pressure_Avg = ElementHeart.CloneNumber(this.Pressure_Avg),
                Pressure_Avg_Font = ElementHeart.CloneText(this.Pressure_Avg_Font),
            };
        }
    }

    public class ElementPAI : ICloneable
    {
        public string elementName = "ElementPAI";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        //public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        public Text_Circle Text_circle_Target { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation_Target = null;
            if (this.Text_rotation_Target != null)
            {
                Text_rotation_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation_Target.imageX,
                    imageY = this.Text_rotation_Target.imageY,
                    space = this.Text_rotation_Target.space,
                    angle = this.Text_rotation_Target.angle,
                    zero = this.Text_rotation_Target.zero,
                    align = this.Text_rotation_Target.align,
                    img_First = this.Text_rotation_Target.img_First,
                    unit = this.Text_rotation_Target.unit,
                    imperial_unit = this.Text_rotation_Target.imperial_unit,
                    icon = this.Text_rotation_Target.icon,
                    iconPosX = this.Text_rotation_Target.iconPosX,
                    iconPosY = this.Text_rotation_Target.iconPosY,
                    negative_image = this.Text_rotation_Target.negative_image,
                    invalid_image = this.Text_rotation_Target.invalid_image,
                    dot_image = this.Text_rotation_Target.dot_image,
                    unit_in_alignment = this.Text_rotation_Target.unit_in_alignment,
                    alpha = this.Text_rotation_Target.alpha,
                    icon_alpha = this.Text_rotation_Target.icon_alpha,

                    position = this.Text_rotation_Target.position,
                    visible = this.Text_rotation_Target.visible,
                    show_level = this.Text_rotation_Target.show_level,
                    type = this.Text_rotation_Target.type,
                };
            }

            Text_Circle Text_circle_Target = null;
            if (this.Text_circle_Target != null)
            {
                Text_circle_Target = new Text_Circle
                {
                    circle_center_X = this.Text_circle_Target.circle_center_X,
                    circle_center_Y = this.Text_circle_Target.circle_center_Y,
                    radius = this.Text_circle_Target.radius,
                    angle = this.Text_circle_Target.angle,
                    char_space_angle = this.Text_circle_Target.char_space_angle,
                    zero = this.Text_circle_Target.zero,
                    img_First = this.Text_circle_Target.img_First,
                    unit = this.Text_circle_Target.unit,
                    imperial_unit = this.Text_circle_Target.imperial_unit,
                    dot_image = this.Text_circle_Target.dot_image,
                    error_image = this.Text_circle_Target.error_image,
                    vertical_alignment = this.Text_circle_Target.vertical_alignment,
                    horizontal_alignment = this.Text_circle_Target.horizontal_alignment,
                    reverse_direction = this.Text_circle_Target.reverse_direction,
                    unit_in_alignment = this.Text_circle_Target.unit_in_alignment,

                    position = this.Text_circle_Target.position,
                    visible = this.Text_circle_Target.visible,
                    show_level = this.Text_circle_Target.show_level,
                    type = this.Text_circle_Target.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementPAI
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                //Number_Font = Number_Font,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Text_rotation_Target = Text_rotation_Target,
                Text_circle_Target = Text_circle_Target,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementDistance : ICloneable
    {
        public string elementName = "ElementDistance";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    //image_width = this.Text_circle.image_width,
                    //image_height = this.Text_circle.image_height,
                    unit = this.Text_circle.unit,
                    //unit_width = this.Text_circle.unit_width,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    //dot_image_width = this.Text_circle.dot_image_width,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementDistance
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Icon = Icon,
            };
        }
    }

    public class ElementStand : ICloneable
    {
        public string elementName = "ElementStand";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public Text_Circle Text_circle_Target { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    invalid_image = this.Number_Target.invalid_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation_Target = null;
            if (this.Text_rotation_Target != null)
            {
                Text_rotation_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation_Target.imageX,
                    imageY = this.Text_rotation_Target.imageY,
                    space = this.Text_rotation_Target.space,
                    angle = this.Text_rotation_Target.angle,
                    zero = this.Text_rotation_Target.zero,
                    align = this.Text_rotation_Target.align,
                    img_First = this.Text_rotation_Target.img_First,
                    unit = this.Text_rotation_Target.unit,
                    imperial_unit = this.Text_rotation_Target.imperial_unit,
                    icon = this.Text_rotation_Target.icon,
                    iconPosX = this.Text_rotation_Target.iconPosX,
                    iconPosY = this.Text_rotation_Target.iconPosY,
                    negative_image = this.Text_rotation_Target.negative_image,
                    invalid_image = this.Text_rotation_Target.invalid_image,
                    dot_image = this.Text_rotation_Target.dot_image,
                    unit_in_alignment = this.Text_rotation_Target.unit_in_alignment,
                    alpha = this.Text_rotation_Target.alpha,
                    icon_alpha = this.Text_rotation_Target.icon_alpha,

                    position = this.Text_rotation_Target.position,
                    visible = this.Text_rotation_Target.visible,
                    show_level = this.Text_rotation_Target.show_level,
                    type = this.Text_rotation_Target.type,
                };
            }

            Text_Circle Text_circle_Target = null;
            if (this.Text_circle_Target != null)
            {
                Text_circle_Target = new Text_Circle
                {
                    circle_center_X = this.Text_circle_Target.circle_center_X,
                    circle_center_Y = this.Text_circle_Target.circle_center_Y,
                    radius = this.Text_circle_Target.radius,
                    angle = this.Text_circle_Target.angle,
                    char_space_angle = this.Text_circle_Target.char_space_angle,
                    zero = this.Text_circle_Target.zero,
                    img_First = this.Text_circle_Target.img_First,
                    unit = this.Text_circle_Target.unit,
                    imperial_unit = this.Text_circle_Target.imperial_unit,
                    dot_image = this.Text_circle_Target.dot_image,
                    error_image = this.Text_circle_Target.error_image,
                    vertical_alignment = this.Text_circle_Target.vertical_alignment,
                    horizontal_alignment = this.Text_circle_Target.horizontal_alignment,
                    reverse_direction = this.Text_circle_Target.reverse_direction,
                    unit_in_alignment = this.Text_circle_Target.unit_in_alignment,

                    position = this.Text_circle_Target.position,
                    visible = this.Text_circle_Target.visible,
                    show_level = this.Text_circle_Target.show_level,
                    type = this.Text_circle_Target.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementStand
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Text_rotation_Target = Text_rotation_Target,
                Text_circle_Target = Text_circle_Target,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementActivity : ICloneable
    {
        public string elementName = "ElementActivity";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        /// <summary>Отображать элемент как калории</summary>
        public bool showCalories = false;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,


                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    invalid_image = this.Number_Target.invalid_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementActivity
            {
                elementName = this.elementName,
                visible = this.visible,
                showCalories = this.showCalories,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementSpO2 : ICloneable
    {
        public string elementName = "ElementSpO2";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementSpO2
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Icon = Icon,
            };
        }
    }

    public class ElementStress : ICloneable
    {
        public string elementName = "ElementStress";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementStress
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Icon = Icon,
            };
        }
    }

    public class ElementFatBurning : ICloneable
    {
        public string elementName = "ElementFatBurning";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        public Text_Circle Text_circle_Target { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    invalid_image = this.Number_Target.invalid_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation_Target = null;
            if (this.Text_rotation_Target != null)
            {
                Text_rotation_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation_Target.imageX,
                    imageY = this.Text_rotation_Target.imageY,
                    space = this.Text_rotation_Target.space,
                    angle = this.Text_rotation_Target.angle,
                    zero = this.Text_rotation_Target.zero,
                    align = this.Text_rotation_Target.align,
                    img_First = this.Text_rotation_Target.img_First,
                    unit = this.Text_rotation_Target.unit,
                    imperial_unit = this.Text_rotation_Target.imperial_unit,
                    icon = this.Text_rotation_Target.icon,
                    iconPosX = this.Text_rotation_Target.iconPosX,
                    iconPosY = this.Text_rotation_Target.iconPosY,
                    negative_image = this.Text_rotation_Target.negative_image,
                    invalid_image = this.Text_rotation_Target.invalid_image,
                    dot_image = this.Text_rotation_Target.dot_image,
                    unit_in_alignment = this.Text_rotation_Target.unit_in_alignment,
                    alpha = this.Text_rotation_Target.alpha,
                    icon_alpha = this.Text_rotation_Target.icon_alpha,

                    position = this.Text_rotation_Target.position,
                    visible = this.Text_rotation_Target.visible,
                    show_level = this.Text_rotation_Target.show_level,
                    type = this.Text_rotation_Target.type,
                };
            }

            Text_Circle Text_circle_Target = null;
            if (this.Text_circle_Target != null)
            {
                Text_circle_Target = new Text_Circle
                {
                    circle_center_X = this.Text_circle_Target.circle_center_X,
                    circle_center_Y = this.Text_circle_Target.circle_center_Y,
                    radius = this.Text_circle_Target.radius,
                    angle = this.Text_circle_Target.angle,
                    char_space_angle = this.Text_circle_Target.char_space_angle,
                    zero = this.Text_circle_Target.zero,
                    img_First = this.Text_circle_Target.img_First,
                    unit = this.Text_circle_Target.unit,
                    imperial_unit = this.Text_circle_Target.imperial_unit,
                    dot_image = this.Text_circle_Target.dot_image,
                    error_image = this.Text_circle_Target.error_image,
                    vertical_alignment = this.Text_circle_Target.vertical_alignment,
                    horizontal_alignment = this.Text_circle_Target.horizontal_alignment,
                    reverse_direction = this.Text_circle_Target.reverse_direction,
                    unit_in_alignment = this.Text_circle_Target.unit_in_alignment,

                    position = this.Text_circle_Target.position,
                    visible = this.Text_circle_Target.visible,
                    show_level = this.Text_circle_Target.show_level,
                    type = this.Text_circle_Target.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            Linear_Scale Linear_Scale = null;
            if (this.Linear_Scale != null)
            {
                Linear_Scale = new Linear_Scale
                {
                    start_x = this.Linear_Scale.start_x,
                    start_y = this.Linear_Scale.start_y,
                    color = this.Linear_Scale.color,
                    pointer = this.Linear_Scale.pointer,
                    lenght = this.Linear_Scale.lenght,
                    line_width = this.Linear_Scale.line_width,
                    line_cap = this.Linear_Scale.line_cap,
                    mirror = this.Linear_Scale.mirror,
                    inversion = this.Linear_Scale.inversion,
                    vertical = this.Linear_Scale.vertical,
                    alpha = this.Linear_Scale.alpha,
                    src = this.Linear_Scale.src,
                    corner_radius = this.Linear_Scale.corner_radius,

                    position = this.Linear_Scale.position,
                    visible = this.Linear_Scale.visible,
                    show_level = this.Linear_Scale.show_level,
                    type = this.Linear_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementFatBurning
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Text_rotation_Target = Text_rotation_Target,
                Text_circle_Target = Text_circle_Target,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }



    public class ElementWeather : ICloneable
    {
        public string elementName = "ElementWeather";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Min { get; set; }
        public hmUI_widget_TEXT Number_Min_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_Min_rotation { get; set; }
        public Text_Circle Text_Min_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Max { get; set; }
        public hmUI_widget_TEXT Number_Max_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_Max_rotation { get; set; }
        public Text_Circle Text_Max_circle { get; set; }
        public hmUI_widget_TEXT Number_Min_Max_Font { get; set; }
        public hmUI_widget_TEXT City_Name { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Min = null;
            if (this.Number_Min != null)
            {
                Number_Min = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Min.imageX,
                    imageY = this.Number_Min.imageY,
                    space = this.Number_Min.space,
                    angle = this.Number_Min.angle,
                    zero = this.Number_Min.zero,
                    align = this.Number_Min.align,
                    img_First = this.Number_Min.img_First,
                    unit = this.Number_Min.unit,
                    imperial_unit = this.Number_Min.imperial_unit,
                    icon = this.Number_Min.icon,
                    iconPosX = this.Number_Min.iconPosX,
                    iconPosY = this.Number_Min.iconPosY,
                    negative_image = this.Number_Min.negative_image,
                    invalid_image = this.Number_Min.invalid_image,
                    dot_image = this.Number_Min.dot_image,
                    follow = this.Number_Min.follow,
                    alpha = this.Number_Min.alpha,
                    icon_alpha = this.Number_Min.icon_alpha,

                    position = this.Number_Min.position,
                    visible = this.Number_Min.visible,
                    show_level = this.Number_Min.show_level,
                    type = this.Number_Min.type,
                };
            }

            hmUI_widget_TEXT Number_Min_Font = null;
            if (this.Number_Min_Font != null)
            {
                Number_Min_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Min_Font.x,
                    y = this.Number_Min_Font.y,
                    w = this.Number_Min_Font.w,
                    h = this.Number_Min_Font.h,
                    color = this.Number_Min_Font.color,
                    color_2 = this.Number_Min_Font.color_2,
                    use_color_2 = this.Number_Min_Font.use_color_2,
                    align_h = this.Number_Min_Font.align_h,
                    align_v = this.Number_Min_Font.align_v,
                    text_size = this.Number_Min_Font.text_size,
                    text_style = this.Number_Min_Font.text_style,
                    line_space = this.Number_Min_Font.line_space,
                    char_space = this.Number_Min_Font.char_space,
                    font = this.Number_Min_Font.font,
                    padding = this.Number_Min_Font.padding,
                    unit_type = this.Number_Min_Font.unit_type,
                    unit_string = this.Number_Min_Font.unit_string,
                    unit_end = this.Number_Min_Font.unit_end,
                    centreHorizontally = this.Number_Min_Font.centreHorizontally,
                    centreVertically = this.Number_Min_Font.centreVertically,
                    alpha = this.Number_Min_Font.alpha,

                    use_text_circle = this.Number_Min_Font.use_text_circle,
                    radius = this.Number_Min_Font.radius,
                    start_angle = this.Number_Min_Font.start_angle,
                    end_angle = this.Number_Min_Font.end_angle,
                    mode = this.Number_Min_Font.mode,

                    position = this.Number_Min_Font.position,
                    visible = this.Number_Min_Font.visible,
                    show_level = this.Number_Min_Font.show_level,
                    type = this.Number_Min_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_Min_rotation = null;
            if (this.Text_Min_rotation != null)
            {
                Text_Min_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_Min_rotation.imageX,
                    imageY = this.Text_Min_rotation.imageY,
                    space = this.Text_Min_rotation.space,
                    angle = this.Text_Min_rotation.angle,
                    zero = this.Text_Min_rotation.zero,
                    align = this.Text_Min_rotation.align,
                    img_First = this.Text_Min_rotation.img_First,
                    unit = this.Text_Min_rotation.unit,
                    imperial_unit = this.Text_Min_rotation.imperial_unit,
                    icon = this.Text_Min_rotation.icon,
                    iconPosX = this.Text_Min_rotation.iconPosX,
                    iconPosY = this.Text_Min_rotation.iconPosY,
                    negative_image = this.Text_Min_rotation.negative_image,
                    invalid_image = this.Text_Min_rotation.invalid_image,
                    dot_image = this.Text_Min_rotation.dot_image,
                    unit_in_alignment = this.Text_Min_rotation.unit_in_alignment,
                    alpha = this.Text_Min_rotation.alpha,
                    icon_alpha = this.Text_Min_rotation.icon_alpha,

                    position = this.Text_Min_rotation.position,
                    visible = this.Text_Min_rotation.visible,
                    show_level = this.Text_Min_rotation.show_level,
                    type = this.Text_Min_rotation.type,
                };
            }

            Text_Circle Text_Min_circle = null;
            if (this.Text_Min_circle != null)
            {
                Text_Min_circle = new Text_Circle
                {
                    circle_center_X = this.Text_Min_circle.circle_center_X,
                    circle_center_Y = this.Text_Min_circle.circle_center_Y,
                    radius = this.Text_Min_circle.radius,
                    angle = this.Text_Min_circle.angle,
                    char_space_angle = this.Text_Min_circle.char_space_angle,
                    zero = this.Text_Min_circle.zero,
                    img_First = this.Text_Min_circle.img_First,
                    //image_width = this.Text_Min_circle.image_width,
                    //image_height = this.Text_Min_circle.image_height,
                    unit = this.Text_Min_circle.unit,
                    //unit_width = this.Text_Min_circle.unit_width,
                    imperial_unit = this.Text_Min_circle.imperial_unit,
                    dot_image = this.Text_Min_circle.dot_image,
                    //dot_image_width = this.Text_Min_circle.dot_image_width,
                    error_image = this.Text_Min_circle.error_image,
                    //error_width = this.Text_Min_circle.error_width,
                    vertical_alignment = this.Text_Min_circle.vertical_alignment,
                    horizontal_alignment = this.Text_Min_circle.horizontal_alignment,
                    reverse_direction = this.Text_Min_circle.reverse_direction,
                    unit_in_alignment = this.Text_Min_circle.unit_in_alignment,

                    position = this.Text_Min_circle.position,
                    visible = this.Text_Min_circle.visible,
                    show_level = this.Text_Min_circle.show_level,
                    type = this.Text_Min_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Max = null;
            if (this.Number_Max != null)
            {
                Number_Max = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Max.imageX,
                    imageY = this.Number_Max.imageY,
                    space = this.Number_Max.space,
                    angle = this.Number_Max.angle,
                    zero = this.Number_Max.zero,
                    align = this.Number_Max.align,
                    img_First = this.Number_Max.img_First,
                    unit = this.Number_Max.unit,
                    imperial_unit = this.Number_Max.imperial_unit,
                    icon = this.Number_Max.icon,
                    iconPosX = this.Number_Max.iconPosX,
                    iconPosY = this.Number_Max.iconPosY,
                    negative_image = this.Number_Max.negative_image,
                    invalid_image = this.Number_Max.invalid_image,
                    dot_image = this.Number_Max.dot_image,
                    follow = this.Number_Max.follow,
                    alpha = this.Number_Max.alpha,
                    icon_alpha = this.Number_Max.icon_alpha,

                    position = this.Number_Max.position,
                    visible = this.Number_Max.visible,
                    show_level = this.Number_Max.show_level,
                    type = this.Number_Max.type,
                };
            }

            hmUI_widget_TEXT Number_Max_Font = null;
            if (this.Number_Max_Font != null)
            {
                Number_Max_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Max_Font.x,
                    y = this.Number_Max_Font.y,
                    w = this.Number_Max_Font.w,
                    h = this.Number_Max_Font.h,
                    color = this.Number_Max_Font.color,
                    color_2 = this.Number_Max_Font.color_2,
                    use_color_2 = this.Number_Max_Font.use_color_2,
                    align_h = this.Number_Max_Font.align_h,
                    align_v = this.Number_Max_Font.align_v,
                    text_size = this.Number_Max_Font.text_size,
                    text_style = this.Number_Max_Font.text_style,
                    line_space = this.Number_Max_Font.line_space,
                    char_space = this.Number_Max_Font.char_space,
                    font = this.Number_Max_Font.font,
                    padding = this.Number_Max_Font.padding,
                    unit_type = this.Number_Max_Font.unit_type,
                    unit_string = this.Number_Max_Font.unit_string,
                    unit_end = this.Number_Max_Font.unit_end,
                    centreHorizontally = this.Number_Max_Font.centreHorizontally,
                    centreVertically = this.Number_Max_Font.centreVertically,
                    alpha = this.Number_Max_Font.alpha,

                    use_text_circle = this.Number_Max_Font.use_text_circle,
                    radius = this.Number_Max_Font.radius,
                    start_angle = this.Number_Max_Font.start_angle,
                    end_angle = this.Number_Max_Font.end_angle,
                    mode = this.Number_Max_Font.mode,

                    position = this.Number_Max_Font.position,
                    visible = this.Number_Max_Font.visible,
                    show_level = this.Number_Max_Font.show_level,
                    type = this.Number_Max_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_Max_rotation = null;
            if (this.Text_Max_rotation != null)
            {
                Text_Max_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_Max_rotation.imageX,
                    imageY = this.Text_Max_rotation.imageY,
                    space = this.Text_Max_rotation.space,
                    angle = this.Text_Max_rotation.angle,
                    zero = this.Text_Max_rotation.zero,
                    align = this.Text_Max_rotation.align,
                    img_First = this.Text_Max_rotation.img_First,
                    unit = this.Text_Max_rotation.unit,
                    imperial_unit = this.Text_Max_rotation.imperial_unit,
                    icon = this.Text_Max_rotation.icon,
                    iconPosX = this.Text_Max_rotation.iconPosX,
                    iconPosY = this.Text_Max_rotation.iconPosY,
                    negative_image = this.Text_Max_rotation.negative_image,
                    invalid_image = this.Text_Max_rotation.invalid_image,
                    dot_image = this.Text_Max_rotation.dot_image,
                    unit_in_alignment = this.Text_Max_rotation.unit_in_alignment,
                    alpha = this.Text_Max_rotation.alpha,
                    icon_alpha = this.Text_Max_rotation.icon_alpha,

                    position = this.Text_Max_rotation.position,
                    visible = this.Text_Max_rotation.visible,
                    show_level = this.Text_Max_rotation.show_level,
                    type = this.Text_Max_rotation.type,
                };
            }

            Text_Circle Text_Max_circle = null;
            if (this.Text_Max_circle != null)
            {
                Text_Max_circle = new Text_Circle
                {
                    circle_center_X = this.Text_Max_circle.circle_center_X,
                    circle_center_Y = this.Text_Max_circle.circle_center_Y,
                    radius = this.Text_Max_circle.radius,
                    angle = this.Text_Max_circle.angle,
                    char_space_angle = this.Text_Max_circle.char_space_angle,
                    zero = this.Text_Max_circle.zero,
                    img_First = this.Text_Max_circle.img_First,
                    //image_width = this.Text_Max_circle.image_width,
                    //image_height = this.Text_Max_circle.image_height,
                    unit = this.Text_Max_circle.unit,
                    //unit_width = this.Text_Max_circle.unit_width,
                    imperial_unit = this.Text_Max_circle.imperial_unit,
                    dot_image = this.Text_Max_circle.dot_image,
                    //dot_image_width = this.Text_Max_circle.dot_image_width,
                    error_image = this.Text_Max_circle.error_image,
                    //error_width = this.Text_Max_circle.error_width,
                    vertical_alignment = this.Text_Max_circle.vertical_alignment,
                    horizontal_alignment = this.Text_Max_circle.horizontal_alignment,
                    reverse_direction = this.Text_Max_circle.reverse_direction,
                    unit_in_alignment = this.Text_Max_circle.unit_in_alignment,

                    position = this.Text_Max_circle.position,
                    visible = this.Text_Max_circle.visible,
                    show_level = this.Text_Max_circle.show_level,
                    type = this.Text_Max_circle.type,
                };
            }

            hmUI_widget_TEXT Number_Min_Max_Font = null;
            if (this.Number_Min_Max_Font != null)
            {
                Number_Min_Max_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Min_Max_Font.x,
                    y = this.Number_Min_Max_Font.y,
                    w = this.Number_Min_Max_Font.w,
                    h = this.Number_Min_Max_Font.h,
                    color = this.Number_Min_Max_Font.color,
                    color_2 = this.Number_Min_Max_Font.color_2,
                    use_color_2 = this.Number_Min_Max_Font.use_color_2,
                    align_h = this.Number_Min_Max_Font.align_h,
                    align_v = this.Number_Min_Max_Font.align_v,
                    text_size = this.Number_Min_Max_Font.text_size,
                    text_style = this.Number_Min_Max_Font.text_style,
                    line_space = this.Number_Min_Max_Font.line_space,
                    char_space = this.Number_Min_Max_Font.char_space,
                    font = this.Number_Min_Max_Font.font,
                    padding = this.Number_Min_Max_Font.padding,
                    unit_type = this.Number_Min_Max_Font.unit_type,
                    unit_string = this.Number_Min_Max_Font.unit_string,
                    unit_end = this.Number_Min_Max_Font.unit_end,
                    centreHorizontally = this.Number_Min_Max_Font.centreHorizontally,
                    centreVertically = this.Number_Min_Max_Font.centreVertically,
                    alpha = this.Number_Min_Max_Font.alpha,

                    use_text_circle = this.Number_Min_Max_Font.use_text_circle,
                    radius = this.Number_Min_Max_Font.radius,
                    start_angle = this.Number_Min_Max_Font.start_angle,
                    end_angle = this.Number_Min_Max_Font.end_angle,
                    mode = this.Number_Min_Max_Font.mode,

                    position = this.Number_Min_Max_Font.position,
                    visible = this.Number_Min_Max_Font.visible,
                    show_level = this.Number_Min_Max_Font.show_level,
                    type = this.Number_Min_Max_Font.type,
                };
            }

            hmUI_widget_TEXT City_Name = null;
            if (this.City_Name != null)
            {
                City_Name = new hmUI_widget_TEXT
                {
                    x = this.City_Name.x,
                    y = this.City_Name.y,
                    w = this.City_Name.w,
                    h = this.City_Name.h,
                    color = this.City_Name.color,
                    color_2 = this.City_Name.color_2,
                    use_color_2 = this.City_Name.use_color_2,
                    align_h = this.City_Name.align_h,
                    align_v = this.City_Name.align_v,
                    text_size = this.City_Name.text_size,
                    text_style = this.City_Name.text_style,
                    line_space = this.City_Name.line_space,
                    char_space = this.City_Name.char_space,
                    font = this.City_Name.font,
                    padding = this.City_Name.padding,
                    unit_type = this.City_Name.unit_type,
                    unit_string = this.City_Name.unit_string,
                    unit_end = this.City_Name.unit_end,
                    centreHorizontally = this.City_Name.centreHorizontally,
                    centreVertically = this.City_Name.centreVertically,
                    alpha = this.City_Name.alpha,

                    use_text_circle = this.City_Name.use_text_circle,
                    radius = this.City_Name.radius,
                    start_angle = this.City_Name.start_angle,
                    end_angle = this.City_Name.end_angle,
                    mode = this.City_Name.mode,

                    position = this.City_Name.position,
                    visible = this.City_Name.visible,
                    show_level = this.City_Name.show_level,
                    type = this.City_Name.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementWeather
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Number = Number,
                Number_Font = Number_Font,
                Number_Min = Number_Min,
                Number_Min_Font = Number_Min_Font,
                Text_Min_rotation = Text_Min_rotation,
                Text_Min_circle = Text_Min_circle,
                Number_Max = Number_Max,
                Number_Max_Font = Number_Max_Font,
                Text_Max_rotation = Text_Max_rotation,
                Text_Max_circle = Text_Max_circle,
                Number_Min_Max_Font = Number_Min_Max_Font,
                City_Name = City_Name,
                Icon = Icon,
            };
        }
    }

    public class ElementWeather_v2 : ICloneable
    {
        public string elementName = "ElementWeather_v2";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public WeatherGroup Group_Current { get; set; }
        public WeatherGroup Group_Min { get; set; }
        public WeatherGroup Group_Max { get; set; }
        public WeatherGroup Group_Max_Min { get; set; }

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_TEXT City_Name { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {
            WeatherGroup Group_Current = null;
            if (this.Group_Current != null)
            {
                Group_Current = (WeatherGroup)this.Group_Current.Clone();
            }

            WeatherGroup Group_Min = null;
            if (this.Group_Min != null)
            {
                Group_Min = (WeatherGroup)this.Group_Min.Clone();
            }

            WeatherGroup Group_Max = null;
            if (this.Group_Max != null)
            {
                Group_Max = (WeatherGroup)this.Group_Max.Clone();
            }

            WeatherGroup Group_Max_Min = null;
            if (this.Group_Max_Min != null)
            {
                Group_Max_Min = (WeatherGroup)this.Group_Max_Min.Clone();
            }

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_TEXT City_Name = null;
            if (this.City_Name != null)
            {
                City_Name = new hmUI_widget_TEXT
                {
                    x = this.City_Name.x,
                    y = this.City_Name.y,
                    w = this.City_Name.w,
                    h = this.City_Name.h,
                    color = this.City_Name.color,
                    color_2 = this.City_Name.color_2,
                    use_color_2 = this.City_Name.use_color_2,
                    align_h = this.City_Name.align_h,
                    align_v = this.City_Name.align_v,
                    text_size = this.City_Name.text_size,
                    text_style = this.City_Name.text_style,
                    line_space = this.City_Name.line_space,
                    char_space = this.City_Name.char_space,
                    font = this.City_Name.font,
                    padding = this.City_Name.padding,
                    unit_type = this.City_Name.unit_type,
                    unit_string = this.City_Name.unit_string,
                    unit_end = this.City_Name.unit_end,
                    centreHorizontally = this.City_Name.centreHorizontally,
                    centreVertically = this.City_Name.centreVertically,
                    alpha = this.City_Name.alpha,

                    use_text_circle = this.City_Name.use_text_circle,
                    radius = this.City_Name.radius,
                    start_angle = this.City_Name.start_angle,
                    end_angle = this.City_Name.end_angle,
                    mode = this.City_Name.mode,

                    position = this.City_Name.position,
                    visible = this.City_Name.visible,
                    show_level = this.City_Name.show_level,
                    type = this.City_Name.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementWeather_v2
            {
                elementName = this.elementName,
                visible = this.visible,

                Group_Current = Group_Current,
                Group_Min = Group_Min,
                Group_Max = Group_Max,
                Group_Max_Min = Group_Max_Min,

                Images = Images,
                City_Name = City_Name,
                Icon = Icon,
            };
        }
    }

    public class Element_Weather_FewDays : ICloneable
    {
        public string elementName = "Element_Weather_FewDays";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        /// <summary>Общие настройки виджета</summary>
        public FewDays FewDays { get; set; }

        /// <summary>Иконки погоды</summary>
        public hmUI_widget_IMG_LEVEL Images { get; set; }

        /// <summary>Иконки погоды</summary>
        public Weather_Diagram Diagram { get; set; }

        /// <summary>Максимальная температура картинками</summary>
        public hmUI_widget_IMG_NUMBER Number_Max { get; set; }

        /// <summary>Максимальная температура шрифтом</summary>
        public hmUI_widget_TEXT Number_Font_Max { get; set; }

        /// <summary>Минимальная температура картинками</summary>
        public hmUI_widget_IMG_NUMBER Number_Min { get; set; }

        /// <summary>Минимальная температура шрифтом</summary>
        public hmUI_widget_TEXT Number_Font_Min { get; set; }

        /// <summary>Максимальная/минимальная температура картинками</summary>
        public hmUI_widget_IMG_NUMBER Number_MaxMin { get; set; }

        /// <summary>Максимальная/минимальная температура шрифтом</summary>
        public hmUI_widget_TEXT Number_Font_MaxMin { get; set; }

        /// <summary>Средняя температура картинками</summary>
        public hmUI_widget_IMG_NUMBER Number_Average { get; set; }

        /// <summary>Средняя температура шрифтом</summary>
        public hmUI_widget_TEXT Number_Font_Average { get; set; }

        /// <summary>День недели картинками</summary>
        public hmUI_widget_IMG_LEVEL DayOfWeek_Images { get; set; }

        /// <summary>День недели шрифтом</summary>
        public hmUI_widget_TEXT DayOfWeek_Font { get; set; }

        /// <summary>Иконка</summary>
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {
            FewDays FewDays = null;
            if (this.FewDays != null)
            {
                FewDays = new FewDays
                {
                    X = this.FewDays.X,
                    Y = this.FewDays.Y,
                    DaysCount = this.FewDays.DaysCount,
                    ColumnWidth = this.FewDays.ColumnWidth,
                    Background = this.FewDays.Background,
                };
            }

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            Weather_Diagram Diagram = null;
            if (this.Diagram != null)
            {
                Diagram = new Weather_Diagram
                {
                    Height = this.Diagram.Height,
                    Y = this.Diagram.Y,

                    Max_offsetX = this.Diagram.Max_offsetX,
                    Min_offsetX = this.Diagram.Min_offsetX,
                    Average_offsetX = this.Diagram.Average_offsetX,

                    Max_color = this.Diagram.Max_color,
                    Min_color = this.Diagram.Min_color,
                    Average_color = this.Diagram.Average_color,

                    Max_pointType = this.Diagram.Max_pointType,
                    Min_pointType = this.Diagram.Min_pointType,
                    Average_pointType = this.Diagram.Average_pointType,

                    Max_pointSize = this.Diagram.Max_pointSize,
                    Min_pointSize = this.Diagram.Min_pointSize,
                    Average_pointSize = this.Diagram.Average_pointSize,

                    Max_lineWidth = this.Diagram.Max_lineWidth,
                    Min_lineWidth = this.Diagram.Min_lineWidth,
                    Average_lineWidth = this.Diagram.Average_lineWidth,

                    Use_max_diagram = this.Diagram.Use_max_diagram,
                    Use_min_diagram = this.Diagram.Use_min_diagram,
                    Use_average_diagram = this.Diagram.Use_average_diagram,

                    PositionOnGraph = this.Diagram.PositionOnGraph,
                    GraphFullScreen = this.Diagram.GraphFullScreen,

                    position = this.Diagram.position,
                    visible = this.Diagram.visible,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Max = null;
            if (this.Number_Max != null)
            {
                Number_Max = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Max.imageX,
                    imageY = this.Number_Max.imageY,
                    space = this.Number_Max.space,
                    angle = this.Number_Max.angle,
                    zero = this.Number_Max.zero,
                    align = this.Number_Max.align,
                    img_First = this.Number_Max.img_First,
                    unit = this.Number_Max.unit,
                    imperial_unit = this.Number_Max.imperial_unit,
                    icon = this.Number_Max.icon,
                    iconPosX = this.Number_Max.iconPosX,
                    iconPosY = this.Number_Max.iconPosY,
                    negative_image = this.Number_Max.negative_image,
                    invalid_image = this.Number_Max.invalid_image,
                    dot_image = this.Number_Max.dot_image,
                    follow = this.Number_Max.follow,
                    alpha = this.Number_Max.alpha,
                    icon_alpha = this.Number_Max.icon_alpha,

                    position = this.Number_Max.position,
                    visible = this.Number_Max.visible,
                    show_level = this.Number_Max.show_level,
                    type = this.Number_Max.type,
                };
            }

            hmUI_widget_TEXT Number_Font_Max = null;
            if (this.Number_Font_Max != null)
            {
                Number_Font_Max = new hmUI_widget_TEXT
                {
                    x = this.Number_Font_Max.x,
                    y = this.Number_Font_Max.y,
                    w = this.Number_Font_Max.w,
                    h = this.Number_Font_Max.h,
                    color = this.Number_Font_Max.color,
                    color_2 = this.Number_Font_Max.color_2,
                    use_color_2 = this.Number_Font_Max.use_color_2,
                    align_h = this.Number_Font_Max.align_h,
                    align_v = this.Number_Font_Max.align_v,
                    text_size = this.Number_Font_Max.text_size,
                    text_style = this.Number_Font_Max.text_style,
                    line_space = this.Number_Font_Max.line_space,
                    char_space = this.Number_Font_Max.char_space,
                    font = this.Number_Font_Max.font,
                    padding = this.Number_Font_Max.padding,
                    unit_type = this.Number_Font_Max.unit_type,
                    unit_string = this.Number_Font_Max.unit_string,
                    unit_end = this.Number_Font_Max.unit_end,
                    centreHorizontally = this.Number_Font_Max.centreHorizontally,
                    centreVertically = this.Number_Font_Max.centreVertically,
                    alpha = this.Number_Font_Max.alpha,

                    use_text_circle = this.Number_Font_Max.use_text_circle,
                    radius = this.Number_Font_Max.radius,
                    start_angle = this.Number_Font_Max.start_angle,
                    end_angle = this.Number_Font_Max.end_angle,
                    mode = this.Number_Font_Max.mode,

                    position = this.Number_Font_Max.position,
                    visible = this.Number_Font_Max.visible,
                    show_level = this.Number_Font_Max.show_level,
                    type = this.Number_Font_Max.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Min = null;
            if (this.Number_Min != null)
            {
                Number_Min = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Min.imageX,
                    imageY = this.Number_Min.imageY,
                    space = this.Number_Min.space,
                    angle = this.Number_Min.angle,
                    zero = this.Number_Min.zero,
                    align = this.Number_Min.align,
                    img_First = this.Number_Min.img_First,
                    unit = this.Number_Min.unit,
                    imperial_unit = this.Number_Min.imperial_unit,
                    icon = this.Number_Min.icon,
                    iconPosX = this.Number_Min.iconPosX,
                    iconPosY = this.Number_Min.iconPosY,
                    negative_image = this.Number_Min.negative_image,
                    invalid_image = this.Number_Min.invalid_image,
                    dot_image = this.Number_Min.dot_image,
                    follow = this.Number_Min.follow,
                    alpha = this.Number_Min.alpha,
                    icon_alpha = this.Number_Min.icon_alpha,

                    position = this.Number_Min.position,
                    visible = this.Number_Min.visible,
                    show_level = this.Number_Min.show_level,
                    type = this.Number_Min.type,
                };
            }

            hmUI_widget_TEXT Number_Font_Min = null;
            if (this.Number_Font_Min != null)
            {
                Number_Font_Min = new hmUI_widget_TEXT
                {
                    x = this.Number_Font_Min.x,
                    y = this.Number_Font_Min.y,
                    w = this.Number_Font_Min.w,
                    h = this.Number_Font_Min.h,
                    color = this.Number_Font_Min.color,
                    color_2 = this.Number_Font_Min.color_2,
                    use_color_2 = this.Number_Font_Min.use_color_2,
                    align_h = this.Number_Font_Min.align_h,
                    align_v = this.Number_Font_Min.align_v,
                    text_size = this.Number_Font_Min.text_size,
                    text_style = this.Number_Font_Min.text_style,
                    line_space = this.Number_Font_Min.line_space,
                    char_space = this.Number_Font_Min.char_space,
                    font = this.Number_Font_Min.font,
                    padding = this.Number_Font_Min.padding,
                    unit_type = this.Number_Font_Min.unit_type,
                    unit_string = this.Number_Font_Min.unit_string,
                    unit_end = this.Number_Font_Min.unit_end,
                    centreHorizontally = this.Number_Font_Min.centreHorizontally,
                    centreVertically = this.Number_Font_Min.centreVertically,
                    alpha = this.Number_Font_Min.alpha,

                    use_text_circle = this.Number_Font_Min.use_text_circle,
                    radius = this.Number_Font_Min.radius,
                    start_angle = this.Number_Font_Min.start_angle,
                    end_angle = this.Number_Font_Min.end_angle,
                    mode = this.Number_Font_Min.mode,

                    position = this.Number_Font_Min.position,
                    visible = this.Number_Font_Min.visible,
                    show_level = this.Number_Font_Min.show_level,
                    type = this.Number_Font_Min.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_MaxMin = null;
            if (this.Number_MaxMin != null)
            {
                Number_MaxMin = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_MaxMin.imageX,
                    imageY = this.Number_MaxMin.imageY,
                    space = this.Number_MaxMin.space,
                    angle = this.Number_MaxMin.angle,
                    zero = this.Number_MaxMin.zero,
                    align = this.Number_MaxMin.align,
                    img_First = this.Number_MaxMin.img_First,
                    unit = this.Number_MaxMin.unit,
                    imperial_unit = this.Number_MaxMin.imperial_unit,
                    icon = this.Number_MaxMin.icon,
                    iconPosX = this.Number_MaxMin.iconPosX,
                    iconPosY = this.Number_MaxMin.iconPosY,
                    negative_image = this.Number_MaxMin.negative_image,
                    invalid_image = this.Number_MaxMin.invalid_image,
                    dot_image = this.Number_MaxMin.dot_image,
                    separator_image = this.Number_MaxMin.separator_image,
                    follow = this.Number_MaxMin.follow,
                    alpha = this.Number_MaxMin.alpha,
                    icon_alpha = this.Number_MaxMin.icon_alpha,

                    position = this.Number_MaxMin.position,
                    visible = this.Number_MaxMin.visible,
                    show_level = this.Number_MaxMin.show_level,
                    type = this.Number_MaxMin.type,
                };
            }

            hmUI_widget_TEXT Number_Font_MaxMin = null;
            if (this.Number_Font_MaxMin != null)
            {
                Number_Font_MaxMin = new hmUI_widget_TEXT
                {
                    x = this.Number_Font_MaxMin.x,
                    y = this.Number_Font_MaxMin.y,
                    w = this.Number_Font_MaxMin.w,
                    h = this.Number_Font_MaxMin.h,
                    color = this.Number_Font_MaxMin.color,
                    color_2 = this.Number_Font_MaxMin.color_2,
                    use_color_2 = this.Number_Font_MaxMin.use_color_2,
                    align_h = this.Number_Font_MaxMin.align_h,
                    align_v = this.Number_Font_MaxMin.align_v,
                    text_size = this.Number_Font_MaxMin.text_size,
                    text_style = this.Number_Font_MaxMin.text_style,
                    line_space = this.Number_Font_MaxMin.line_space,
                    char_space = this.Number_Font_MaxMin.char_space,
                    font = this.Number_Font_MaxMin.font,
                    padding = this.Number_Font_MaxMin.padding,
                    unit_type = this.Number_Font_MaxMin.unit_type,
                    unit_string = this.Number_Font_MaxMin.unit_string,
                    unit_end = this.Number_Font_MaxMin.unit_end,
                    centreHorizontally = this.Number_Font_MaxMin.centreHorizontally,
                    centreVertically = this.Number_Font_MaxMin.centreVertically,
                    alpha = this.Number_Font_MaxMin.alpha,

                    use_text_circle = this.Number_Font_MaxMin.use_text_circle,
                    radius = this.Number_Font_MaxMin.radius,
                    start_angle = this.Number_Font_MaxMin.start_angle,
                    end_angle = this.Number_Font_MaxMin.end_angle,
                    mode = this.Number_Font_MaxMin.mode,

                    position = this.Number_Font_MaxMin.position,
                    visible = this.Number_Font_MaxMin.visible,
                    show_level = this.Number_Font_MaxMin.show_level,
                    type = this.Number_Font_MaxMin.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Average = null;
            if (this.Number_Average != null)
            {
                Number_Average = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Average.imageX,
                    imageY = this.Number_Average.imageY,
                    space = this.Number_Average.space,
                    angle = this.Number_Average.angle,
                    zero = this.Number_Average.zero,
                    align = this.Number_Average.align,
                    img_First = this.Number_Average.img_First,
                    unit = this.Number_Average.unit,
                    imperial_unit = this.Number_Average.imperial_unit,
                    icon = this.Number_Average.icon,
                    iconPosX = this.Number_Average.iconPosX,
                    iconPosY = this.Number_Average.iconPosY,
                    negative_image = this.Number_Average.negative_image,
                    invalid_image = this.Number_Average.invalid_image,
                    dot_image = this.Number_Average.dot_image,
                    follow = this.Number_Average.follow,
                    alpha = this.Number_Average.alpha,
                    icon_alpha = this.Number_Average.icon_alpha,

                    position = this.Number_Average.position,
                    visible = this.Number_Average.visible,
                    show_level = this.Number_Average.show_level,
                    type = this.Number_Average.type,
                };
            }

            hmUI_widget_TEXT Number_Font_Average = null;
            if (this.Number_Font_Average != null)
            {
                Number_Font_Average = new hmUI_widget_TEXT
                {
                    x = this.Number_Font_Average.x,
                    y = this.Number_Font_Average.y,
                    w = this.Number_Font_Average.w,
                    h = this.Number_Font_Average.h,
                    color = this.Number_Font_Average.color,
                    color_2 = this.Number_Font_Average.color_2,
                    use_color_2 = this.Number_Font_Average.use_color_2,
                    align_h = this.Number_Font_Average.align_h,
                    align_v = this.Number_Font_Average.align_v,
                    text_size = this.Number_Font_Average.text_size,
                    text_style = this.Number_Font_Average.text_style,
                    line_space = this.Number_Font_Average.line_space,
                    char_space = this.Number_Font_Average.char_space,
                    font = this.Number_Font_Average.font,
                    padding = this.Number_Font_Average.padding,
                    unit_type = this.Number_Font_Average.unit_type,
                    unit_string = this.Number_Font_Average.unit_string,
                    unit_end = this.Number_Font_Average.unit_end,
                    centreHorizontally = this.Number_Font_Average.centreHorizontally,
                    centreVertically = this.Number_Font_Average.centreVertically,
                    alpha = this.Number_Font_Average.alpha,

                    use_text_circle = this.Number_Font_Average.use_text_circle,
                    radius = this.Number_Font_Average.radius,
                    start_angle = this.Number_Font_Average.start_angle,
                    end_angle = this.Number_Font_Average.end_angle,
                    mode = this.Number_Font_Average.mode,

                    position = this.Number_Font_Average.position,
                    visible = this.Number_Font_Average.visible,
                    show_level = this.Number_Font_Average.show_level,
                    type = this.Number_Font_Average.type,
                };
            }

            hmUI_widget_IMG_LEVEL DayOfWeek_Images = null;
            if (this.DayOfWeek_Images != null)
            {
                DayOfWeek_Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.DayOfWeek_Images.X,
                    Y = this.DayOfWeek_Images.Y,
                    img_First = this.DayOfWeek_Images.img_First,
                    image_length = this.DayOfWeek_Images.image_length,
                    shortcut = this.DayOfWeek_Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.DayOfWeek_Images.position,
                    visible = this.DayOfWeek_Images.visible,
                    show_level = this.DayOfWeek_Images.show_level,
                    type = this.DayOfWeek_Images.type,
                };
            }

            hmUI_widget_TEXT DayOfWeek_Font = null;
            if (this.DayOfWeek_Font != null)
            {
                DayOfWeek_Font = new hmUI_widget_TEXT
                {
                    x = this.DayOfWeek_Font.x,
                    y = this.DayOfWeek_Font.y,
                    w = this.DayOfWeek_Font.w,
                    h = this.DayOfWeek_Font.h,
                    color = this.DayOfWeek_Font.color,
                    color_2 = this.DayOfWeek_Font.color_2,
                    use_color_2 = this.DayOfWeek_Font.use_color_2,
                    align_h = this.DayOfWeek_Font.align_h,
                    align_v = this.DayOfWeek_Font.align_v,
                    text_size = this.DayOfWeek_Font.text_size,
                    text_style = this.DayOfWeek_Font.text_style,
                    line_space = this.DayOfWeek_Font.line_space,
                    char_space = this.DayOfWeek_Font.char_space,
                    font = this.DayOfWeek_Font.font,
                    padding = this.DayOfWeek_Font.padding,
                    unit_type = this.DayOfWeek_Font.unit_type,
                    unit_string = this.DayOfWeek_Font.unit_string,
                    //unit_end = this.DayOfWeek_Font.unit_end,
                    //centreHorizontally = this.DayOfWeek_Font.centreHorizontally,
                    //centreVertically = this.DayOfWeek_Font.centreVertically,
                    alpha = this.DayOfWeek_Font.alpha,

                    use_text_circle = this.DayOfWeek_Font.use_text_circle,
                    radius = this.DayOfWeek_Font.radius,
                    start_angle = this.DayOfWeek_Font.start_angle,
                    end_angle = this.DayOfWeek_Font.end_angle,
                    mode = this.DayOfWeek_Font.mode,

                    position = this.DayOfWeek_Font.position,
                    visible = this.DayOfWeek_Font.visible,
                    show_level = this.DayOfWeek_Font.show_level,
                    type = this.DayOfWeek_Font.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new Element_Weather_FewDays
            {
                elementName = this.elementName,
                visible = this.visible,

                FewDays = FewDays,
                Images = Images,
                Diagram = Diagram,
                Number_Max = Number_Max,
                Number_Font_Max = Number_Font_Max,
                Number_Min = Number_Min,
                Number_Font_Min = Number_Font_Min,
                Number_MaxMin = Number_MaxMin,
                Number_Font_MaxMin = Number_Font_MaxMin,
                Number_Average = Number_Average,
                Number_Font_Average = Number_Font_Average,
                DayOfWeek_Images = DayOfWeek_Images,
                DayOfWeek_Font = DayOfWeek_Font,
                Icon = Icon,
            };
        }
    }

    public class WeatherGroup : ICloneable
    {
        /// <summary>Позиция в наборе элементов</summary>
        public int position = -1;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    //image_width = this.Text_circle.image_width,
                    //image_height = this.Text_circle.image_height,
                    unit = this.Text_circle.unit,
                    //unit_width = this.Text_circle.unit_width,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    //dot_image_width = this.Text_circle.dot_image_width,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            return new WeatherGroup
            {
                position = this.position,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
            };
        }
    }

    public class ElementUVIndex : ICloneable
    {
        public string elementName = "ElementUVIndex";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        //public Circle_Scale Circle_Scale { get; set; }
        //public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementUVIndex
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                //Circle_Scale = Circle_Scale,
                //Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementHumidity : ICloneable
    {
        public string elementName = "ElementHumidity";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        //public Circle_Scale Circle_Scale { get; set; }
        //public Linear_Scale Linear_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementHumidity
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                //Circle_Scale = Circle_Scale,
                //Linear_Scale = Linear_Scale,
                Icon = Icon,
            };
        }
    }

    /// <summary>Барометр в редактируемых зонах, в старых проектах и при чтении JS. На экранах циферблата заменяется на ElementAltimeter_v2</summary>
    public class ElementAltimeter : ICloneable
    {
        public string elementName = "ElementAltimeter";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Pressure { get; set; }
        public hmUI_widget_TEXT Pressure_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        /// <summary>Давление в гПа под углом</summary>
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        /// <summary>Давление в гПа по кругу</summary>
        public Text_Circle Text_circle { get; set; }
        /// <summary>Давление в мм рт.ст под углом</summary>
        public hmUI_widget_IMG_NUMBER Text_rotation_Pressure { get; set; }
        /// <summary>Давление в мм рт.ст по кругу</summary>
        public Text_Circle Text_circle_Pressure { get; set; }
        /// <summary>Высота под углом</summary>
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        /// <summary>Высота по кругу</summary>
        public Text_Circle Text_circle_Target { get; set; }

        /// <summary>График высоты за последние 4 часа, со сглаживанием - за 4 или 24 часа (Period)</summary>
        public PolylineChartSettings Chart_Altitude { get; set; }

        /// <summary>График давления за последние 4 часа, со сглаживанием - за 4 или 24 часа (Period)</summary>
        public PolylineChartSettings Chart_Pressure { get; set; }

        /// <summary>Тенденция давления за последний час: 3 картинки - падает, не меняется, растет</summary>
        public hmUI_widget_IMG_LEVEL Trend_Pressure { get; set; }

        // Максимум, минимум и среднее между ними за период графика (или за 4 часа)
        /// <summary>Максимум: давление в гПа</summary>
        public hmUI_widget_IMG_NUMBER Number_Max { get; set; }
        /// <summary>Максимум: давление в гПа (шрифтом)</summary>
        public hmUI_widget_TEXT Number_Max_Font { get; set; }
        /// <summary>Минимум: давление в гПа</summary>
        public hmUI_widget_IMG_NUMBER Number_Min { get; set; }
        /// <summary>Минимум: давление в гПа (шрифтом)</summary>
        public hmUI_widget_TEXT Number_Min_Font { get; set; }
        /// <summary>Среднее: давление в гПа</summary>
        public hmUI_widget_IMG_NUMBER Number_Avg { get; set; }
        /// <summary>Среднее: давление в гПа (шрифтом)</summary>
        public hmUI_widget_TEXT Number_Avg_Font { get; set; }
        /// <summary>Максимум: давление в мм рт.ст</summary>
        public hmUI_widget_IMG_NUMBER Pressure_Max { get; set; }
        /// <summary>Максимум: давление в мм рт.ст (шрифтом)</summary>
        public hmUI_widget_TEXT Pressure_Max_Font { get; set; }
        /// <summary>Минимум: давление в мм рт.ст</summary>
        public hmUI_widget_IMG_NUMBER Pressure_Min { get; set; }
        /// <summary>Минимум: давление в мм рт.ст (шрифтом)</summary>
        public hmUI_widget_TEXT Pressure_Min_Font { get; set; }
        /// <summary>Среднее: давление в мм рт.ст</summary>
        public hmUI_widget_IMG_NUMBER Pressure_Avg { get; set; }
        /// <summary>Среднее: давление в мм рт.ст (шрифтом)</summary>
        public hmUI_widget_TEXT Pressure_Avg_Font { get; set; }
        /// <summary>Максимум: высота</summary>
        public hmUI_widget_IMG_NUMBER Altitude_Max { get; set; }
        /// <summary>Максимум: высота (шрифтом)</summary>
        public hmUI_widget_TEXT Altitude_Max_Font { get; set; }
        /// <summary>Минимум: высота</summary>
        public hmUI_widget_IMG_NUMBER Altitude_Min { get; set; }
        /// <summary>Минимум: высота (шрифтом)</summary>
        public hmUI_widget_TEXT Altitude_Min_Font { get; set; }
        /// <summary>Среднее: высота</summary>
        public hmUI_widget_IMG_NUMBER Altitude_Avg { get; set; }
        /// <summary>Среднее: высота (шрифтом)</summary>
        public hmUI_widget_TEXT Altitude_Avg_Font { get; set; }

        /// <summary>Названия параметров с максимумом, минимумом и средним. У каждого есть такой же параметр шрифтом (с окончанием _Font)</summary>
        public static readonly string[] StatisticNames =
        {
            "Number_Max", "Number_Min", "Number_Avg",
            "Pressure_Max", "Pressure_Min", "Pressure_Avg",
            "Altitude_Max", "Altitude_Min", "Altitude_Avg"
        };

        /// <summary>Возвращает параметр из StatisticNames</summary>
        public hmUI_widget_IMG_NUMBER GetStatistic(string name)
        {
            return (hmUI_widget_IMG_NUMBER)GetType().GetProperty(name).GetValue(this);
        }

        /// <summary>Возвращает параметр из StatisticNames, который отображается шрифтом</summary>
        public hmUI_widget_TEXT GetStatisticFont(string name)
        {
            return (hmUI_widget_TEXT)GetType().GetProperty(name + "_Font").GetValue(this);
        }

        /// <summary>Задает параметр из StatisticNames</summary>
        public void SetStatistic(string name, hmUI_widget_IMG_NUMBER value)
        {
            GetType().GetProperty(name).SetValue(this, value);
        }

        /// <summary>Задает параметр из StatisticNames, который отображается шрифтом</summary>
        public void SetStatisticFont(string name, hmUI_widget_TEXT value)
        {
            GetType().GetProperty(name + "_Font").SetValue(this, value);
        }

        /// <summary>Возвращает количество созданных параметров с данными под углом и по кругу</summary>
        public int TextCount()
        {
            object[] texts = { Text_rotation, Text_circle, Text_rotation_Pressure, Text_circle_Pressure, Text_rotation_Target, Text_circle_Target };
            return texts.Count(text => text != null);
        }

        /// <summary>Возвращает количество созданных параметров с максимумом, минимумом и средним</summary>
        public int StatisticCount()
        {
            return StatisticNames.Count(name => GetStatistic(name) != null) + StatisticNames.Count(name => GetStatisticFont(name) != null);
        }

        public object Clone()
        {
            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Pressure = null;
            if (this.Pressure != null)
            {
                Pressure = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Pressure.imageX,
                    imageY = this.Pressure.imageY,
                    space = this.Pressure.space,
                    angle = this.Pressure.angle,
                    zero = this.Pressure.zero,
                    align = this.Pressure.align,
                    img_First = this.Pressure.img_First,
                    unit = this.Pressure.unit,
                    imperial_unit = this.Pressure.imperial_unit,
                    icon = this.Pressure.icon,
                    iconPosX = this.Pressure.iconPosX,
                    iconPosY = this.Pressure.iconPosY,
                    negative_image = this.Pressure.negative_image,
                    invalid_image = this.Pressure.invalid_image,
                    dot_image = this.Pressure.dot_image,
                    follow = this.Pressure.follow,
                    alpha = this.Pressure.alpha,
                    icon_alpha = this.Pressure.icon_alpha,

                    position = this.Pressure.position,
                    visible = this.Pressure.visible,
                    show_level = this.Pressure.show_level,
                    type = this.Pressure.type,
                };
            }

            hmUI_widget_TEXT Pressure_Font = null;
            if (this.Pressure_Font != null)
            {
                Pressure_Font = new hmUI_widget_TEXT
                {
                    x = this.Pressure_Font.x,
                    y = this.Pressure_Font.y,
                    w = this.Pressure_Font.w,
                    h = this.Pressure_Font.h,
                    color = this.Pressure_Font.color,
                    color_2 = this.Pressure_Font.color_2,
                    use_color_2 = this.Pressure_Font.use_color_2,
                    align_h = this.Pressure_Font.align_h,
                    align_v = this.Pressure_Font.align_v,
                    text_size = this.Pressure_Font.text_size,
                    text_style = this.Pressure_Font.text_style,
                    line_space = this.Pressure_Font.line_space,
                    char_space = this.Pressure_Font.char_space,
                    font = this.Pressure_Font.font,
                    padding = this.Pressure_Font.padding,
                    unit_type = this.Pressure_Font.unit_type,
                    unit_string = this.Pressure_Font.unit_string,
                    unit_end = this.Pressure_Font.unit_end,
                    centreHorizontally = this.Pressure_Font.centreHorizontally,
                    centreVertically = this.Pressure_Font.centreVertically,
                    alpha = this.Pressure_Font.alpha,

                    use_text_circle = this.Pressure_Font.use_text_circle,
                    radius = this.Pressure_Font.radius,
                    start_angle = this.Pressure_Font.start_angle,
                    end_angle = this.Pressure_Font.end_angle,
                    mode = this.Pressure_Font.mode,

                    position = this.Pressure_Font.position,
                    visible = this.Pressure_Font.visible,
                    show_level = this.Pressure_Font.show_level,
                    type = this.Pressure_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number_Target = null;
            if (this.Number_Target != null)
            {
                Number_Target = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number_Target.imageX,
                    imageY = this.Number_Target.imageY,
                    space = this.Number_Target.space,
                    angle = this.Number_Target.angle,
                    zero = this.Number_Target.zero,
                    align = this.Number_Target.align,
                    img_First = this.Number_Target.img_First,
                    unit = this.Number_Target.unit,
                    imperial_unit = this.Number_Target.imperial_unit,
                    icon = this.Number_Target.icon,
                    iconPosX = this.Number_Target.iconPosX,
                    iconPosY = this.Number_Target.iconPosY,
                    negative_image = this.Number_Target.negative_image,
                    invalid_image = this.Number_Target.invalid_image,
                    dot_image = this.Number_Target.dot_image,
                    follow = this.Number_Target.follow,
                    alpha = this.Number_Target.alpha,
                    icon_alpha = this.Number_Target.icon_alpha,

                    position = this.Number_Target.position,
                    visible = this.Number_Target.visible,
                    show_level = this.Number_Target.show_level,
                    type = this.Number_Target.type,
                };
            }

            hmUI_widget_TEXT Number_Target_Font = null;
            if (this.Number_Target_Font != null)
            {
                Number_Target_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Target_Font.x,
                    y = this.Number_Target_Font.y,
                    w = this.Number_Target_Font.w,
                    h = this.Number_Target_Font.h,
                    color = this.Number_Target_Font.color,
                    color_2 = this.Number_Target_Font.color_2,
                    use_color_2 = this.Number_Target_Font.use_color_2,
                    align_h = this.Number_Target_Font.align_h,
                    align_v = this.Number_Target_Font.align_v,
                    text_size = this.Number_Target_Font.text_size,
                    text_style = this.Number_Target_Font.text_style,
                    line_space = this.Number_Target_Font.line_space,
                    char_space = this.Number_Target_Font.char_space,
                    font = this.Number_Target_Font.font,
                    padding = this.Number_Target_Font.padding,
                    unit_type = this.Number_Target_Font.unit_type,
                    unit_string = this.Number_Target_Font.unit_string,
                    unit_end = this.Number_Target_Font.unit_end,
                    centreHorizontally = this.Number_Target_Font.centreHorizontally,
                    centreVertically = this.Number_Target_Font.centreVertically,
                    alpha = this.Number_Target_Font.alpha,

                    use_text_circle = this.Number_Target_Font.use_text_circle,
                    radius = this.Number_Target_Font.radius,
                    start_angle = this.Number_Target_Font.start_angle,
                    end_angle = this.Number_Target_Font.end_angle,
                    mode = this.Number_Target_Font.mode,

                    position = this.Number_Target_Font.position,
                    visible = this.Number_Target_Font.visible,
                    show_level = this.Number_Target_Font.show_level,
                    type = this.Number_Target_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            hmUI_widget_IMG_LEVEL Trend_Pressure = null;
            if (this.Trend_Pressure != null)
            {
                Trend_Pressure = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Trend_Pressure.X,
                    Y = this.Trend_Pressure.Y,
                    img_First = this.Trend_Pressure.img_First,
                    image_length = this.Trend_Pressure.image_length,
                    img_error = this.Trend_Pressure.img_error,
                    alpha = this.Trend_Pressure.alpha,

                    position = this.Trend_Pressure.position,
                    visible = this.Trend_Pressure.visible,
                    show_level = this.Trend_Pressure.show_level,
                };
            }

            return new ElementAltimeter
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = Number,
                Number_Font = Number_Font,
                Pressure = Pressure,
                Pressure_Font = Pressure_Font,
                Number_Target = Number_Target,
                Number_Target_Font = Number_Target_Font,
                Pointer = Pointer,
                Icon = Icon,
                Text_rotation = ElementHeart.CloneNumber(this.Text_rotation),
                Text_circle = ElementHeart.CloneTextCircle(this.Text_circle),
                Text_rotation_Pressure = ElementHeart.CloneNumber(this.Text_rotation_Pressure),
                Text_circle_Pressure = ElementHeart.CloneTextCircle(this.Text_circle_Pressure),
                Text_rotation_Target = ElementHeart.CloneNumber(this.Text_rotation_Target),
                Text_circle_Target = ElementHeart.CloneTextCircle(this.Text_circle_Target),
                Chart_Altitude = (PolylineChartSettings)this.Chart_Altitude?.Clone(),
                Chart_Pressure = (PolylineChartSettings)this.Chart_Pressure?.Clone(),
                Trend_Pressure = Trend_Pressure,
                Number_Max = ElementHeart.CloneNumber(this.Number_Max),
                Number_Max_Font = ElementHeart.CloneText(this.Number_Max_Font),
                Number_Min = ElementHeart.CloneNumber(this.Number_Min),
                Number_Min_Font = ElementHeart.CloneText(this.Number_Min_Font),
                Number_Avg = ElementHeart.CloneNumber(this.Number_Avg),
                Number_Avg_Font = ElementHeart.CloneText(this.Number_Avg_Font),
                Pressure_Max = ElementHeart.CloneNumber(this.Pressure_Max),
                Pressure_Max_Font = ElementHeart.CloneText(this.Pressure_Max_Font),
                Pressure_Min = ElementHeart.CloneNumber(this.Pressure_Min),
                Pressure_Min_Font = ElementHeart.CloneText(this.Pressure_Min_Font),
                Pressure_Avg = ElementHeart.CloneNumber(this.Pressure_Avg),
                Pressure_Avg_Font = ElementHeart.CloneText(this.Pressure_Avg_Font),
                Altitude_Max = ElementHeart.CloneNumber(this.Altitude_Max),
                Altitude_Max_Font = ElementHeart.CloneText(this.Altitude_Max_Font),
                Altitude_Min = ElementHeart.CloneNumber(this.Altitude_Min),
                Altitude_Min_Font = ElementHeart.CloneText(this.Altitude_Min_Font),
                Altitude_Avg = ElementHeart.CloneNumber(this.Altitude_Avg),
                Altitude_Avg_Font = ElementHeart.CloneText(this.Altitude_Avg_Font),
            };
        }
    }

    public class ElementAltimeter_v2 : ICloneable
    {
        public string elementName = "ElementAltimeter_v2";

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Pressure { get; set; }
        public hmUI_widget_TEXT Pressure_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Number_Target { get; set; }
        public hmUI_widget_TEXT Number_Target_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        /// <summary>Давление в гПа под углом</summary>
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        /// <summary>Давление в гПа по кругу</summary>
        public Text_Circle Text_circle { get; set; }
        /// <summary>Давление в мм рт.ст под углом</summary>
        public hmUI_widget_IMG_NUMBER Text_rotation_Pressure { get; set; }
        /// <summary>Давление в мм рт.ст по кругу</summary>
        public Text_Circle Text_circle_Pressure { get; set; }
        /// <summary>Высота под углом</summary>
        public hmUI_widget_IMG_NUMBER Text_rotation_Target { get; set; }
        /// <summary>Высота по кругу</summary>
        public Text_Circle Text_circle_Target { get; set; }

        /// <summary>График высоты за последние 4 часа, со сглаживанием - за 4 или 24 часа (Period)</summary>
        public PolylineChartSettings Chart_Altitude { get; set; }

        /// <summary>График давления за последние 4 часа, со сглаживанием - за 4 или 24 часа (Period)</summary>
        public PolylineChartSettings Chart_Pressure { get; set; }

        /// <summary>Тенденция давления за последний час: 3 картинки - падает, не меняется, растет</summary>
        public hmUI_widget_IMG_LEVEL Trend_Pressure { get; set; }

        /// <summary>Максимальное и минимальное давление (гПа и мм рт.ст) и среднее между ними за период графика (или за 4 часа)</summary>
        public StatisticsGroup Group_Pressure { get; set; }

        /// <summary>Максимальная и минимальная высота и среднее между ними за период графика (или за 4 часа)</summary>
        public StatisticsGroup Group_Altitude { get; set; }

        /// <summary>Названия параметров группы давления сверху вниз: гПа и мм рт.ст</summary>
        public static readonly string[] PressureNames = { "Number_Max", "Number_Min", "Number_Avg", "Pressure_Max", "Pressure_Min", "Pressure_Avg" };

        public object Clone()
        {
            // все параметры, кроме групп, копирует старый класс
            ElementAltimeter altimeter = (ElementAltimeter)new ElementAltimeter
            {
                Number = this.Number,
                Number_Font = this.Number_Font,
                Pressure = this.Pressure,
                Pressure_Font = this.Pressure_Font,
                Number_Target = this.Number_Target,
                Number_Target_Font = this.Number_Target_Font,
                Pointer = this.Pointer,
                Icon = this.Icon,
                Text_rotation = this.Text_rotation,
                Text_circle = this.Text_circle,
                Text_rotation_Pressure = this.Text_rotation_Pressure,
                Text_circle_Pressure = this.Text_circle_Pressure,
                Text_rotation_Target = this.Text_rotation_Target,
                Text_circle_Target = this.Text_circle_Target,
                Chart_Altitude = this.Chart_Altitude,
                Chart_Pressure = this.Chart_Pressure,
                Trend_Pressure = this.Trend_Pressure,
            }.Clone();

            return new ElementAltimeter_v2
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = altimeter.Number,
                Number_Font = altimeter.Number_Font,
                Pressure = altimeter.Pressure,
                Pressure_Font = altimeter.Pressure_Font,
                Number_Target = altimeter.Number_Target,
                Number_Target_Font = altimeter.Number_Target_Font,
                Pointer = altimeter.Pointer,
                Icon = altimeter.Icon,
                Text_rotation = altimeter.Text_rotation,
                Text_circle = altimeter.Text_circle,
                Text_rotation_Pressure = altimeter.Text_rotation_Pressure,
                Text_circle_Pressure = altimeter.Text_circle_Pressure,
                Text_rotation_Target = altimeter.Text_rotation_Target,
                Text_circle_Target = altimeter.Text_circle_Target,
                Chart_Altitude = altimeter.Chart_Altitude,
                Chart_Pressure = altimeter.Chart_Pressure,
                Trend_Pressure = altimeter.Trend_Pressure,
                Group_Pressure = (StatisticsGroup)this.Group_Pressure?.Clone(),
                Group_Altitude = (StatisticsGroup)this.Group_Altitude?.Clone(),
            };
        }
    }

    public class ElementSunrise : ICloneable
    {
        public string elementName = "ElementSunrise";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Sunrise { get; set; }
        public hmUI_widget_TEXT Sunrise_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Sunrise_rotation { get; set; }
        public Text_Circle Sunrise_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Sunset { get; set; }
        public hmUI_widget_TEXT Sunset_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Sunset_rotation { get; set; }
        public Text_Circle Sunset_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Sunset_Sunrise { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunrise = null;
            if (this.Sunrise != null)
            {
                Sunrise = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunrise.imageX,
                    imageY = this.Sunrise.imageY,
                    space = this.Sunrise.space,
                    angle = this.Sunrise.angle,
                    zero = this.Sunrise.zero,
                    align = this.Sunrise.align,
                    img_First = this.Sunrise.img_First,
                    unit = this.Sunrise.unit,
                    imperial_unit = this.Sunrise.imperial_unit,
                    icon = this.Sunrise.icon,
                    iconPosX = this.Sunrise.iconPosX,
                    iconPosY = this.Sunrise.iconPosY,
                    negative_image = this.Sunrise.negative_image,
                    invalid_image = this.Sunrise.invalid_image,
                    dot_image = this.Sunrise.dot_image,
                    follow = this.Sunrise.follow,
                    alpha = this.Sunrise.alpha,
                    icon_alpha = this.Sunrise.icon_alpha,

                    position = this.Sunrise.position,
                    visible = this.Sunrise.visible,
                    show_level = this.Sunrise.show_level,
                    type = this.Sunrise.type,
                };
            }

            hmUI_widget_TEXT Sunrise_Font = null;
            if (this.Sunrise_Font != null)
            {
                Sunrise_Font = new hmUI_widget_TEXT
                {
                    x = this.Sunrise_Font.x,
                    y = this.Sunrise_Font.y,
                    w = this.Sunrise_Font.w,
                    h = this.Sunrise_Font.h,
                    color = this.Sunrise_Font.color,
                    color_2 = this.Sunrise_Font.color_2,
                    use_color_2 = this.Sunrise_Font.use_color_2,
                    align_h = this.Sunrise_Font.align_h,
                    align_v = this.Sunrise_Font.align_v,
                    text_size = this.Sunrise_Font.text_size,
                    text_style = this.Sunrise_Font.text_style,
                    line_space = this.Sunrise_Font.line_space,
                    char_space = this.Sunrise_Font.char_space,
                    font = this.Sunrise_Font.font,
                    padding = this.Sunrise_Font.padding,
                    unit_type = this.Sunrise_Font.unit_type,
                    unit_string = this.Sunrise_Font.unit_string,
                    unit_end = this.Sunrise_Font.unit_end,
                    centreHorizontally = this.Sunrise_Font.centreHorizontally,
                    centreVertically = this.Sunrise_Font.centreVertically,
                    alpha = this.Sunrise_Font.alpha,

                    use_text_circle = this.Sunrise_Font.use_text_circle,
                    radius = this.Sunrise_Font.radius,
                    start_angle = this.Sunrise_Font.start_angle,
                    end_angle = this.Sunrise_Font.end_angle,
                    mode = this.Sunrise_Font.mode,

                    position = this.Sunrise_Font.position,
                    visible = this.Sunrise_Font.visible,
                    show_level = this.Sunrise_Font.show_level,
                    type = this.Sunrise_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunrise_rotation = null;
            if (this.Sunrise_rotation != null)
            {
                Sunrise_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunrise_rotation.imageX,
                    imageY = this.Sunrise_rotation.imageY,
                    space = this.Sunrise_rotation.space,
                    angle = this.Sunrise_rotation.angle,
                    zero = this.Sunrise_rotation.zero,
                    align = this.Sunrise_rotation.align,
                    img_First = this.Sunrise_rotation.img_First,
                    unit = this.Sunrise_rotation.unit,
                    imperial_unit = this.Sunrise_rotation.imperial_unit,
                    icon = this.Sunrise_rotation.icon,
                    iconPosX = this.Sunrise_rotation.iconPosX,
                    iconPosY = this.Sunrise_rotation.iconPosY,
                    negative_image = this.Sunrise_rotation.negative_image,
                    invalid_image = this.Sunrise_rotation.invalid_image,
                    dot_image = this.Sunrise_rotation.dot_image,
                    unit_in_alignment = this.Sunrise_rotation.unit_in_alignment,
                    alpha = this.Sunrise_rotation.alpha,
                    icon_alpha = this.Sunrise_rotation.icon_alpha,

                    position = this.Sunrise_rotation.position,
                    visible = this.Sunrise_rotation.visible,
                    show_level = this.Sunrise_rotation.show_level,
                    type = this.Sunrise_rotation.type,
                };
            }

            Text_Circle Sunrise_circle = null;
            if (this.Sunrise_circle != null)
            {
                Sunrise_circle = new Text_Circle
                {
                    circle_center_X = this.Sunrise_circle.circle_center_X,
                    circle_center_Y = this.Sunrise_circle.circle_center_Y,
                    radius = this.Sunrise_circle.radius,
                    angle = this.Sunrise_circle.angle,
                    char_space_angle = this.Sunrise_circle.char_space_angle,
                    zero = this.Sunrise_circle.zero,
                    img_First = this.Sunrise_circle.img_First,
                    //image_width = this.Sunrise_circle.image_width,
                    //image_height = this.Sunrise_circle.image_height,
                    unit = this.Sunrise_circle.unit,
                    //unit_width = this.Sunrise_circle.unit_width,
                    imperial_unit = this.Sunrise_circle.imperial_unit,
                    dot_image = this.Sunrise_circle.dot_image,
                    //dot_image_width = this.Sunrise_circle.dot_image_width,
                    error_image = this.Sunrise_circle.error_image,
                    //error_width = this.Sunrise_circle.error_width,
                    vertical_alignment = this.Sunrise_circle.vertical_alignment,
                    horizontal_alignment = this.Sunrise_circle.horizontal_alignment,
                    reverse_direction = this.Sunrise_circle.reverse_direction,
                    unit_in_alignment = this.Sunrise_circle.unit_in_alignment,

                    position = this.Sunrise_circle.position,
                    visible = this.Sunrise_circle.visible,
                    show_level = this.Sunrise_circle.show_level,
                    type = this.Sunrise_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunset = null;
            if (this.Sunset != null)
            {
                Sunset = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunset.imageX,
                    imageY = this.Sunset.imageY,
                    space = this.Sunset.space,
                    angle = this.Sunset.angle,
                    zero = this.Sunset.zero,
                    align = this.Sunset.align,
                    img_First = this.Sunset.img_First,
                    unit = this.Sunset.unit,
                    imperial_unit = this.Sunset.imperial_unit,
                    icon = this.Sunset.icon,
                    iconPosX = this.Sunset.iconPosX,
                    iconPosY = this.Sunset.iconPosY,
                    negative_image = this.Sunset.negative_image,
                    invalid_image = this.Sunset.invalid_image,
                    dot_image = this.Sunset.dot_image,
                    follow = this.Sunset.follow,
                    alpha = this.Sunset.alpha,
                    icon_alpha = this.Sunset.icon_alpha,

                    position = this.Sunset.position,
                    visible = this.Sunset.visible,
                    show_level = this.Sunset.show_level,
                    type = this.Sunset.type,
                };
            }

            hmUI_widget_TEXT Sunset_Font = null;
            if (this.Sunset_Font != null)
            {
                Sunset_Font = new hmUI_widget_TEXT
                {
                    x = this.Sunset_Font.x,
                    y = this.Sunset_Font.y,
                    w = this.Sunset_Font.w,
                    h = this.Sunset_Font.h,
                    color = this.Sunset_Font.color,
                    color_2 = this.Sunset_Font.color_2,
                    use_color_2 = this.Sunset_Font.use_color_2,
                    align_h = this.Sunset_Font.align_h,
                    align_v = this.Sunset_Font.align_v,
                    text_size = this.Sunset_Font.text_size,
                    text_style = this.Sunset_Font.text_style,
                    line_space = this.Sunset_Font.line_space,
                    char_space = this.Sunset_Font.char_space,
                    font = this.Sunset_Font.font,
                    padding = this.Sunset_Font.padding,
                    unit_type = this.Sunset_Font.unit_type,
                    unit_string = this.Sunset_Font.unit_string,
                    unit_end = this.Sunset_Font.unit_end,
                    centreHorizontally = this.Sunset_Font.centreHorizontally,
                    centreVertically = this.Sunset_Font.centreVertically,
                    alpha = this.Sunset_Font.alpha,

                    use_text_circle = this.Sunset_Font.use_text_circle,
                    radius = this.Sunset_Font.radius,
                    start_angle = this.Sunset_Font.start_angle,
                    end_angle = this.Sunset_Font.end_angle,
                    mode = this.Sunset_Font.mode,

                    position = this.Sunset_Font.position,
                    visible = this.Sunset_Font.visible,
                    show_level = this.Sunset_Font.show_level,
                    type = this.Sunset_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunset_rotation = null;
            if (this.Sunset_rotation != null)
            {
                Sunset_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunset_rotation.imageX,
                    imageY = this.Sunset_rotation.imageY,
                    space = this.Sunset_rotation.space,
                    angle = this.Sunset_rotation.angle,
                    zero = this.Sunset_rotation.zero,
                    align = this.Sunset_rotation.align,
                    img_First = this.Sunset_rotation.img_First,
                    unit = this.Sunset_rotation.unit,
                    imperial_unit = this.Sunset_rotation.imperial_unit,
                    icon = this.Sunset_rotation.icon,
                    iconPosX = this.Sunset_rotation.iconPosX,
                    iconPosY = this.Sunset_rotation.iconPosY,
                    negative_image = this.Sunset_rotation.negative_image,
                    invalid_image = this.Sunset_rotation.invalid_image,
                    dot_image = this.Sunset_rotation.dot_image,
                    unit_in_alignment = this.Sunset_rotation.unit_in_alignment,
                    alpha = this.Sunset_rotation.alpha,
                    icon_alpha = this.Sunset_rotation.icon_alpha,

                    position = this.Sunset_rotation.position,
                    visible = this.Sunset_rotation.visible,
                    show_level = this.Sunset_rotation.show_level,
                    type = this.Sunset_rotation.type,
                };
            }

            Text_Circle Sunset_circle = null;
            if (this.Sunset_circle != null)
            {
                Sunset_circle = new Text_Circle
                {
                    circle_center_X = this.Sunset_circle.circle_center_X,
                    circle_center_Y = this.Sunset_circle.circle_center_Y,
                    radius = this.Sunset_circle.radius,
                    angle = this.Sunset_circle.angle,
                    char_space_angle = this.Sunset_circle.char_space_angle,
                    zero = this.Sunset_circle.zero,
                    img_First = this.Sunset_circle.img_First,
                    //image_width = this.Sunset_circle.image_width,
                    //image_height = this.Sunset_circle.image_height,
                    unit = this.Sunset_circle.unit,
                    //unit_width = this.Sunset_circle.unit_width,
                    imperial_unit = this.Sunset_circle.imperial_unit,
                    dot_image = this.Sunset_circle.dot_image,
                    //dot_image_width = this.Sunset_circle.dot_image_width,
                    error_image = this.Sunset_circle.error_image,
                    //error_width = this.Sunset_circle.error_width,
                    vertical_alignment = this.Sunset_circle.vertical_alignment,
                    horizontal_alignment = this.Sunset_circle.horizontal_alignment,
                    reverse_direction = this.Sunset_circle.reverse_direction,
                    unit_in_alignment = this.Sunset_circle.unit_in_alignment,

                    position = this.Sunset_circle.position,
                    visible = this.Sunset_circle.visible,
                    show_level = this.Sunset_circle.show_level,
                    type = this.Sunset_circle.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunset_Sunrise = null;
            if (this.Sunset_Sunrise != null)
            {
                Sunset_Sunrise = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunset_Sunrise.imageX,
                    imageY = this.Sunset_Sunrise.imageY,
                    space = this.Sunset_Sunrise.space,
                    angle = this.Sunset_Sunrise.angle,
                    zero = this.Sunset_Sunrise.zero,
                    align = this.Sunset_Sunrise.align,
                    img_First = this.Sunset_Sunrise.img_First,
                    unit = this.Sunset_Sunrise.unit,
                    imperial_unit = this.Sunset_Sunrise.imperial_unit,
                    icon = this.Sunset_Sunrise.icon,
                    iconPosX = this.Sunset_Sunrise.iconPosX,
                    iconPosY = this.Sunset_Sunrise.iconPosY,
                    negative_image = this.Sunset_Sunrise.negative_image,
                    invalid_image = this.Sunset_Sunrise.invalid_image,
                    dot_image = this.Sunset_Sunrise.dot_image,
                    follow = this.Sunset_Sunrise.follow,
                    alpha = this.Sunset_Sunrise.alpha,
                    icon_alpha = this.Sunset_Sunrise.icon_alpha,

                    position = this.Sunset_Sunrise.position,
                    visible = this.Sunset_Sunrise.visible,
                    show_level = this.Sunset_Sunrise.show_level,
                    type = this.Sunset_Sunrise.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementSunrise
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Sunrise = Sunrise,
                Sunrise_Font = Sunrise_Font,
                Sunrise_rotation = Sunrise_rotation,
                Sunrise_circle = Sunrise_circle,
                Sunset = Sunset,
                Sunset_Font = Sunset_Font,
                Sunset_rotation = Sunset_rotation,
                Sunset_circle = Sunset_circle,
                Sunset_Sunrise = Sunset_Sunrise,
                Pointer = Pointer,
                Icon = Icon,
            };
        }
    }

    public class ElementWind : ICloneable
    {
        public string elementName = "ElementWind";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Wind_Speed { get; set; }
        public hmUI_widget_TEXT Wind_Speed_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG_LEVEL Direction { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Wind_Speed = null;
            if (this.Wind_Speed != null)
            {
                Wind_Speed = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Wind_Speed.imageX,
                    imageY = this.Wind_Speed.imageY,
                    space = this.Wind_Speed.space,
                    angle = this.Wind_Speed.angle,
                    zero = this.Wind_Speed.zero,
                    align = this.Wind_Speed.align,
                    img_First = this.Wind_Speed.img_First,
                    unit = this.Wind_Speed.unit,
                    imperial_unit = this.Wind_Speed.imperial_unit,
                    icon = this.Wind_Speed.icon,
                    iconPosX = this.Wind_Speed.iconPosX,
                    iconPosY = this.Wind_Speed.iconPosY,
                    negative_image = this.Wind_Speed.negative_image,
                    invalid_image = this.Wind_Speed.invalid_image,
                    dot_image = this.Wind_Speed.dot_image,
                    follow = this.Wind_Speed.follow,
                    alpha = this.Wind_Speed.alpha,
                    icon_alpha = this.Wind_Speed.icon_alpha,

                    position = this.Wind_Speed.position,
                    visible = this.Wind_Speed.visible,
                    show_level = this.Wind_Speed.show_level,
                    type = this.Wind_Speed.type,
                };
            }

            hmUI_widget_TEXT Wind_Speed_Font = null;
            if (this.Wind_Speed_Font != null)
            {
                Wind_Speed_Font = new hmUI_widget_TEXT
                {
                    x = this.Wind_Speed_Font.x,
                    y = this.Wind_Speed_Font.y,
                    w = this.Wind_Speed_Font.w,
                    h = this.Wind_Speed_Font.h,
                    color = this.Wind_Speed_Font.color,
                    color_2 = this.Wind_Speed_Font.color_2,
                    use_color_2 = this.Wind_Speed_Font.use_color_2,
                    align_h = this.Wind_Speed_Font.align_h,
                    align_v = this.Wind_Speed_Font.align_v,
                    text_size = this.Wind_Speed_Font.text_size,
                    text_style = this.Wind_Speed_Font.text_style,
                    line_space = this.Wind_Speed_Font.line_space,
                    char_space = this.Wind_Speed_Font.char_space,
                    font = this.Wind_Speed_Font.font,
                    padding = this.Wind_Speed_Font.padding,
                    unit_type = this.Wind_Speed_Font.unit_type,
                    unit_string = this.Wind_Speed_Font.unit_string,
                    unit_end = this.Wind_Speed_Font.unit_end,
                    centreHorizontally = this.Wind_Speed_Font.centreHorizontally,
                    centreVertically = this.Wind_Speed_Font.centreVertically,
                    alpha = this.Wind_Speed_Font.alpha,

                    use_text_circle = this.Wind_Speed_Font.use_text_circle,
                    radius = this.Wind_Speed_Font.radius,
                    start_angle = this.Wind_Speed_Font.start_angle,
                    end_angle = this.Wind_Speed_Font.end_angle,
                    mode = this.Wind_Speed_Font.mode,

                    position = this.Wind_Speed_Font.position,
                    visible = this.Wind_Speed_Font.visible,
                    show_level = this.Wind_Speed_Font.show_level,
                    type = this.Wind_Speed_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG_LEVEL Direction = null;
            if (this.Direction != null)
            {
                Direction = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Direction.X,
                    Y = this.Direction.Y,
                    img_First = this.Direction.img_First,
                    image_length = this.Direction.image_length,
                    shortcut = this.Direction.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Direction.position,
                    visible = this.Direction.visible,
                    show_level = this.Direction.show_level,
                    type = this.Direction.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementWind
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Wind_Speed = Wind_Speed,
                Wind_Speed_Font = Wind_Speed_Font,
                Pointer = Pointer,
                Direction = Direction,
                Icon = Icon,
            };
        }
    }

    public class ElementMoon : ICloneable
    {
        public string elementName = "ElementMoon";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        //public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Sunrise { get; set; }
        public hmUI_widget_TEXT Sunrise_Font { get; set; }
        //public hmUI_widget_IMG_NUMBER Sunrise_rotation { get; set; }
        //public Text_Circle Sunrise_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Sunset { get; set; }
        public hmUI_widget_TEXT Sunset_Font { get; set; }
        //public hmUI_widget_IMG_NUMBER Sunset_rotation { get; set; }
        //public Text_Circle Sunset_circle { get; set; }
        public hmUI_widget_IMG_NUMBER Sunset_Sunrise { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            //hmUI_widget_IMG_PROGRESS Segments = null;
            //if (this.Segments != null)
            //{
            //    Segments = new hmUI_widget_IMG_PROGRESS
            //    {
            //        X = this.Segments.X,
            //        Y = this.Segments.Y,
            //        img_First = this.Segments.img_First,
            //        image_length = this.Segments.image_length,

            //        position = this.Segments.position,
            //        visible = this.Segments.visible,
            //        show_level = this.Segments.show_level,
            //        type = this.Segments.type,
            //    };
            //}

            hmUI_widget_IMG_NUMBER Sunrise = null;
            if (this.Sunrise != null)
            {
                Sunrise = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunrise.imageX,
                    imageY = this.Sunrise.imageY,
                    space = this.Sunrise.space,
                    angle = this.Sunrise.angle,
                    zero = this.Sunrise.zero,
                    align = this.Sunrise.align,
                    img_First = this.Sunrise.img_First,
                    unit = this.Sunrise.unit,
                    imperial_unit = this.Sunrise.imperial_unit,
                    icon = this.Sunrise.icon,
                    iconPosX = this.Sunrise.iconPosX,
                    iconPosY = this.Sunrise.iconPosY,
                    negative_image = this.Sunrise.negative_image,
                    invalid_image = this.Sunrise.invalid_image,
                    dot_image = this.Sunrise.dot_image,
                    follow = this.Sunrise.follow,
                    alpha = this.Sunrise.alpha,
                    icon_alpha = this.Sunrise.icon_alpha,

                    position = this.Sunrise.position,
                    visible = this.Sunrise.visible,
                    show_level = this.Sunrise.show_level,
                    type = this.Sunrise.type,
                };
            }

            hmUI_widget_TEXT Sunrise_Font = null;
            if (this.Sunrise_Font != null)
            {
                Sunrise_Font = new hmUI_widget_TEXT
                {
                    x = this.Sunrise_Font.x,
                    y = this.Sunrise_Font.y,
                    w = this.Sunrise_Font.w,
                    h = this.Sunrise_Font.h,
                    color = this.Sunrise_Font.color,
                    color_2 = this.Sunrise_Font.color_2,
                    use_color_2 = this.Sunrise_Font.use_color_2,
                    align_h = this.Sunrise_Font.align_h,
                    align_v = this.Sunrise_Font.align_v,
                    text_size = this.Sunrise_Font.text_size,
                    text_style = this.Sunrise_Font.text_style,
                    line_space = this.Sunrise_Font.line_space,
                    char_space = this.Sunrise_Font.char_space,
                    font = this.Sunrise_Font.font,
                    padding = this.Sunrise_Font.padding,
                    unit_type = this.Sunrise_Font.unit_type,
                    unit_string = this.Sunrise_Font.unit_string,
                    unit_end = this.Sunrise_Font.unit_end,
                    centreHorizontally = this.Sunrise_Font.centreHorizontally,
                    centreVertically = this.Sunrise_Font.centreVertically,
                    alpha = this.Sunrise_Font.alpha,

                    use_text_circle = this.Sunrise_Font.use_text_circle,
                    radius = this.Sunrise_Font.radius,
                    start_angle = this.Sunrise_Font.start_angle,
                    end_angle = this.Sunrise_Font.end_angle,
                    mode = this.Sunrise_Font.mode,

                    position = this.Sunrise_Font.position,
                    visible = this.Sunrise_Font.visible,
                    show_level = this.Sunrise_Font.show_level,
                    type = this.Sunrise_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunset = null;
            if (this.Sunset != null)
            {
                Sunset = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunset.imageX,
                    imageY = this.Sunset.imageY,
                    space = this.Sunset.space,
                    angle = this.Sunset.angle,
                    zero = this.Sunset.zero,
                    align = this.Sunset.align,
                    img_First = this.Sunset.img_First,
                    unit = this.Sunset.unit,
                    imperial_unit = this.Sunset.imperial_unit,
                    icon = this.Sunset.icon,
                    iconPosX = this.Sunset.iconPosX,
                    iconPosY = this.Sunset.iconPosY,
                    negative_image = this.Sunset.negative_image,
                    invalid_image = this.Sunset.invalid_image,
                    dot_image = this.Sunset.dot_image,
                    follow = this.Sunset.follow,
                    alpha = this.Sunset.alpha,
                    icon_alpha = this.Sunset.icon_alpha,

                    position = this.Sunset.position,
                    visible = this.Sunset.visible,
                    show_level = this.Sunset.show_level,
                    type = this.Sunset.type,
                };
            }

            hmUI_widget_TEXT Sunset_Font = null;
            if (this.Sunset_Font != null)
            {
                Sunset_Font = new hmUI_widget_TEXT
                {
                    x = this.Sunset_Font.x,
                    y = this.Sunset_Font.y,
                    w = this.Sunset_Font.w,
                    h = this.Sunset_Font.h,
                    color = this.Sunset_Font.color,
                    color_2 = this.Sunset_Font.color_2,
                    use_color_2 = this.Sunset_Font.use_color_2,
                    align_h = this.Sunset_Font.align_h,
                    align_v = this.Sunset_Font.align_v,
                    text_size = this.Sunset_Font.text_size,
                    text_style = this.Sunset_Font.text_style,
                    line_space = this.Sunset_Font.line_space,
                    char_space = this.Sunset_Font.char_space,
                    font = this.Sunset_Font.font,
                    padding = this.Sunset_Font.padding,
                    unit_type = this.Sunset_Font.unit_type,
                    unit_string = this.Sunset_Font.unit_string,
                    unit_end = this.Sunset_Font.unit_end,
                    centreHorizontally = this.Sunset_Font.centreHorizontally,
                    centreVertically = this.Sunset_Font.centreVertically,
                    alpha = this.Sunset_Font.alpha,

                    use_text_circle = this.Sunset_Font.use_text_circle,
                    radius = this.Sunset_Font.radius,
                    start_angle = this.Sunset_Font.start_angle,
                    end_angle = this.Sunset_Font.end_angle,
                    mode = this.Sunset_Font.mode,

                    position = this.Sunset_Font.position,
                    visible = this.Sunset_Font.visible,
                    show_level = this.Sunset_Font.show_level,
                    type = this.Sunset_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Sunset_Sunrise = null;
            if (this.Sunset_Sunrise != null)
            {
                Sunset_Sunrise = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Sunset_Sunrise.imageX,
                    imageY = this.Sunset_Sunrise.imageY,
                    space = this.Sunset_Sunrise.space,
                    angle = this.Sunset_Sunrise.angle,
                    zero = this.Sunset_Sunrise.zero,
                    align = this.Sunset_Sunrise.align,
                    img_First = this.Sunset_Sunrise.img_First,
                    unit = this.Sunset_Sunrise.unit,
                    imperial_unit = this.Sunset_Sunrise.imperial_unit,
                    icon = this.Sunset_Sunrise.icon,
                    iconPosX = this.Sunset_Sunrise.iconPosX,
                    iconPosY = this.Sunset_Sunrise.iconPosY,
                    negative_image = this.Sunset_Sunrise.negative_image,
                    invalid_image = this.Sunset_Sunrise.invalid_image,
                    dot_image = this.Sunset_Sunrise.dot_image,
                    follow = this.Sunset_Sunrise.follow,
                    alpha = this.Sunset_Sunrise.alpha,
                    icon_alpha = this.Sunset_Sunrise.icon_alpha,

                    position = this.Sunset_Sunrise.position,
                    visible = this.Sunset_Sunrise.visible,
                    show_level = this.Sunset_Sunrise.show_level,
                    type = this.Sunset_Sunrise.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementMoon
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                //Segments = Segments,
                Sunrise = Sunrise,
                Sunrise_Font = Sunrise_Font,
                //Sunrise_rotation = Sunrise_rotation,
                //Sunrise_circle = Sunrise_circle,
                Sunset = Sunset,
                Sunset_Font = Sunset_Font,
                //Sunset_rotation = Sunset_rotation,
                //Sunset_circle = Sunset_circle,
                Sunset_Sunrise = Sunset_Sunrise,
                Pointer = Pointer,
                Icon = Icon,
            };
        }
    }

    public class ElementCompass : ICloneable
    {
        public string elementName = "ElementCompass";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_NUMBER Text_rotation { get; set; }
        public Text_Circle Text_circle { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_NUMBER Text_rotation = null;
            if (this.Text_rotation != null)
            {
                Text_rotation = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Text_rotation.imageX,
                    imageY = this.Text_rotation.imageY,
                    space = this.Text_rotation.space,
                    angle = this.Text_rotation.angle,
                    zero = this.Text_rotation.zero,
                    align = this.Text_rotation.align,
                    img_First = this.Text_rotation.img_First,
                    unit = this.Text_rotation.unit,
                    imperial_unit = this.Text_rotation.imperial_unit,
                    icon = this.Text_rotation.icon,
                    iconPosX = this.Text_rotation.iconPosX,
                    iconPosY = this.Text_rotation.iconPosY,
                    negative_image = this.Text_rotation.negative_image,
                    invalid_image = this.Text_rotation.invalid_image,
                    dot_image = this.Text_rotation.dot_image,
                    unit_in_alignment = this.Text_rotation.unit_in_alignment,
                    alpha = this.Text_rotation.alpha,
                    icon_alpha = this.Text_rotation.icon_alpha,

                    position = this.Text_rotation.position,
                    visible = this.Text_rotation.visible,
                    show_level = this.Text_rotation.show_level,
                    type = this.Text_rotation.type,
                };
            }

            Text_Circle Text_circle = null;
            if (this.Text_circle != null)
            {
                Text_circle = new Text_Circle
                {
                    circle_center_X = this.Text_circle.circle_center_X,
                    circle_center_Y = this.Text_circle.circle_center_Y,
                    radius = this.Text_circle.radius,
                    angle = this.Text_circle.angle,
                    char_space_angle = this.Text_circle.char_space_angle,
                    zero = this.Text_circle.zero,
                    img_First = this.Text_circle.img_First,
                    unit = this.Text_circle.unit,
                    imperial_unit = this.Text_circle.imperial_unit,
                    dot_image = this.Text_circle.dot_image,
                    error_image = this.Text_circle.error_image,
                    //error_width = this.Text_circle.error_width,
                    vertical_alignment = this.Text_circle.vertical_alignment,
                    horizontal_alignment = this.Text_circle.horizontal_alignment,
                    reverse_direction = this.Text_circle.reverse_direction,
                    unit_in_alignment = this.Text_circle.unit_in_alignment,

                    position = this.Text_circle.position,
                    visible = this.Text_circle.visible,
                    show_level = this.Text_circle.show_level,
                    type = this.Text_circle.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementCompass
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Number = Number,
                Number_Font = Number_Font,
                Text_rotation = Text_rotation,
                Text_circle = Text_circle,
                Pointer = Pointer,
                Icon = Icon,
            };
        }
    }

    public class ElementAlarmClock : ICloneable
    {
        public string elementName = "ElementAlarmClock";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementAlarmClock
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = Number,
                Number_Font = Number_Font,
                Icon = Icon,
            };
        }
    }

    public class ElementTrainingLoad : ICloneable
    {
        public string elementName = "ElementTrainingLoad";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementTrainingLoad
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementVO2Max : ICloneable
    {
        public string elementName = "ElementVO2Max";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementVO2Max
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementAQI : ICloneable
    {
        public string elementName = "ElementAQI";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementAQI
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementBodyTemp : ICloneable
    {
        public string elementName = "ElementBodyTemp";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementBodyTemp
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = Number,
                Number_Font = Number_Font,
                Icon = Icon,
            };
        }
    }

    public class ElementFloor : ICloneable
    {
        public string elementName = "ElementFloor";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementFloor
            {
                elementName = this.elementName,
                visible = this.visible,

                Number = Number,
                Number_Font = Number_Font,
                Icon = Icon,
            };
        }
    }

    public class ElementReadiness : ICloneable
    {
        public string elementName = "ElementReadiness";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementReadiness
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementHRV : ICloneable
    {
        public string elementName = "ElementHRV";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementHRV
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Icon = Icon,
            };
        }
    }

    //public class ElementHRV : ICloneable
    //{
    //    public string elementName = "ElementHRV";

    //    ///// <summary>Позиция в наборе элементов</summary>
    //    //public int position = -1;

    //    /// <summary>Видимость элемента</summary>
    //    public bool visible = true;

    //    public hmUI_widget_IMG_NUMBER Number { get; set; }
    //    public hmUI_widget_TEXT Number_Font { get; set; }
    //    public hmUI_widget_IMG Icon { get; set; }

    //    public object Clone()
    //    {
    //        hmUI_widget_IMG_NUMBER Number = null;
    //        if (this.Number != null)
    //        {
    //            Number = new hmUI_widget_IMG_NUMBER
    //            {
    //                imageX = this.Number.imageX,
    //                imageY = this.Number.imageY,
    //                space = this.Number.space,
    //                angle = this.Number.angle,
    //                zero = this.Number.zero,
    //                align = this.Number.align,
    //                img_First = this.Number.img_First,
    //                unit = this.Number.unit,
    //                imperial_unit = this.Number.imperial_unit,
    //                icon = this.Number.icon,
    //                iconPosX = this.Number.iconPosX,
    //                iconPosY = this.Number.iconPosY,
    //                negative_image = this.Number.negative_image,
    //                invalid_image = this.Number.invalid_image,
    //                dot_image = this.Number.dot_image,
    //                follow = this.Number.follow,
    //                alpha = this.Number.alpha,
    //                icon_alpha = this.Number.icon_alpha,

    //                position = this.Number.position,
    //                visible = this.Number.visible,
    //                show_level = this.Number.show_level,
    //                type = this.Number.type,
    //            };
    //        }

    //        hmUI_widget_TEXT Number_Font = null;
    //        if (this.Number_Font != null)
    //        {
    //            Number_Font = new hmUI_widget_TEXT
    //            {
    //                x = this.Number_Font.x,
    //                y = this.Number_Font.y,
    //                w = this.Number_Font.w,
    //                h = this.Number_Font.h,
    //                color = this.Number_Font.color,
    //                color_2 = this.Number_Font.color_2,
    //                use_color_2 = this.Number_Font.use_color_2,
    //                align_h = this.Number_Font.align_h,
    //                align_v = this.Number_Font.align_v,
    //                text_size = this.Number_Font.text_size,
    //                text_style = this.Number_Font.text_style,
    //                line_space = this.Number_Font.line_space,
    //                char_space = this.Number_Font.char_space,
    //                font = this.Number_Font.font,
    //                padding = this.Number_Font.padding,
    //                unit_type = this.Number_Font.unit_type,
    //                unit_string = this.Number_Font.unit_string,
    //                unit_end = this.Number_Font.unit_end,
    //                centreHorizontally = this.Number_Font.centreHorizontally,
    //                centreVertically = this.Number_Font.centreVertically,
    //                alpha = this.Number_Font.alpha,

    //                use_text_circle = this.Number_Font.use_text_circle,
    //                radius = this.Number_Font.radius,
    //                start_angle = this.Number_Font.start_angle,
    //                end_angle = this.Number_Font.end_angle,
    //                mode = this.Number_Font.mode,

    //                position = this.Number_Font.position,
    //                visible = this.Number_Font.visible,
    //                show_level = this.Number_Font.show_level,
    //                type = this.Number_Font.type,
    //            };
    //        }

    //        hmUI_widget_IMG Icon = null;
    //        if (this.Icon != null)
    //        {
    //            Icon = new hmUI_widget_IMG
    //            {
    //                x = this.Icon.x,
    //                y = this.Icon.y,
    //                w = this.Icon.w,
    //                h = this.Icon.h,
    //                src = this.Icon.src,
    //                alpha = this.Icon.alpha,

    //                position = this.Icon.position,
    //                visible = this.Icon.visible,
    //                show_level = this.Icon.show_level,
    //            };
    //        }

    //        return new ElementHRV
    //        {
    //            elementName = this.elementName,
    //            visible = this.visible,

    //            Number = Number,
    //            Number_Font = Number_Font,
    //            Icon = Icon,
    //        };
    //    }
    //}

    public class ElementBioCharge : ICloneable
    {
        public string elementName = "ElementBioCharge";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_LEVEL Images { get; set; }
        public hmUI_widget_IMG_PROGRESS Segments { get; set; }
        public hmUI_widget_IMG_NUMBER Number { get; set; }
        public hmUI_widget_TEXT Number_Font { get; set; }
        public hmUI_widget_IMG_POINTER Pointer { get; set; }
        public Circle_Scale Circle_Scale { get; set; }
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG_LEVEL Images = null;
            if (this.Images != null)
            {
                Images = new hmUI_widget_IMG_LEVEL
                {
                    X = this.Images.X,
                    Y = this.Images.Y,
                    img_First = this.Images.img_First,
                    image_length = this.Images.image_length,
                    shortcut = this.Images.shortcut,
                    alpha = this.Images.alpha,

                    position = this.Images.position,
                    visible = this.Images.visible,
                    show_level = this.Images.show_level,
                    type = this.Images.type,
                };
            }

            hmUI_widget_IMG_PROGRESS Segments = null;
            if (this.Segments != null)
            {
                Segments = new hmUI_widget_IMG_PROGRESS
                {
                    X = this.Segments.X,
                    Y = this.Segments.Y,
                    img_First = this.Segments.img_First,
                    image_length = this.Segments.image_length,

                    position = this.Segments.position,
                    visible = this.Segments.visible,
                    show_level = this.Segments.show_level,
                    type = this.Segments.type,
                };
            }

            hmUI_widget_IMG_NUMBER Number = null;
            if (this.Number != null)
            {
                Number = new hmUI_widget_IMG_NUMBER
                {
                    imageX = this.Number.imageX,
                    imageY = this.Number.imageY,
                    space = this.Number.space,
                    angle = this.Number.angle,
                    zero = this.Number.zero,
                    align = this.Number.align,
                    img_First = this.Number.img_First,
                    unit = this.Number.unit,
                    imperial_unit = this.Number.imperial_unit,
                    icon = this.Number.icon,
                    iconPosX = this.Number.iconPosX,
                    iconPosY = this.Number.iconPosY,
                    negative_image = this.Number.negative_image,
                    invalid_image = this.Number.invalid_image,
                    dot_image = this.Number.dot_image,
                    follow = this.Number.follow,
                    alpha = this.Number.alpha,
                    icon_alpha = this.Number.icon_alpha,

                    position = this.Number.position,
                    visible = this.Number.visible,
                    show_level = this.Number.show_level,
                    type = this.Number.type,
                };
            }

            hmUI_widget_TEXT Number_Font = null;
            if (this.Number_Font != null)
            {
                Number_Font = new hmUI_widget_TEXT
                {
                    x = this.Number_Font.x,
                    y = this.Number_Font.y,
                    w = this.Number_Font.w,
                    h = this.Number_Font.h,
                    color = this.Number_Font.color,
                    color_2 = this.Number_Font.color_2,
                    use_color_2 = this.Number_Font.use_color_2,
                    align_h = this.Number_Font.align_h,
                    align_v = this.Number_Font.align_v,
                    text_size = this.Number_Font.text_size,
                    text_style = this.Number_Font.text_style,
                    line_space = this.Number_Font.line_space,
                    char_space = this.Number_Font.char_space,
                    font = this.Number_Font.font,
                    padding = this.Number_Font.padding,
                    unit_type = this.Number_Font.unit_type,
                    unit_string = this.Number_Font.unit_string,
                    unit_end = this.Number_Font.unit_end,
                    centreHorizontally = this.Number_Font.centreHorizontally,
                    centreVertically = this.Number_Font.centreVertically,
                    alpha = this.Number_Font.alpha,

                    use_text_circle = this.Number_Font.use_text_circle,
                    radius = this.Number_Font.radius,
                    start_angle = this.Number_Font.start_angle,
                    end_angle = this.Number_Font.end_angle,
                    mode = this.Number_Font.mode,

                    position = this.Number_Font.position,
                    visible = this.Number_Font.visible,
                    show_level = this.Number_Font.show_level,
                    type = this.Number_Font.type,
                };
            }

            hmUI_widget_IMG_POINTER Pointer = null;
            if (this.Pointer != null)
            {
                Pointer = new hmUI_widget_IMG_POINTER
                {
                    src = this.Pointer.src,
                    center_x = this.Pointer.center_x,
                    center_y = this.Pointer.center_y,
                    pos_x = this.Pointer.pos_x,
                    pos_y = this.Pointer.pos_y,
                    start_angle = this.Pointer.start_angle,
                    end_angle = this.Pointer.end_angle,
                    cover_path = this.Pointer.cover_path,
                    cover_x = this.Pointer.cover_x,
                    cover_y = this.Pointer.cover_y,
                    scale = this.Pointer.scale,
                    scale_x = this.Pointer.scale_x,
                    scale_y = this.Pointer.scale_y,

                    position = this.Pointer.position,
                    visible = this.Pointer.visible,
                    show_level = this.Pointer.show_level,
                    type = this.Pointer.type,
                };
            }

            Circle_Scale Circle_Scale = null;
            if (this.Circle_Scale != null)
            {
                Circle_Scale = new Circle_Scale
                {
                    center_x = this.Circle_Scale.center_x,
                    center_y = this.Circle_Scale.center_y,
                    start_angle = this.Circle_Scale.start_angle,
                    end_angle = this.Circle_Scale.end_angle,
                    color = this.Circle_Scale.color,
                    radius = this.Circle_Scale.radius,
                    line_width = this.Circle_Scale.line_width,
                    line_cap = this.Circle_Scale.line_cap,
                    mirror = this.Circle_Scale.mirror,
                    inversion = this.Circle_Scale.inversion,
                    src = this.Circle_Scale.src,
                    arc_type = this.Circle_Scale.arc_type,
                    alpha = this.Circle_Scale.alpha,

                    position = this.Circle_Scale.position,
                    visible = this.Circle_Scale.visible,
                    show_level = this.Circle_Scale.show_level,
                    type = this.Circle_Scale.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementBioCharge
            {
                elementName = this.elementName,
                visible = this.visible,

                Images = Images,
                Segments = Segments,
                Number = Number,
                Number_Font = Number_Font,
                Pointer = Pointer,
                Circle_Scale = Circle_Scale,
                Icon = Icon,
            };
        }
    }

    public class ElementSleep : ICloneable
    {
        public string elementName = "ElementSleep";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        /// <summary>Общие настройки виджета</summary>
        public SleepChartSettings SleepChartSettings { get; set; }

        ///// <summary>График сна</summary>
        //public ChartSleep ChartSleep { get; set; }

        ///// <summary>График пульса</summary>
        //public ChartHR ChartHR { get; set; }

        /// <summary>Время начала сна</summary>
        public hmUI_widget_TEXT StartSleep { get; set; }

        /// <summary>Время окончания сна</summary>
        public hmUI_widget_TEXT EndSleep { get; set; }

        /// <summary>Длительность сна (общая)</summary>
        public hmUI_widget_TEXT DurationSleep_total { get; set; }

        /// <summary>Длительность сна</summary>
        public hmUI_widget_TEXT DurationSleep { get; set; }

        /// <summary>Длительность пробуждений</summary>
        public hmUI_widget_TEXT WakeUp { get; set; }

        /// <summary>Число пробуждений</summary>
        public hmUI_widget_TEXT WakeUpCount { get; set; }

        /// <summary>Оценка сна</summary>
        public hmUI_widget_TEXT Score { get; set; }

        /// <summary>Иконка</summary>
        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {
            SleepChartSettings SleepChartSettings = null;
            if (this.SleepChartSettings != null)
            {
                SleepChartSettings = new SleepChartSettings
                {
                    X = this.SleepChartSettings.X,
                    Y = this.SleepChartSettings.Y,
                    Width = this.SleepChartSettings.Width,
                    Height = this.SleepChartSettings.Height,
                    Background = this.SleepChartSettings.Background,
                    //GraphFullScreen = this.SleepChartSettings.GraphFullScreen,
                    position = this.SleepChartSettings.position,
                    visible = this.SleepChartSettings.visible,

                    // SleepChart
                    useSleepChart = this.SleepChartSettings.useSleepChart,
                    DEEP_STAGE_color = this.SleepChartSettings.DEEP_STAGE_color,
                    LIGHT_STAGE_color = this.SleepChartSettings.LIGHT_STAGE_color,
                    REM_STAGE_color = this.SleepChartSettings.REM_STAGE_color,
                    WAKE_STAGE_color = this.SleepChartSettings.WAKE_STAGE_color,
                    Radius = this.SleepChartSettings.Radius,

                    // HRChart
                    useHRChart = this.SleepChartSettings.useHRChart,
                    HR_color = this.SleepChartSettings.HR_color,
                    HR_lineWidth = this.SleepChartSettings.HR_lineWidth,
                };
            }

            //ChartSleep ChartSleep = null;
            //if (this.ChartSleep != null)
            //{
            //    ChartSleep = new ChartSleep
            //    {
            //        DEEP_STAGE_color = this.ChartSleep.DEEP_STAGE_color,
            //        LIGHT_STAGE_color = this.ChartSleep.LIGHT_STAGE_color,
            //        REM_STAGE_color = this.ChartSleep.REM_STAGE_color,
            //        WAKE_STAGE_color = this.ChartSleep.WAKE_STAGE_color,

            //        position = this.ChartSleep.position,
            //        visible = this.ChartSleep.visible,
            //    };
            //}

            //ChartHR ChartHR = null;
            //if (this.ChartHR != null)
            //{
            //    ChartHR = new ChartHR
            //    {
            //        color = this.ChartHR.color,
            //        lineWidth = this.ChartHR.lineWidth,

            //        position = this.ChartHR.position,
            //        visible = this.ChartHR.visible,
            //    };
            //}

            hmUI_widget_TEXT StartSleep = null;
            if (this.StartSleep != null)
            {
                StartSleep = new hmUI_widget_TEXT
                {
                    x = this.StartSleep.x,
                    y = this.StartSleep.y,
                    w = this.StartSleep.w,
                    h = this.StartSleep.h,
                    color = this.StartSleep.color,
                    color_2 = this.StartSleep.color_2,
                    use_color_2 = this.StartSleep.use_color_2,
                    align_h = this.StartSleep.align_h,
                    align_v = this.StartSleep.align_v,
                    text_size = this.StartSleep.text_size,
                    text_style = this.StartSleep.text_style,
                    line_space = this.StartSleep.line_space,
                    char_space = this.StartSleep.char_space,
                    font = this.StartSleep.font,
                    padding = this.StartSleep.padding,
                    unit_type = this.StartSleep.unit_type,
                    unit_string = this.StartSleep.unit_string,
                    unit_end = this.StartSleep.unit_end,
                    centreHorizontally = this.StartSleep.centreHorizontally,
                    centreVertically = this.StartSleep.centreVertically,
                    alpha = this.StartSleep.alpha,

                    use_text_circle = this.StartSleep.use_text_circle,
                    radius = this.StartSleep.radius,
                    start_angle = this.StartSleep.start_angle,
                    end_angle = this.StartSleep.end_angle,
                    mode = this.StartSleep.mode,

                    position = this.StartSleep.position,
                    visible = this.StartSleep.visible,
                    show_level = this.StartSleep.show_level,
                    type = this.StartSleep.type,
                };
            }

            hmUI_widget_TEXT EndSleep = null;
            if (this.EndSleep != null)
            {
                EndSleep = new hmUI_widget_TEXT
                {
                    x = this.EndSleep.x,
                    y = this.EndSleep.y,
                    w = this.EndSleep.w,
                    h = this.EndSleep.h,
                    color = this.EndSleep.color,
                    color_2 = this.EndSleep.color_2,
                    use_color_2 = this.EndSleep.use_color_2,
                    align_h = this.EndSleep.align_h,
                    align_v = this.EndSleep.align_v,
                    text_size = this.EndSleep.text_size,
                    text_style = this.EndSleep.text_style,
                    line_space = this.EndSleep.line_space,
                    char_space = this.EndSleep.char_space,
                    font = this.EndSleep.font,
                    padding = this.EndSleep.padding,
                    unit_type = this.EndSleep.unit_type,
                    unit_string = this.EndSleep.unit_string,
                    unit_end = this.EndSleep.unit_end,
                    centreHorizontally = this.EndSleep.centreHorizontally,
                    centreVertically = this.EndSleep.centreVertically,
                    alpha = this.EndSleep.alpha,

                    use_text_circle = this.EndSleep.use_text_circle,
                    radius = this.EndSleep.radius,
                    start_angle = this.EndSleep.start_angle,
                    end_angle = this.EndSleep.end_angle,
                    mode = this.EndSleep.mode,

                    position = this.EndSleep.position,
                    visible = this.EndSleep.visible,
                    show_level = this.EndSleep.show_level,
                    type = this.EndSleep.type,
                };
            }

            hmUI_widget_TEXT DurationSleep_total = null;
            if (this.DurationSleep_total != null)
            {
                DurationSleep_total = new hmUI_widget_TEXT
                {
                    x = this.DurationSleep_total.x,
                    y = this.DurationSleep_total.y,
                    w = this.DurationSleep_total.w,
                    h = this.DurationSleep_total.h,
                    color = this.DurationSleep_total.color,
                    color_2 = this.DurationSleep_total.color_2,
                    use_color_2 = this.DurationSleep_total.use_color_2,
                    align_h = this.DurationSleep_total.align_h,
                    align_v = this.DurationSleep_total.align_v,
                    text_size = this.DurationSleep_total.text_size,
                    text_style = this.DurationSleep_total.text_style,
                    line_space = this.DurationSleep_total.line_space,
                    char_space = this.DurationSleep_total.char_space,
                    font = this.DurationSleep_total.font,
                    padding = this.DurationSleep_total.padding,
                    unit_type = this.DurationSleep_total.unit_type,
                    unit_string = this.DurationSleep_total.unit_string,
                    unit_end = this.DurationSleep_total.unit_end,
                    centreHorizontally = this.DurationSleep_total.centreHorizontally,
                    centreVertically = this.DurationSleep_total.centreVertically,
                    alpha = this.DurationSleep_total.alpha,

                    use_text_circle = this.DurationSleep_total.use_text_circle,
                    radius = this.DurationSleep_total.radius,
                    start_angle = this.DurationSleep_total.start_angle,
                    end_angle = this.DurationSleep_total.end_angle,
                    mode = this.DurationSleep_total.mode,

                    position = this.DurationSleep_total.position,
                    visible = this.DurationSleep_total.visible,
                    show_level = this.DurationSleep_total.show_level,
                    type = this.DurationSleep_total.type,
                };
            }

            hmUI_widget_TEXT DurationSleep = null;
            if (this.DurationSleep != null)
            {
                DurationSleep = new hmUI_widget_TEXT
                {
                    x = this.DurationSleep.x,
                    y = this.DurationSleep.y,
                    w = this.DurationSleep.w,
                    h = this.DurationSleep.h,
                    color = this.DurationSleep.color,
                    color_2 = this.DurationSleep.color_2,
                    use_color_2 = this.DurationSleep.use_color_2,
                    align_h = this.DurationSleep.align_h,
                    align_v = this.DurationSleep.align_v,
                    text_size = this.DurationSleep.text_size,
                    text_style = this.DurationSleep.text_style,
                    line_space = this.DurationSleep.line_space,
                    char_space = this.DurationSleep.char_space,
                    font = this.DurationSleep.font,
                    padding = this.DurationSleep.padding,
                    unit_type = this.DurationSleep.unit_type,
                    unit_string = this.DurationSleep.unit_string,
                    unit_end = this.DurationSleep.unit_end,
                    centreHorizontally = this.DurationSleep.centreHorizontally,
                    centreVertically = this.DurationSleep.centreVertically,
                    alpha = this.DurationSleep.alpha,

                    use_text_circle = this.DurationSleep.use_text_circle,
                    radius = this.DurationSleep.radius,
                    start_angle = this.DurationSleep.start_angle,
                    end_angle = this.DurationSleep.end_angle,
                    mode = this.DurationSleep.mode,

                    position = this.DurationSleep.position,
                    visible = this.DurationSleep.visible,
                    show_level = this.DurationSleep.show_level,
                    type = this.DurationSleep.type,
                };
            }

            hmUI_widget_TEXT WakeUp = null;
            if (this.WakeUp != null)
            {
                WakeUp = new hmUI_widget_TEXT
                {
                    x = this.WakeUp.x,
                    y = this.WakeUp.y,
                    w = this.WakeUp.w,
                    h = this.WakeUp.h,
                    color = this.WakeUp.color,
                    color_2 = this.WakeUp.color_2,
                    use_color_2 = this.WakeUp.use_color_2,
                    align_h = this.WakeUp.align_h,
                    align_v = this.WakeUp.align_v,
                    text_size = this.WakeUp.text_size,
                    text_style = this.WakeUp.text_style,
                    line_space = this.WakeUp.line_space,
                    char_space = this.WakeUp.char_space,
                    font = this.WakeUp.font,
                    padding = this.WakeUp.padding,
                    unit_type = this.WakeUp.unit_type,
                    unit_string = this.WakeUp.unit_string,
                    unit_end = this.WakeUp.unit_end,
                    centreHorizontally = this.WakeUp.centreHorizontally,
                    centreVertically = this.WakeUp.centreVertically,
                    alpha = this.WakeUp.alpha,

                    use_text_circle = this.WakeUp.use_text_circle,
                    radius = this.WakeUp.radius,
                    start_angle = this.WakeUp.start_angle,
                    end_angle = this.WakeUp.end_angle,
                    mode = this.WakeUp.mode,

                    position = this.WakeUp.position,
                    visible = this.WakeUp.visible,
                    show_level = this.WakeUp.show_level,
                    type = this.WakeUp.type,
                };
            }

            hmUI_widget_TEXT WakeUpCount = null;
            if (this.WakeUpCount != null)
            {
                WakeUpCount = new hmUI_widget_TEXT
                {
                    x = this.WakeUpCount.x,
                    y = this.WakeUpCount.y,
                    w = this.WakeUpCount.w,
                    h = this.WakeUpCount.h,
                    color = this.WakeUpCount.color,
                    color_2 = this.WakeUpCount.color_2,
                    use_color_2 = this.WakeUpCount.use_color_2,
                    align_h = this.WakeUpCount.align_h,
                    align_v = this.WakeUpCount.align_v,
                    text_size = this.WakeUpCount.text_size,
                    text_style = this.WakeUpCount.text_style,
                    line_space = this.WakeUpCount.line_space,
                    char_space = this.WakeUpCount.char_space,
                    font = this.WakeUpCount.font,
                    padding = this.WakeUpCount.padding,
                    unit_type = this.WakeUpCount.unit_type,
                    unit_string = this.WakeUpCount.unit_string,
                    unit_end = this.WakeUpCount.unit_end,
                    centreHorizontally = this.WakeUpCount.centreHorizontally,
                    centreVertically = this.WakeUpCount.centreVertically,
                    alpha = this.WakeUpCount.alpha,

                    use_text_circle = this.WakeUpCount.use_text_circle,
                    radius = this.WakeUpCount.radius,
                    start_angle = this.WakeUpCount.start_angle,
                    end_angle = this.WakeUpCount.end_angle,
                    mode = this.WakeUpCount.mode,

                    position = this.WakeUpCount.position,
                    visible = this.WakeUpCount.visible,
                    show_level = this.WakeUpCount.show_level,
                    type = this.WakeUpCount.type,
                };
            }

            hmUI_widget_TEXT Score = null;
            if (this.Score != null)
            {
                Score = new hmUI_widget_TEXT
                {
                    x = this.Score.x,
                    y = this.Score.y,
                    w = this.Score.w,
                    h = this.Score.h,
                    color = this.Score.color,
                    color_2 = this.Score.color_2,
                    use_color_2 = this.Score.use_color_2,
                    align_h = this.Score.align_h,
                    align_v = this.Score.align_v,
                    text_size = this.Score.text_size,
                    text_style = this.Score.text_style,
                    line_space = this.Score.line_space,
                    char_space = this.Score.char_space,
                    font = this.Score.font,
                    padding = this.Score.padding,
                    unit_type = this.Score.unit_type,
                    unit_string = this.Score.unit_string,
                    unit_end = this.Score.unit_end,
                    centreHorizontally = this.Score.centreHorizontally,
                    centreVertically = this.Score.centreVertically,
                    alpha = this.Score.alpha,

                    use_text_circle = this.Score.use_text_circle,
                    radius = this.Score.radius,
                    start_angle = this.Score.start_angle,
                    end_angle = this.Score.end_angle,
                    mode = this.Score.mode,

                    position = this.Score.position,
                    visible = this.Score.visible,
                    show_level = this.Score.show_level,
                    type = this.Score.type,
                };
            }

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementSleep
            {
                elementName = this.elementName,
                visible = this.visible,

                SleepChartSettings = SleepChartSettings,
                //ChartSleep = ChartSleep,
                //ChartHR = ChartHR,
                StartSleep = StartSleep,
                EndSleep = EndSleep,
                DurationSleep_total = DurationSleep_total,
                DurationSleep = DurationSleep,
                WakeUp = WakeUp,
                WakeUpCount = WakeUpCount,
                Score = Score,
                Icon = Icon,
            };
        }
    }

    public class ElementTextWidgets
    {
        public string elementName = "ElementTextWidgets";

        public List<hmUI_widget_TEXT> Text { get; set; }

        /// <summary>Использование элемента</summary>
        public bool visible = true;
    }

    /// <summary>Набор из нескольких изображений</summary>
    public class ElementImages : ICloneable
    {
        public string elementName = "ElementImages";

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        /// <summary>Список изображений</summary>
        public List<hmUI_widget_IMG> Images { get; set; }

        public static hmUI_widget_IMG CopyImage(hmUI_widget_IMG img)
        {
            if (img == null) return null;
            return new hmUI_widget_IMG
            {
                x = img.x,
                auto_scale = img.auto_scale,
                y = img.y,
                w = img.w,
                h = img.h,
                src = img.src,
                alpha = img.alpha,

                position = img.position,
                visible = img.visible,
                show_level = img.show_level,
            };
        }

        public object Clone()
        {
            List<hmUI_widget_IMG> images = null;
            if (this.Images != null)
            {
                images = new List<hmUI_widget_IMG>();
                foreach (hmUI_widget_IMG img in this.Images) images.Add(CopyImage(img));
            }

            return new ElementImages
            {
                elementName = this.elementName,
                visible = this.visible,
                Images = images,
            };
        }
    }

    public class ElementImage : ICloneable
    {
        public string elementName = "ElementImage";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG Icon { get; set; }

        public object Clone()
        {

            hmUI_widget_IMG Icon = null;
            if (this.Icon != null)
            {
                Icon = new hmUI_widget_IMG
                {
                    x = this.Icon.x,
                    auto_scale = this.Icon.auto_scale,
                    y = this.Icon.y,
                    w = this.Icon.w,
                    h = this.Icon.h,
                    src = this.Icon.src,
                    alpha = this.Icon.alpha,

                    position = this.Icon.position,
                    visible = this.Icon.visible,
                    show_level = this.Icon.show_level,
                };
            }

            return new ElementImage
            {
                elementName = this.elementName,
                visible = this.visible,

                Icon = Icon,
            };
        }
    }

    public class ElementScript
    {
        public string elementName = "ElementScript";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Использование скриптов</summary>
        public bool enable = true;

        public bool user_functions;
        public bool user_script_start;
        public bool user_script;
        public bool user_script_beforeShortcuts;
        public bool user_script_end;
        public bool resume_call;
        public bool pause_call;

    }



    public class ElementAnimation : ICloneable
    {
        public string elementName = "ElementAnimation";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG_ANIM_List Frame_Animation_List { get; set; }
        public Motion_Animation_List Motion_Animation_List { get; set; }
        public Rotate_Animation_List Rotate_Animation_List { get; set; }

        public object Clone()
        {
            hmUI_widget_IMG_ANIM_List Frame_Animation_list = null;
            if (this.Frame_Animation_List != null) 
                Frame_Animation_list = (hmUI_widget_IMG_ANIM_List)this.Frame_Animation_List.Clone();

            Motion_Animation_List Motion_Animation_list = null;
            if (this.Motion_Animation_List != null)
                Motion_Animation_List = (Motion_Animation_List)this.Motion_Animation_List.Clone();

            Rotate_Animation_List Rotate_Animation_list = null;
            if (this.Rotate_Animation_List != null)
                Rotate_Animation_List = (Rotate_Animation_List)this.Rotate_Animation_List.Clone();


            return new ElementAnimation
            {
                elementName = this.elementName,
                visible = this.visible,

                Frame_Animation_List = Frame_Animation_list,
                Motion_Animation_List = Motion_Animation_list,
                Rotate_Animation_List = Rotate_Animation_list,
            };
        }


    }


    public class EditableElements
    {
        /// <summary>Выбраная зона</summary>
        public int selected_zone = -1;
        public List<WATCHFACE_EDIT_GROUP> Watchface_edit_group { get; set; }
        public string mask { get; set; } //100%mask
        public string fg_mask { get; set; } //70%mask

        /// <summary>Отображать элементы в режиме АОД</summary>
        public bool AOD_show { get; set; } = false;

        /// <summary>Отображать элементы перед остальными</summary>
        public bool display_first { get; set; } = false;

        /// <summary>Отображать в режиме редактирования</summary>
        public bool showEeditMode { get; set; } = false;

        /// <summary>Видимость элемента</summary>
        public bool visible = false;
    }

    public class DisconnectAlert
    {
        /// <summary>Оповещение при разрыве связи</summary>
        public BluetoothStateAlert BluetoothOff { get; set; }

        /// <summary>Оповещение при востановление связи</summary>
        public BluetoothStateAlert BluetoothOn { get; set; }

        /// <summary>Использование элемента</summary>
        public bool enable = true;
    }

    public class RepeatAlert
    {
        public PeriodicAlert EveryHour { get; set; }
        public PeriodicAlert RepeatingAlert { get; set; }

        /// <summary>Использование элемента</summary>
        public bool enable = true;
    }

    public class TopImage
    {
        public string elementName = "TopImage";

        ///// <summary>Позиция в наборе элементов</summary>
        //public int position = -1;

        /// <summary>Видимость элемента</summary>
        public bool visible = true;

        public hmUI_widget_IMG Icon { get; set; }

        /// <summary>Отображать изображение на эеране АОД</summary>
        public bool showInAOD = false;
    }

    public class ElementButtons
    {
        public List<Button> Button { get; set; }

        /// <summary>Использование элемента</summary>
        public bool enable = true;
    }

    public class ElementSwitchBackground
    {
        /// <summary>Кнопка для переключения</summary>
        public Button Button { get; set; }

        /// <summary>Список изображений для фона</summary>
        public List<string> bg_list { get; set; }

        /// <summary>Список сообщений при переключении</summary>
        public List<string> toast_list { get; set; }

        /// <summary>Номер выбраного изображения</summary>
        public bool use_crown { get; set; } = false;

        /// <summary>Номер выбраного изображения</summary>
        public bool use_in_AOD { get; set; } = false;

        /// <summary>Вибрация при переключении</summary>
        public bool vibro { get; set; } = false;

        /// <summary>Номер выбраного изображения</summary>
        public int select_index { get; set; } = 0;

        /// <summary>Использование элемента</summary>
        public bool enable = true;
    }

    public class ElementSwitchBG_Color
    {
        /// <summary>Кнопка для переключения</summary>
        public Button Button { get; set; }

        /// <summary>Список цветов для фона</summary>
        public List<string> color_list { get; set; }

        /// <summary>Список сообщений при переключении</summary>
        public List<string> toast_list { get; set; }

        /// <summary>Номер выбраного изображения</summary>
        public bool use_crown { get; set; } = false;

        /// <summary>Номер выбраного изображения</summary>
        public bool use_in_AOD { get; set; } = false;

        /// <summary>Вибрация при переключении</summary>
        public bool vibro { get; set; } = false;

        /// <summary>Номер выбраного изображения</summary>
        public int select_index { get; set; } = 0;

        /// <summary>Использование элемента</summary>
        public bool enable = true;
    }

}


