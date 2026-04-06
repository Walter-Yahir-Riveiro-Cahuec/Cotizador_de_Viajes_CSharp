namespace Repaso_de_progra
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
            txt_kil_traveled = new TextBox();
            txt_price_kil = new TextBox();
            lbl_kil_traveled = new Label();
            lbl_Price_kilometer = new Label();
            checkBox_Night_trip = new CheckBox();
            checkBox_bring_pets = new CheckBox();
            checkBox_vip_client = new CheckBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btn_calculate = new Button();
            lbl_ttt_pay = new Label();
            btnNew = new Button();
            label1 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // txt_kil_traveled
            // 
            txt_kil_traveled.Font = new Font("Segoe UI", 16F);
            txt_kil_traveled.Location = new Point(17, 56);
            txt_kil_traveled.Name = "txt_kil_traveled";
            txt_kil_traveled.Size = new Size(121, 43);
            txt_kil_traveled.TabIndex = 0;
            txt_kil_traveled.TextChanged += txt_kil_traveled_TextChanged;
            // 
            // txt_price_kil
            // 
            txt_price_kil.Font = new Font("Segoe UI", 16F);
            txt_price_kil.Location = new Point(17, 149);
            txt_price_kil.Name = "txt_price_kil";
            txt_price_kil.Size = new Size(121, 43);
            txt_price_kil.TabIndex = 1;
            // 
            // lbl_kil_traveled
            // 
            lbl_kil_traveled.AutoSize = true;
            lbl_kil_traveled.Font = new Font("Segoe UI", 12F);
            lbl_kil_traveled.ForeColor = SystemColors.ButtonFace;
            lbl_kil_traveled.Location = new Point(17, 33);
            lbl_kil_traveled.Name = "lbl_kil_traveled";
            lbl_kil_traveled.Size = new Size(201, 28);
            lbl_kil_traveled.TabIndex = 2;
            lbl_kil_traveled.Text = "Kilómetros recorridos";
            lbl_kil_traveled.Click += label1_Click;
            // 
            // lbl_Price_kilometer
            // 
            lbl_Price_kilometer.AutoSize = true;
            lbl_Price_kilometer.Font = new Font("Segoe UI", 12F);
            lbl_Price_kilometer.ForeColor = SystemColors.ButtonFace;
            lbl_Price_kilometer.Location = new Point(17, 126);
            lbl_Price_kilometer.Name = "lbl_Price_kilometer";
            lbl_Price_kilometer.Size = new Size(192, 28);
            lbl_Price_kilometer.TabIndex = 3;
            lbl_Price_kilometer.Text = "Precio por kilómetro";
            // 
            // checkBox_Night_trip
            // 
            checkBox_Night_trip.AutoSize = true;
            checkBox_Night_trip.Font = new Font("Segoe UI", 12F);
            checkBox_Night_trip.ForeColor = SystemColors.ButtonFace;
            checkBox_Night_trip.Location = new Point(13, 35);
            checkBox_Night_trip.Name = "checkBox_Night_trip";
            checkBox_Night_trip.Size = new Size(166, 32);
            checkBox_Night_trip.TabIndex = 4;
            checkBox_Night_trip.Text = "Viaje de noche ";
            checkBox_Night_trip.UseVisualStyleBackColor = true;
            // 
            // checkBox_bring_pets
            // 
            checkBox_bring_pets.AutoSize = true;
            checkBox_bring_pets.Font = new Font("Segoe UI", 12F);
            checkBox_bring_pets.ForeColor = SystemColors.ButtonFace;
            checkBox_bring_pets.Location = new Point(15, 73);
            checkBox_bring_pets.Name = "checkBox_bring_pets";
            checkBox_bring_pets.Size = new Size(164, 32);
            checkBox_bring_pets.TabIndex = 5;
            checkBox_bring_pets.Text = "Llevar Mascota";
            checkBox_bring_pets.UseVisualStyleBackColor = true;
            // 
            // checkBox_vip_client
            // 
            checkBox_vip_client.AutoSize = true;
            checkBox_vip_client.Font = new Font("Segoe UI", 12F);
            checkBox_vip_client.ForeColor = SystemColors.ButtonFace;
            checkBox_vip_client.Location = new Point(15, 111);
            checkBox_vip_client.Name = "checkBox_vip_client";
            checkBox_vip_client.Size = new Size(127, 32);
            checkBox_vip_client.TabIndex = 6;
            checkBox_vip_client.Text = "Cliente VIP";
            checkBox_vip_client.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox_vip_client);
            groupBox1.Controls.Add(checkBox_bring_pets);
            groupBox1.Controls.Add(checkBox_Night_trip);
            groupBox1.Font = new Font("Bauhaus 93", 14F);
            groupBox1.ForeColor = SystemColors.ButtonFace;
            groupBox1.Location = new Point(352, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 164);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tipos de Viaje";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lbl_Price_kilometer);
            groupBox2.Controls.Add(lbl_kil_traveled);
            groupBox2.Controls.Add(txt_price_kil);
            groupBox2.Controls.Add(txt_kil_traveled);
            groupBox2.Font = new Font("Bauhaus 93", 14F);
            groupBox2.ForeColor = SystemColors.ButtonFace;
            groupBox2.Location = new Point(56, 115);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(242, 211);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos a Ingresar";
            // 
            // btn_calculate
            // 
            btn_calculate.Location = new Point(610, 165);
            btn_calculate.Name = "btn_calculate";
            btn_calculate.Size = new Size(94, 29);
            btn_calculate.TabIndex = 9;
            btn_calculate.Text = "Calcular ";
            btn_calculate.UseVisualStyleBackColor = true;
            btn_calculate.Click += button1_Click;
            // 
            // lbl_ttt_pay
            // 
            lbl_ttt_pay.AutoSize = true;
            lbl_ttt_pay.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_ttt_pay.ForeColor = SystemColors.ButtonFace;
            lbl_ttt_pay.Location = new Point(590, 269);
            lbl_ttt_pay.Name = "lbl_ttt_pay";
            lbl_ttt_pay.Size = new Size(145, 31);
            lbl_ttt_pay.TabIndex = 10;
            lbl_ttt_pay.Text = "Total a Pagar";
            // 
            // btnNew
            // 
            btnNew.Location = new Point(610, 208);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(107, 29);
            btnNew.TabIndex = 11;
            btnNew.Text = "Nuevo Viaje";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Forte", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(254, 32);
            label1.Name = "label1";
            label1.Size = new Size(297, 37);
            label1.TabIndex = 12;
            label1.Text = "Cotizador de Viajes";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnNew);
            Controls.Add(lbl_ttt_pay);
            Controls.Add(btn_calculate);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_kil_traveled;
        private TextBox txt_price_kil;
        private Label lbl_kil_traveled;
        private Label lbl_Price_kilometer;
        private CheckBox checkBox_Night_trip;
        private CheckBox checkBox_bring_pets;
        private CheckBox checkBox_vip_client;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btn_calculate;
        private Label lbl_ttt_pay;
        private Button btnNew;
        private Label label1;
    }
}
