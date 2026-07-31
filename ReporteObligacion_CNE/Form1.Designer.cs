namespace ReporteObligacion_CNE
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_JsonFilePath = new TextBox();
            btn_SeleccionarJson = new Button();
            txt_cerFilePath = new TextBox();
            txt_password = new TextBox();
            txt_Respuesta = new TextBox();
            txt_keyFilePath = new TextBox();
            btn_SeleccionCer = new Button();
            btn_SeleccionarKey = new Button();
            txt_permiso = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            btn_Enviar = new Button();
            label6 = new Label();
            openFileDialog1 = new OpenFileDialog();
            openFileDialog2 = new OpenFileDialog();
            openFileDialog3 = new OpenFileDialog();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_JsonFilePath
            // 
            txt_JsonFilePath.Location = new Point(26, 49);
            txt_JsonFilePath.Name = "txt_JsonFilePath";
            txt_JsonFilePath.Size = new Size(473, 23);
            txt_JsonFilePath.TabIndex = 1;
            // 
            // btn_SeleccionarJson
            // 
            btn_SeleccionarJson.Location = new Point(505, 36);
            btn_SeleccionarJson.Name = "btn_SeleccionarJson";
            btn_SeleccionarJson.Size = new Size(95, 36);
            btn_SeleccionarJson.TabIndex = 2;
            btn_SeleccionarJson.Text = "Seleccionar";
            btn_SeleccionarJson.UseVisualStyleBackColor = true;
            btn_SeleccionarJson.Click += btn_SeleccionarJson_Click;
            // 
            // txt_cerFilePath
            // 
            txt_cerFilePath.Location = new Point(12, 72);
            txt_cerFilePath.Name = "txt_cerFilePath";
            txt_cerFilePath.Size = new Size(441, 25);
            txt_cerFilePath.TabIndex = 3;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(14, 203);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(439, 25);
            txt_password.TabIndex = 4;
            // 
            // txt_Respuesta
            // 
            txt_Respuesta.Location = new Point(28, 455);
            txt_Respuesta.Multiline = true;
            txt_Respuesta.Name = "txt_Respuesta";
            txt_Respuesta.Size = new Size(572, 166);
            txt_Respuesta.TabIndex = 5;
            // 
            // txt_keyFilePath
            // 
            txt_keyFilePath.Location = new Point(14, 135);
            txt_keyFilePath.Name = "txt_keyFilePath";
            txt_keyFilePath.Size = new Size(439, 25);
            txt_keyFilePath.TabIndex = 6;
            // 
            // btn_SeleccionCer
            // 
            btn_SeleccionCer.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_SeleccionCer.Location = new Point(459, 74);
            btn_SeleccionCer.Name = "btn_SeleccionCer";
            btn_SeleccionCer.Size = new Size(95, 23);
            btn_SeleccionCer.TabIndex = 7;
            btn_SeleccionCer.Text = "Seleccionar";
            btn_SeleccionCer.UseVisualStyleBackColor = true;
            btn_SeleccionCer.Click += btn_SeleccionCer_Click;
            // 
            // btn_SeleccionarKey
            // 
            btn_SeleccionarKey.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_SeleccionarKey.Location = new Point(459, 137);
            btn_SeleccionarKey.Name = "btn_SeleccionarKey";
            btn_SeleccionarKey.Size = new Size(95, 23);
            btn_SeleccionarKey.TabIndex = 8;
            btn_SeleccionarKey.Text = "Seleccionar";
            btn_SeleccionarKey.UseVisualStyleBackColor = true;
            btn_SeleccionarKey.Click += btn_SeleccionarKey_Click;
            // 
            // txt_permiso
            // 
            txt_permiso.Location = new Point(93, 87);
            txt_permiso.Name = "txt_permiso";
            txt_permiso.Size = new Size(507, 23);
            txt_permiso.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 25);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 11;
            label1.Text = "Archivo JSON";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 90);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 12;
            label2.Text = "Permiso";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 49);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 13;
            label3.Text = "cerFile";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txt_cerFilePath);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_keyFilePath);
            groupBox1.Controls.Add(btn_SeleccionarKey);
            groupBox1.Controls.Add(txt_password);
            groupBox1.Controls.Add(btn_SeleccionCer);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(28, 132);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(572, 244);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del representante legal";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 112);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 15;
            label5.Text = "keyFile";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(14, 180);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 14;
            label4.Text = "Contraseña";
            // 
            // btn_Enviar
            // 
            btn_Enviar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Enviar.ForeColor = Color.Coral;
            btn_Enviar.ImageAlign = ContentAlignment.MiddleRight;
            btn_Enviar.Location = new Point(505, 382);
            btn_Enviar.Name = "btn_Enviar";
            btn_Enviar.Size = new Size(95, 36);
            btn_Enviar.TabIndex = 9;
            btn_Enviar.Text = "Enviar";
            btn_Enviar.UseVisualStyleBackColor = true;
            btn_Enviar.Click += btn_Enviar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(28, 432);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 16;
            label6.Text = "Respuesta";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Archivos JSON (*.json) | *.json";
            // 
            // openFileDialog2
            // 
            openFileDialog2.FileName = "openFileDialog2";
            openFileDialog2.Filter = "Archivos .cert (*.cer) | *.cer";
            // 
            // openFileDialog3
            // 
            openFileDialog3.FileName = "openFileDialog3";
            openFileDialog3.Filter = "Archivos .key (*.key) | *.key";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 650);
            Controls.Add(label6);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_permiso);
            Controls.Add(btn_Enviar);
            Controls.Add(txt_Respuesta);
            Controls.Add(btn_SeleccionarJson);
            Controls.Add(txt_JsonFilePath);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_JsonFilePath;
        private Button btn_SeleccionarJson;
        private TextBox txt_cerFilePath;
        private TextBox txt_password;
        private TextBox txt_Respuesta;
        private TextBox txt_keyFilePath;
        private Button btn_SeleccionCer;
        private Button btn_SeleccionarKey;
        private TextBox txt_permiso;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Button btn_Enviar;
        private Label label6;
        private OpenFileDialog openFileDialog1;
        private OpenFileDialog openFileDialog2;
        private OpenFileDialog openFileDialog3;
    }
}
