namespace PROYECTO_INTEGRADOR_2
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
            this.btnSalir = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.DEVOLUCIONES = new System.Windows.Forms.Label();
            this.dgvDevoluciones = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.cbxCriterioOrdenamiento = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvResultadosBusqueda = new System.Windows.Forms.DataGridView();
            this.cbxCriterioBusqueda = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.txtEstadoLibro = new System.Windows.Forms.TextBox();
            this.txtLibroDevuelto = new System.Windows.Forms.TextBox();
            this.txtLibroSolicitado = new System.Windows.Forms.TextBox();
            this.txtUsuarioPrestamo = new System.Windows.Forms.TextBox();
            this.txtBusqueda = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Titulo = new System.Windows.Forms.Label();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.btnRegistrarDevolucion = new System.Windows.Forms.Button();
            this.btnSolicitarPrestamo = new System.Windows.Forms.Button();
            this.btnOrdenarLibros = new System.Windows.Forms.Button();
            this.btnBuscarLibro = new System.Windows.Forms.Button();
            this.btnRegistrarLibro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevoluciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultadosBusqueda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(1036, 27);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(2);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(117, 44);
            this.btnSalir.TabIndex = 67;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(992, 305);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(149, 13);
            this.label12.TabIndex = 66;
            this.label12.Text = "CRITERIO ORDENAMIENTO";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(706, 305);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(121, 13);
            this.label11.TabIndex = 65;
            this.label11.Text = "CRITERIO BUSQUEDA";
            // 
            // DEVOLUCIONES
            // 
            this.DEVOLUCIONES.AutoSize = true;
            this.DEVOLUCIONES.Location = new System.Drawing.Point(996, 365);
            this.DEVOLUCIONES.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.DEVOLUCIONES.Name = "DEVOLUCIONES";
            this.DEVOLUCIONES.Size = new System.Drawing.Size(91, 13);
            this.DEVOLUCIONES.TabIndex = 64;
            this.DEVOLUCIONES.Text = "DEVOLUCIONES";
            // 
            // dgvDevoluciones
            // 
            this.dgvDevoluciones.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvDevoluciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDevoluciones.Location = new System.Drawing.Point(908, 397);
            this.dgvDevoluciones.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDevoluciones.Name = "dgvDevoluciones";
            this.dgvDevoluciones.RowHeadersWidth = 51;
            this.dgvDevoluciones.RowTemplate.Height = 24;
            this.dgvDevoluciones.Size = new System.Drawing.Size(244, 227);
            this.dgvDevoluciones.TabIndex = 63;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(729, 365);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(74, 13);
            this.label10.TabIndex = 62;
            this.label10.Text = "PRESTAMOS";
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamos.Location = new System.Drawing.Point(642, 394);
            this.dgvPrestamos.Margin = new System.Windows.Forms.Padding(2);
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.RowHeadersWidth = 51;
            this.dgvPrestamos.RowTemplate.Height = 24;
            this.dgvPrestamos.Size = new System.Drawing.Size(244, 229);
            this.dgvPrestamos.TabIndex = 61;
            // 
            // cbxCriterioOrdenamiento
            // 
            this.cbxCriterioOrdenamiento.FormattingEnabled = true;
            this.cbxCriterioOrdenamiento.Location = new System.Drawing.Point(981, 271);
            this.cbxCriterioOrdenamiento.Margin = new System.Windows.Forms.Padding(2);
            this.cbxCriterioOrdenamiento.Name = "cbxCriterioOrdenamiento";
            this.cbxCriterioOrdenamiento.Size = new System.Drawing.Size(149, 21);
            this.cbxCriterioOrdenamiento.TabIndex = 60;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(421, 365);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(143, 13);
            this.label9.TabIndex = 59;
            this.label9.Text = "RESULTADOS BUSQUEDA";
            // 
            // dgvResultadosBusqueda
            // 
            this.dgvResultadosBusqueda.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvResultadosBusqueda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultadosBusqueda.GridColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvResultadosBusqueda.Location = new System.Drawing.Point(368, 394);
            this.dgvResultadosBusqueda.Margin = new System.Windows.Forms.Padding(2);
            this.dgvResultadosBusqueda.Name = "dgvResultadosBusqueda";
            this.dgvResultadosBusqueda.RowHeadersWidth = 51;
            this.dgvResultadosBusqueda.RowTemplate.Height = 24;
            this.dgvResultadosBusqueda.Size = new System.Drawing.Size(244, 229);
            this.dgvResultadosBusqueda.TabIndex = 58;
            // 
            // cbxCriterioBusqueda
            // 
            this.cbxCriterioBusqueda.FormattingEnabled = true;
            this.cbxCriterioBusqueda.Location = new System.Drawing.Point(685, 271);
            this.cbxCriterioBusqueda.Margin = new System.Windows.Forms.Padding(2);
            this.cbxCriterioBusqueda.Name = "cbxCriterioBusqueda";
            this.cbxCriterioBusqueda.Size = new System.Drawing.Size(152, 21);
            this.cbxCriterioBusqueda.TabIndex = 57;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(197, 365);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(46, 13);
            this.label8.TabIndex = 56;
            this.label8.Text = "LIBROS";
            // 
            // dgvLibros
            // 
            this.dgvLibros.BackgroundColor = System.Drawing.Color.Azure;
            this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibros.Location = new System.Drawing.Point(97, 394);
            this.dgvLibros.Margin = new System.Windows.Forms.Padding(2);
            this.dgvLibros.Name = "dgvLibros";
            this.dgvLibros.RowHeadersWidth = 51;
            this.dgvLibros.RowTemplate.Height = 24;
            this.dgvLibros.Size = new System.Drawing.Size(250, 230);
            this.dgvLibros.TabIndex = 55;
            // 
            // txtEstadoLibro
            // 
            this.txtEstadoLibro.Location = new System.Drawing.Point(846, 209);
            this.txtEstadoLibro.Margin = new System.Windows.Forms.Padding(2);
            this.txtEstadoLibro.Name = "txtEstadoLibro";
            this.txtEstadoLibro.Size = new System.Drawing.Size(168, 20);
            this.txtEstadoLibro.TabIndex = 54;
            // 
            // txtLibroDevuelto
            // 
            this.txtLibroDevuelto.Location = new System.Drawing.Point(1016, 160);
            this.txtLibroDevuelto.Margin = new System.Windows.Forms.Padding(2);
            this.txtLibroDevuelto.Name = "txtLibroDevuelto";
            this.txtLibroDevuelto.Size = new System.Drawing.Size(98, 20);
            this.txtLibroDevuelto.TabIndex = 53;
            // 
            // txtLibroSolicitado
            // 
            this.txtLibroSolicitado.Location = new System.Drawing.Point(1013, 110);
            this.txtLibroSolicitado.Margin = new System.Windows.Forms.Padding(2);
            this.txtLibroSolicitado.Name = "txtLibroSolicitado";
            this.txtLibroSolicitado.Size = new System.Drawing.Size(102, 20);
            this.txtLibroSolicitado.TabIndex = 52;
            // 
            // txtUsuarioPrestamo
            // 
            this.txtUsuarioPrestamo.Location = new System.Drawing.Point(722, 162);
            this.txtUsuarioPrestamo.Margin = new System.Windows.Forms.Padding(2);
            this.txtUsuarioPrestamo.Name = "txtUsuarioPrestamo";
            this.txtUsuarioPrestamo.Size = new System.Drawing.Size(130, 20);
            this.txtUsuarioPrestamo.TabIndex = 51;
            // 
            // txtBusqueda
            // 
            this.txtBusqueda.Location = new System.Drawing.Point(722, 110);
            this.txtBusqueda.Margin = new System.Windows.Forms.Padding(2);
            this.txtBusqueda.Name = "txtBusqueda";
            this.txtBusqueda.Size = new System.Drawing.Size(130, 20);
            this.txtBusqueda.TabIndex = 50;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(737, 211);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 13);
            this.label7.TabIndex = 49;
            this.label7.Text = "ESTADO LIBRO:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(891, 165);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 13);
            this.label6.TabIndex = 48;
            this.label6.Text = "LIBRO DEVUELTO:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(891, 115);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 13);
            this.label5.TabIndex = 47;
            this.label5.Text = "LIBRO SOLICITADO:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(585, 167);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 13);
            this.label4.TabIndex = 46;
            this.label4.Text = "USUARIO PRESTAMO:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(633, 108);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 45;
            this.label1.Text = "BUSQUEDA:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(186, 240);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 44;
            this.label3.Text = "AÑO:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(186, 167);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 43;
            this.label2.Text = "AUTOR:";
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Location = new System.Drawing.Point(186, 108);
            this.Titulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(49, 13);
            this.Titulo.TabIndex = 42;
            this.Titulo.Text = "TITULO:";
            // 
            // txtAnio
            // 
            this.txtAnio.Location = new System.Drawing.Point(280, 240);
            this.txtAnio.Margin = new System.Windows.Forms.Padding(2);
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.Size = new System.Drawing.Size(108, 20);
            this.txtAnio.TabIndex = 41;
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(281, 162);
            this.txtAutor.Margin = new System.Windows.Forms.Padding(2);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(108, 20);
            this.txtAutor.TabIndex = 40;
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(280, 108);
            this.txtTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(108, 20);
            this.txtTitulo.TabIndex = 39;
            // 
            // btnRegistrarDevolucion
            // 
            this.btnRegistrarDevolucion.Location = new System.Drawing.Point(846, 28);
            this.btnRegistrarDevolucion.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            this.btnRegistrarDevolucion.Size = new System.Drawing.Size(178, 42);
            this.btnRegistrarDevolucion.TabIndex = 38;
            this.btnRegistrarDevolucion.Text = "REGISTRAR DEVOLUCIÓN";
            this.btnRegistrarDevolucion.UseVisualStyleBackColor = true;
            this.btnRegistrarDevolucion.Click += new System.EventHandler(this.btnRegistrarDevolucion_Click);
            // 
            // btnSolicitarPrestamo
            // 
            this.btnSolicitarPrestamo.Location = new System.Drawing.Point(658, 28);
            this.btnSolicitarPrestamo.Margin = new System.Windows.Forms.Padding(2);
            this.btnSolicitarPrestamo.Name = "btnSolicitarPrestamo";
            this.btnSolicitarPrestamo.Size = new System.Drawing.Size(178, 42);
            this.btnSolicitarPrestamo.TabIndex = 37;
            this.btnSolicitarPrestamo.Text = "SOLICITAR PRESTAMOS";
            this.btnSolicitarPrestamo.UseVisualStyleBackColor = true;
            this.btnSolicitarPrestamo.Click += new System.EventHandler(this.btnSolicitarPrestamo_Click);
            // 
            // btnOrdenarLibros
            // 
            this.btnOrdenarLibros.Location = new System.Drawing.Point(474, 27);
            this.btnOrdenarLibros.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrdenarLibros.Name = "btnOrdenarLibros";
            this.btnOrdenarLibros.Size = new System.Drawing.Size(178, 42);
            this.btnOrdenarLibros.TabIndex = 36;
            this.btnOrdenarLibros.Text = "ORDENAR LIBROS";
            this.btnOrdenarLibros.UseVisualStyleBackColor = true;
            this.btnOrdenarLibros.Click += new System.EventHandler(this.btnOrdenarLibros_Click);
            // 
            // btnBuscarLibro
            // 
            this.btnBuscarLibro.Location = new System.Drawing.Point(281, 25);
            this.btnBuscarLibro.Margin = new System.Windows.Forms.Padding(2);
            this.btnBuscarLibro.Name = "btnBuscarLibro";
            this.btnBuscarLibro.Size = new System.Drawing.Size(178, 43);
            this.btnBuscarLibro.TabIndex = 35;
            this.btnBuscarLibro.Text = "BUSCAR LIBRO ";
            this.btnBuscarLibro.UseVisualStyleBackColor = true;
            this.btnBuscarLibro.Click += new System.EventHandler(this.btnBuscarLibro_Click);
            // 
            // btnRegistrarLibro
            // 
            this.btnRegistrarLibro.Location = new System.Drawing.Point(97, 25);
            this.btnRegistrarLibro.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrarLibro.Name = "btnRegistrarLibro";
            this.btnRegistrarLibro.Size = new System.Drawing.Size(178, 44);
            this.btnRegistrarLibro.TabIndex = 34;
            this.btnRegistrarLibro.Text = "REGISTRAR LIBRO";
            this.btnRegistrarLibro.UseVisualStyleBackColor = true;
            this.btnRegistrarLibro.Click += new System.EventHandler(this.btnRegistrarLibro_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1273, 650);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.DEVOLUCIONES);
            this.Controls.Add(this.dgvDevoluciones);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dgvPrestamos);
            this.Controls.Add(this.cbxCriterioOrdenamiento);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dgvResultadosBusqueda);
            this.Controls.Add(this.cbxCriterioBusqueda);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dgvLibros);
            this.Controls.Add(this.txtEstadoLibro);
            this.Controls.Add(this.txtLibroDevuelto);
            this.Controls.Add(this.txtLibroSolicitado);
            this.Controls.Add(this.txtUsuarioPrestamo);
            this.Controls.Add(this.txtBusqueda);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Titulo);
            this.Controls.Add(this.txtAnio);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.btnRegistrarDevolucion);
            this.Controls.Add(this.btnSolicitarPrestamo);
            this.Controls.Add(this.btnOrdenarLibros);
            this.Controls.Add(this.btnBuscarLibro);
            this.Controls.Add(this.btnRegistrarLibro);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevoluciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultadosBusqueda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label DEVOLUCIONES;
        private System.Windows.Forms.DataGridView dgvDevoluciones;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.ComboBox cbxCriterioOrdenamiento;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgvResultadosBusqueda;
        private System.Windows.Forms.ComboBox cbxCriterioBusqueda;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.TextBox txtEstadoLibro;
        private System.Windows.Forms.TextBox txtLibroDevuelto;
        private System.Windows.Forms.TextBox txtLibroSolicitado;
        private System.Windows.Forms.TextBox txtUsuarioPrestamo;
        private System.Windows.Forms.TextBox txtBusqueda;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Button btnRegistrarDevolucion;
        private System.Windows.Forms.Button btnSolicitarPrestamo;
        private System.Windows.Forms.Button btnOrdenarLibros;
        private System.Windows.Forms.Button btnBuscarLibro;
        private System.Windows.Forms.Button btnRegistrarLibro;
    }
}

