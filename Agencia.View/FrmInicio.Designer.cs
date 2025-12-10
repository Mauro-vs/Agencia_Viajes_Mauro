namespace Agencia.View
{
    partial class FrmInicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmInicio));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnAbrirClientes = new System.Windows.Forms.Button();
            this.btnAbrirViajes = new System.Windows.Forms.Button();
            this.btnAbrirReservas = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Times New Roman", 28F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(130, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(451, 126);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Agencia de Viajes\r\nAurea Travel";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAbrirClientes
            // 
            this.btnAbrirClientes.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnAbrirClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirClientes.Font = new System.Drawing.Font("Segoe UI Black", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirClientes.ForeColor = System.Drawing.Color.Chocolate;
            this.btnAbrirClientes.Location = new System.Drawing.Point(189, 210);
            this.btnAbrirClientes.Name = "btnAbrirClientes";
            this.btnAbrirClientes.Size = new System.Drawing.Size(330, 85);
            this.btnAbrirClientes.TabIndex = 1;
            this.btnAbrirClientes.Text = "Clientes";
            this.btnAbrirClientes.UseVisualStyleBackColor = false;
            this.btnAbrirClientes.Click += new System.EventHandler(this.btnAbrirClientes_Click);
            // 
            // btnAbrirViajes
            // 
            this.btnAbrirViajes.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnAbrirViajes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirViajes.Font = new System.Drawing.Font("Segoe UI Black", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirViajes.ForeColor = System.Drawing.Color.Chocolate;
            this.btnAbrirViajes.Location = new System.Drawing.Point(189, 325);
            this.btnAbrirViajes.Name = "btnAbrirViajes";
            this.btnAbrirViajes.Size = new System.Drawing.Size(330, 85);
            this.btnAbrirViajes.TabIndex = 2;
            this.btnAbrirViajes.Text = "Viajes";
            this.btnAbrirViajes.UseVisualStyleBackColor = false;
            this.btnAbrirViajes.Click += new System.EventHandler(this.btnAbrirViajes_Click);
            // 
            // btnAbrirReservas
            // 
            this.btnAbrirReservas.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnAbrirReservas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirReservas.Font = new System.Drawing.Font("Segoe UI Black", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirReservas.ForeColor = System.Drawing.Color.Chocolate;
            this.btnAbrirReservas.Location = new System.Drawing.Point(189, 437);
            this.btnAbrirReservas.Name = "btnAbrirReservas";
            this.btnAbrirReservas.Size = new System.Drawing.Size(330, 85);
            this.btnAbrirReservas.TabIndex = 3;
            this.btnAbrirReservas.Text = "Reservas";
            this.btnAbrirReservas.UseVisualStyleBackColor = false;
            this.btnAbrirReservas.Click += new System.EventHandler(this.btnAbrirReservas_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.Chocolate;
            this.btnSalir.Location = new System.Drawing.Point(189, 549);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(330, 85);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FrmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(739, 686);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnAbrirReservas);
            this.Controls.Add(this.btnAbrirViajes);
            this.Controls.Add(this.btnAbrirClientes);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmInicio";
            this.Text = "Formulario de Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnAbrirClientes;
        private System.Windows.Forms.Button btnAbrirViajes;
        private System.Windows.Forms.Button btnAbrirReservas;
        private System.Windows.Forms.Button btnSalir;
    }
}

