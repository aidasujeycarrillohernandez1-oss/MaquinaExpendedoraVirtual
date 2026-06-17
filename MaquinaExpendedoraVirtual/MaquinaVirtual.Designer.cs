using System;
using System.Windows.Forms;

namespace MaquinaExpendedoraVirtual
{
    partial class MaquinaVirtual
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbProductos = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnComprar = new System.Windows.Forms.Button();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPrecioJugo = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblPrecioChocolate = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblPrecioCocaCola = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.lblChocolate = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.lblJugo = new System.Windows.Forms.Label();
            this.panel10 = new System.Windows.Forms.Panel();
            this.lblCocaCola = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblPapas = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(49, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(990, 88);
            this.panel1.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(303, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(372, 38);
            this.label5.TabIndex = 4;
            this.label5.Text = "Maquina Expendedora";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.PaleGreen;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.cmbProductos);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.btnComprar);
            this.panel3.Controls.Add(this.nudCantidad);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(696, 148);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(319, 345);
            this.panel3.TabIndex = 2;
            // 
            // cmbProductos
            // 
            this.cmbProductos.FormattingEnabled = true;
            this.cmbProductos.Items.AddRange(new object[] {
            "Papas",
            "Chocolate",
            "Cocacola",
            "Jugo"});
            this.cmbProductos.Location = new System.Drawing.Point(158, 121);
            this.cmbProductos.Name = "cmbProductos";
            this.cmbProductos.Size = new System.Drawing.Size(121, 24);
            this.cmbProductos.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(90, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(155, 28);
            this.label4.TabIndex = 5;
            this.label4.Text = "Movimiento";
            // 
            // btnComprar
            // 
            this.btnComprar.Font = new System.Drawing.Font("MS Reference Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComprar.Location = new System.Drawing.Point(119, 246);
            this.btnComprar.Name = "btnComprar";
            this.btnComprar.Size = new System.Drawing.Size(107, 52);
            this.btnComprar.TabIndex = 10;
            this.btnComprar.Text = "COMPRAR";
            this.btnComprar.UseVisualStyleBackColor = true;
            this.btnComprar.Click += new System.EventHandler(this.btnComprar_Click);
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(159, 186);
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(120, 22);
            this.nudCantidad.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 26);
            this.label3.TabIndex = 6;
            this.label3.Text = "Cantidad";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 26);
            this.label1.TabIndex = 4;
            this.label1.Text = "Producto:";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1081, 24);
            this.menuStrip1.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(219, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 35);
            this.label2.TabIndex = 4;
            this.label2.Text = "Productos";
            // 
            // lblPrecioJugo
            // 
            this.lblPrecioJugo.AutoSize = true;
            this.lblPrecioJugo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioJugo.Location = new System.Drawing.Point(371, 506);
            this.lblPrecioJugo.Name = "lblPrecioJugo";
            this.lblPrecioJugo.Size = new System.Drawing.Size(56, 16);
            this.lblPrecioJugo.TabIndex = 7;
            this.lblPrecioJugo.Text = "Precio:";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.lblPrecioChocolate);
            this.panel4.Location = new System.Drawing.Point(81, 89);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(459, 100);
            this.panel4.TabIndex = 11;
            // 
            // lblPrecioChocolate
            // 
            this.lblPrecioChocolate.AutoSize = true;
            this.lblPrecioChocolate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioChocolate.Location = new System.Drawing.Point(191, 35);
            this.lblPrecioChocolate.Name = "lblPrecioChocolate";
            this.lblPrecioChocolate.Size = new System.Drawing.Size(56, 16);
            this.lblPrecioChocolate.TabIndex = 5;
            this.lblPrecioChocolate.Text = "Precio:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(25, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 16);
            this.label9.TabIndex = 8;
            this.label9.Text = "Papas";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.lblPrecioCocaCola);
            this.panel5.Location = new System.Drawing.Point(81, 231);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(456, 101);
            this.panel5.TabIndex = 12;
            // 
            // lblPrecioCocaCola
            // 
            this.lblPrecioCocaCola.AutoSize = true;
            this.lblPrecioCocaCola.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioCocaCola.Location = new System.Drawing.Point(191, 43);
            this.lblPrecioCocaCola.Name = "lblPrecioCocaCola";
            this.lblPrecioCocaCola.Size = new System.Drawing.Size(56, 16);
            this.lblPrecioCocaCola.TabIndex = 6;
            this.lblPrecioCocaCola.Text = "Precio:";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Transparent;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.panel10);
            this.panel6.Controls.Add(this.panel9);
            this.panel6.Controls.Add(this.panel7);
            this.panel6.Controls.Add(this.panel8);
            this.panel6.Controls.Add(this.label12);
            this.panel6.Location = new System.Drawing.Point(8, 26);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(615, 573);
            this.panel6.TabIndex = 13;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("MS Reference Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(219, 26);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(163, 35);
            this.label12.TabIndex = 4;
            this.label12.Text = "Productos";
            // 
            // panel7
            // 
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel7.Controls.Add(this.lblChocolate);
            this.panel7.Location = new System.Drawing.Point(81, 213);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(456, 93);
            this.panel7.TabIndex = 12;
            // 
            // lblChocolate
            // 
            this.lblChocolate.AutoSize = true;
            this.lblChocolate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChocolate.Location = new System.Drawing.Point(25, 43);
            this.lblChocolate.Name = "lblChocolate";
            this.lblChocolate.Size = new System.Drawing.Size(77, 16);
            this.lblChocolate.TabIndex = 7;
            this.lblChocolate.Text = "Chocolate";
            // 
            // panel9
            // 
            this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel9.Controls.Add(this.lblJugo);
            this.panel9.Location = new System.Drawing.Point(79, 451);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(456, 102);
            this.panel9.TabIndex = 13;
            // 
            // lblJugo
            // 
            this.lblJugo.AutoSize = true;
            this.lblJugo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJugo.Location = new System.Drawing.Point(27, 43);
            this.lblJugo.Name = "lblJugo";
            this.lblJugo.Size = new System.Drawing.Size(41, 16);
            this.lblJugo.TabIndex = 8;
            this.lblJugo.Text = "Jugo";
            // 
            // panel10
            // 
            this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel10.Controls.Add(this.lblCocaCola);
            this.panel10.Location = new System.Drawing.Point(79, 330);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(456, 100);
            this.panel10.TabIndex = 14;
            // 
            // lblCocaCola
            // 
            this.lblCocaCola.AutoSize = true;
            this.lblCocaCola.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCocaCola.Location = new System.Drawing.Point(27, 43);
            this.lblCocaCola.Name = "lblCocaCola";
            this.lblCocaCola.Size = new System.Drawing.Size(75, 16);
            this.lblCocaCola.TabIndex = 8;
            this.lblCocaCola.Text = "CocaCola";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.lblPrecioJugo);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(49, 122);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(990, 599);
            this.panel2.TabIndex = 1;
            // 
            // lblPapas
            // 
            this.lblPapas.AutoSize = true;
            this.lblPapas.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPapas.Location = new System.Drawing.Point(25, 35);
            this.lblPapas.Name = "lblPapas";
            this.lblPapas.Size = new System.Drawing.Size(52, 16);
            this.lblPapas.TabIndex = 8;
            this.lblPapas.Text = "Papas";
            // 
            // panel8
            // 
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel8.Controls.Add(this.lblPapas);
            this.panel8.Location = new System.Drawing.Point(81, 89);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(459, 100);
            this.panel8.TabIndex = 11;
            // 
            // MaquinaVirtual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 732);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MaquinaVirtual";
            this.Text = "MaquinaVirtual";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.panel10.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnComprar;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ComboBox cmbProductos;
        private Label label2;
        private Label lblPrecioJugo;
        private Panel panel4;
        private Label label9;
        private Label lblPrecioChocolate;
        private Panel panel5;
        private Label lblPrecioCocaCola;
        private Panel panel6;
        private Panel panel10;
        private Label lblCocaCola;
        private Panel panel9;
        private Label lblJugo;
        private Panel panel7;
        private Label lblChocolate;
        private Label label12;
        private Panel panel2;
        private Panel panel8;
        private Label lblPapas;

        public EventHandler pictureBox1_Click { get; private set; }
        public EventHandler label6_Click { get; private set; }
        public PaintEventHandler panel4_Paint { get; private set; }

        // El delegado/método manejador se define en la clase parcial MaquinaVirtual.cs
    }
}