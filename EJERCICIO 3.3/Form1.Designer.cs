namespace EJERCICIO_3._3
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNombreEntrada = new System.Windows.Forms.TextBox();
            this.btnAgregarRegistrado = new System.Windows.Forms.Button();
            this.btnAgregarAsistente = new System.Windows.Forms.Button();
            this.lstRegistrados = new System.Windows.Forms.ListBox();
            this.lstAsistentes = new System.Windows.Forms.ListBox();
            this.btnAsistentes = new System.Windows.Forms.Button();
            this.btnNoRegistrados = new System.Windows.Forms.Button();
            this.btnAusentes = new System.Windows.Forms.Button();
            this.lblResultadoConteo = new System.Windows.Forms.Label();
            this.lstResultadoConsulta = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtNombreEntrada
            // 
            this.txtNombreEntrada.Location = new System.Drawing.Point(204, 24);
            this.txtNombreEntrada.Name = "txtNombreEntrada";
            this.txtNombreEntrada.Size = new System.Drawing.Size(441, 22);
            this.txtNombreEntrada.TabIndex = 0;
            // 
            // btnAgregarRegistrado
            // 
            this.btnAgregarRegistrado.Location = new System.Drawing.Point(150, 67);
            this.btnAgregarRegistrado.Name = "btnAgregarRegistrado";
            this.btnAgregarRegistrado.Size = new System.Drawing.Size(150, 49);
            this.btnAgregarRegistrado.TabIndex = 1;
            this.btnAgregarRegistrado.Text = "AGREGAR REGISTRADO";
            this.btnAgregarRegistrado.UseVisualStyleBackColor = true;
            this.btnAgregarRegistrado.Click += new System.EventHandler(this.btnAgregarRegistrado_Click);
            // 
            // btnAgregarAsistente
            // 
            this.btnAgregarAsistente.Location = new System.Drawing.Point(514, 77);
            this.btnAgregarAsistente.Name = "btnAgregarAsistente";
            this.btnAgregarAsistente.Size = new System.Drawing.Size(150, 49);
            this.btnAgregarAsistente.TabIndex = 2;
            this.btnAgregarAsistente.Text = "AGREGAR ASISTENTE";
            this.btnAgregarAsistente.UseVisualStyleBackColor = true;
            this.btnAgregarAsistente.Click += new System.EventHandler(this.btnAgregarAsistente_Click);
            // 
            // lstRegistrados
            // 
            this.lstRegistrados.FormattingEnabled = true;
            this.lstRegistrados.ItemHeight = 16;
            this.lstRegistrados.Location = new System.Drawing.Point(58, 180);
            this.lstRegistrados.Name = "lstRegistrados";
            this.lstRegistrados.Size = new System.Drawing.Size(335, 164);
            this.lstRegistrados.TabIndex = 3;
            // 
            // lstAsistentes
            // 
            this.lstAsistentes.FormattingEnabled = true;
            this.lstAsistentes.ItemHeight = 16;
            this.lstAsistentes.Location = new System.Drawing.Point(476, 180);
            this.lstAsistentes.Name = "lstAsistentes";
            this.lstAsistentes.Size = new System.Drawing.Size(335, 164);
            this.lstAsistentes.TabIndex = 4;
            // 
            // btnAsistentes
            // 
            this.btnAsistentes.Location = new System.Drawing.Point(41, 425);
            this.btnAsistentes.Name = "btnAsistentes";
            this.btnAsistentes.Size = new System.Drawing.Size(150, 49);
            this.btnAsistentes.TabIndex = 5;
            this.btnAsistentes.Text = "ASISTENTES";
            this.btnAsistentes.UseVisualStyleBackColor = true;
            this.btnAsistentes.Click += new System.EventHandler(this.btnAsistentes_Click);
            // 
            // btnNoRegistrados
            // 
            this.btnNoRegistrados.Location = new System.Drawing.Point(41, 506);
            this.btnNoRegistrados.Name = "btnNoRegistrados";
            this.btnNoRegistrados.Size = new System.Drawing.Size(150, 49);
            this.btnNoRegistrados.TabIndex = 6;
            this.btnNoRegistrados.Text = "NO REGISTRADOS";
            this.btnNoRegistrados.UseVisualStyleBackColor = true;
            this.btnNoRegistrados.Click += new System.EventHandler(this.btnNoRegistrados_Click);
            // 
            // btnAusentes
            // 
            this.btnAusentes.Location = new System.Drawing.Point(41, 592);
            this.btnAusentes.Name = "btnAusentes";
            this.btnAusentes.Size = new System.Drawing.Size(150, 50);
            this.btnAusentes.TabIndex = 7;
            this.btnAusentes.Text = "AUSENTES";
            this.btnAusentes.UseVisualStyleBackColor = true;
            this.btnAusentes.Click += new System.EventHandler(this.btnAusentes_Click);
            // 
            // lblResultadoConteo
            // 
            this.lblResultadoConteo.AutoSize = true;
            this.lblResultadoConteo.Location = new System.Drawing.Point(579, 425);
            this.lblResultadoConteo.Name = "lblResultadoConteo";
            this.lblResultadoConteo.Size = new System.Drawing.Size(0, 16);
            this.lblResultadoConteo.TabIndex = 8;
            // 
            // lstResultadoConsulta
            // 
            this.lstResultadoConsulta.FormattingEnabled = true;
            this.lstResultadoConsulta.ItemHeight = 16;
            this.lstResultadoConsulta.Location = new System.Drawing.Point(329, 476);
            this.lstResultadoConsulta.Name = "lstResultadoConsulta";
            this.lstResultadoConsulta.Size = new System.Drawing.Size(335, 196);
            this.lstResultadoConsulta.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 717);
            this.Controls.Add(this.lstResultadoConsulta);
            this.Controls.Add(this.lblResultadoConteo);
            this.Controls.Add(this.btnAusentes);
            this.Controls.Add(this.btnNoRegistrados);
            this.Controls.Add(this.btnAsistentes);
            this.Controls.Add(this.lstAsistentes);
            this.Controls.Add(this.lstRegistrados);
            this.Controls.Add(this.btnAgregarAsistente);
            this.Controls.Add(this.btnAgregarRegistrado);
            this.Controls.Add(this.txtNombreEntrada);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombreEntrada;
        private System.Windows.Forms.Button btnAgregarRegistrado;
        private System.Windows.Forms.Button btnAgregarAsistente;
        private System.Windows.Forms.ListBox lstRegistrados;
        private System.Windows.Forms.ListBox lstAsistentes;
        private System.Windows.Forms.Button btnAsistentes;
        private System.Windows.Forms.Button btnNoRegistrados;
        private System.Windows.Forms.Button btnAusentes;
        private System.Windows.Forms.Label lblResultadoConteo;
        private System.Windows.Forms.ListBox lstResultadoConsulta;
    }
}

