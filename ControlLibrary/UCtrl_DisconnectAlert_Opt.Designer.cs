namespace ControlLibrary
{
    partial class UCtrl_DisconnectAlert_Opt
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCtrl_DisconnectAlert_Opt));
            this.groupBox_disconnect = new System.Windows.Forms.GroupBox();
            this.textBox_disconnect_toast_text = new System.Windows.Forms.TextBox();
            this.checkBox_disconnect_toast = new System.Windows.Forms.CheckBox();
            this.comboBox_disconnect_vibrate_type = new System.Windows.Forms.ComboBox();
            this.label_disconnect_vibrate = new System.Windows.Forms.Label();
            this.checkBox_disconnect_vibrate = new System.Windows.Forms.CheckBox();
            this.groupBox_connect = new System.Windows.Forms.GroupBox();
            this.textBox_connect_toast_text = new System.Windows.Forms.TextBox();
            this.checkBox_connect_toast = new System.Windows.Forms.CheckBox();
            this.comboBox_connect_vibrate_type = new System.Windows.Forms.ComboBox();
            this.label_connect_vibrate = new System.Windows.Forms.Label();
            this.checkBox_connect_vibrate = new System.Windows.Forms.CheckBox();
            this.label_hint = new System.Windows.Forms.Label();
            this.groupBox_disconnect.SuspendLayout();
            this.groupBox_connect.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox_disconnect
            // 
            resources.ApplyResources(this.groupBox_disconnect, "groupBox_disconnect");
            this.groupBox_disconnect.Controls.Add(this.textBox_disconnect_toast_text);
            this.groupBox_disconnect.Controls.Add(this.checkBox_disconnect_toast);
            this.groupBox_disconnect.Controls.Add(this.comboBox_disconnect_vibrate_type);
            this.groupBox_disconnect.Controls.Add(this.label_disconnect_vibrate);
            this.groupBox_disconnect.Controls.Add(this.checkBox_disconnect_vibrate);
            this.groupBox_disconnect.Name = "groupBox_disconnect";
            this.groupBox_disconnect.TabStop = false;
            this.groupBox_disconnect.Paint += new System.Windows.Forms.PaintEventHandler(this.groupBox_Paint);
            // 
            // textBox_disconnect_toast_text
            // 
            resources.ApplyResources(this.textBox_disconnect_toast_text, "textBox_disconnect_toast_text");
            this.textBox_disconnect_toast_text.Name = "textBox_disconnect_toast_text";
            this.textBox_disconnect_toast_text.TextChanged += new System.EventHandler(this.textBox_TextChanged);
            // 
            // checkBox_disconnect_toast
            // 
            resources.ApplyResources(this.checkBox_disconnect_toast, "checkBox_disconnect_toast");
            this.checkBox_disconnect_toast.Name = "checkBox_disconnect_toast";
            this.checkBox_disconnect_toast.UseVisualStyleBackColor = true;
            this.checkBox_disconnect_toast.CheckedChanged += new System.EventHandler(this.checkBox_CheckedChanged);
            this.checkBox_disconnect_toast.CheckStateChanged += new System.EventHandler(this.checkBox_disconnect_toast_CheckStateChanged);
            // 
            // comboBox_disconnect_vibrate_type
            // 
            resources.ApplyResources(this.comboBox_disconnect_vibrate_type, "comboBox_disconnect_vibrate_type");
            this.comboBox_disconnect_vibrate_type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_disconnect_vibrate_type.DropDownWidth = 170;
            this.comboBox_disconnect_vibrate_type.FormattingEnabled = true;
            this.comboBox_disconnect_vibrate_type.Items.AddRange(new object[] {
            resources.GetString("comboBox_disconnect_vibrate_type.Items"),
            resources.GetString("comboBox_disconnect_vibrate_type.Items1"),
            resources.GetString("comboBox_disconnect_vibrate_type.Items2"),
            resources.GetString("comboBox_disconnect_vibrate_type.Items3")});
            this.comboBox_disconnect_vibrate_type.Name = "comboBox_disconnect_vibrate_type";
            this.comboBox_disconnect_vibrate_type.SelectedIndexChanged += new System.EventHandler(this.comboBox_SelectedIndexChanged);
            // 
            // label_disconnect_vibrate
            // 
            resources.ApplyResources(this.label_disconnect_vibrate, "label_disconnect_vibrate");
            this.label_disconnect_vibrate.Name = "label_disconnect_vibrate";
            // 
            // checkBox_disconnect_vibrate
            // 
            resources.ApplyResources(this.checkBox_disconnect_vibrate, "checkBox_disconnect_vibrate");
            this.checkBox_disconnect_vibrate.Name = "checkBox_disconnect_vibrate";
            this.checkBox_disconnect_vibrate.UseVisualStyleBackColor = true;
            this.checkBox_disconnect_vibrate.CheckedChanged += new System.EventHandler(this.checkBox_CheckedChanged);
            this.checkBox_disconnect_vibrate.CheckStateChanged += new System.EventHandler(this.checkBox_disconnect_vibrate_CheckStateChanged);
            // 
            // groupBox_connect
            // 
            resources.ApplyResources(this.groupBox_connect, "groupBox_connect");
            this.groupBox_connect.Controls.Add(this.textBox_connect_toast_text);
            this.groupBox_connect.Controls.Add(this.checkBox_connect_toast);
            this.groupBox_connect.Controls.Add(this.comboBox_connect_vibrate_type);
            this.groupBox_connect.Controls.Add(this.label_connect_vibrate);
            this.groupBox_connect.Controls.Add(this.checkBox_connect_vibrate);
            this.groupBox_connect.Name = "groupBox_connect";
            this.groupBox_connect.TabStop = false;
            this.groupBox_connect.Paint += new System.Windows.Forms.PaintEventHandler(this.groupBox_Paint);
            // 
            // textBox_connect_toast_text
            // 
            resources.ApplyResources(this.textBox_connect_toast_text, "textBox_connect_toast_text");
            this.textBox_connect_toast_text.Name = "textBox_connect_toast_text";
            this.textBox_connect_toast_text.TextChanged += new System.EventHandler(this.textBox_TextChanged);
            // 
            // checkBox_connect_toast
            // 
            resources.ApplyResources(this.checkBox_connect_toast, "checkBox_connect_toast");
            this.checkBox_connect_toast.Name = "checkBox_connect_toast";
            this.checkBox_connect_toast.UseVisualStyleBackColor = true;
            this.checkBox_connect_toast.CheckedChanged += new System.EventHandler(this.checkBox_CheckedChanged);
            this.checkBox_connect_toast.CheckStateChanged += new System.EventHandler(this.checkBox_connect_toast_CheckStateChanged);
            // 
            // comboBox_connect_vibrate_type
            // 
            resources.ApplyResources(this.comboBox_connect_vibrate_type, "comboBox_connect_vibrate_type");
            this.comboBox_connect_vibrate_type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_connect_vibrate_type.DropDownWidth = 170;
            this.comboBox_connect_vibrate_type.FormattingEnabled = true;
            this.comboBox_connect_vibrate_type.Items.AddRange(new object[] {
            resources.GetString("comboBox_connect_vibrate_type.Items"),
            resources.GetString("comboBox_connect_vibrate_type.Items1"),
            resources.GetString("comboBox_connect_vibrate_type.Items2"),
            resources.GetString("comboBox_connect_vibrate_type.Items3")});
            this.comboBox_connect_vibrate_type.Name = "comboBox_connect_vibrate_type";
            this.comboBox_connect_vibrate_type.SelectedIndexChanged += new System.EventHandler(this.comboBox_SelectedIndexChanged);
            // 
            // label_connect_vibrate
            // 
            resources.ApplyResources(this.label_connect_vibrate, "label_connect_vibrate");
            this.label_connect_vibrate.Name = "label_connect_vibrate";
            // 
            // checkBox_connect_vibrate
            // 
            resources.ApplyResources(this.checkBox_connect_vibrate, "checkBox_connect_vibrate");
            this.checkBox_connect_vibrate.Name = "checkBox_connect_vibrate";
            this.checkBox_connect_vibrate.UseVisualStyleBackColor = true;
            this.checkBox_connect_vibrate.CheckedChanged += new System.EventHandler(this.checkBox_CheckedChanged);
            this.checkBox_connect_vibrate.CheckStateChanged += new System.EventHandler(this.checkBox_connect_vibrate_CheckStateChanged);
            // 
            // label_hint
            // 
            resources.ApplyResources(this.label_hint, "label_hint");
            this.label_hint.Name = "label_hint";
            // 
            // UCtrl_DisconnectAlert_Opt
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label_hint);
            this.Controls.Add(this.groupBox_connect);
            this.Controls.Add(this.groupBox_disconnect);
            this.Name = "UCtrl_DisconnectAlert_Opt";
            this.groupBox_disconnect.ResumeLayout(false);
            this.groupBox_disconnect.PerformLayout();
            this.groupBox_connect.ResumeLayout(false);
            this.groupBox_connect.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_disconnect;
        private System.Windows.Forms.Label label_disconnect_vibrate;
        private System.Windows.Forms.ComboBox comboBox_disconnect_vibrate_type;
        private System.Windows.Forms.GroupBox groupBox_connect;
        private System.Windows.Forms.ComboBox comboBox_connect_vibrate_type;
        private System.Windows.Forms.Label label_connect_vibrate;
        private System.Windows.Forms.Label label_hint;
        public System.Windows.Forms.CheckBox checkBox_disconnect_vibrate;
        public System.Windows.Forms.TextBox textBox_disconnect_toast_text;
        public System.Windows.Forms.CheckBox checkBox_disconnect_toast;
        public System.Windows.Forms.TextBox textBox_connect_toast_text;
        public System.Windows.Forms.CheckBox checkBox_connect_toast;
        public System.Windows.Forms.CheckBox checkBox_connect_vibrate;
    }
}
