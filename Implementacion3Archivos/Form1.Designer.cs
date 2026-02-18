namespace Implementacion3Archivos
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
            btnCrearArchivo = new Button();
            btnCrearCarpeta = new Button();
            btnAbrir = new Button();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnEliminarInfo = new Button();
            btnGuardar = new Button();
            btnMover = new Button();
            btnCopiar = new Button();
            btnRenombrar = new Button();
            btnPropiedades = new Button();
            DgvIndice = new DataGridView();
            DgvDATAS = new DataGridView();
            DgvPropiedades = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtInformacion2 = new TextBox();
            txtInformacion = new TextBox();
            txtClave = new TextBox();
            txtBuscar = new TextBox();
            cmbArchivo = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)DgvIndice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DgvDATAS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DgvPropiedades).BeginInit();
            SuspendLayout();
            // 
            // btnCrearArchivo
            // 
            btnCrearArchivo.Location = new Point(356, 76);
            btnCrearArchivo.Name = "btnCrearArchivo";
            btnCrearArchivo.Size = new Size(125, 29);
            btnCrearArchivo.TabIndex = 0;
            btnCrearArchivo.Text = "Crear Archivo";
            btnCrearArchivo.UseVisualStyleBackColor = true;
            btnCrearArchivo.Click += btnCrearArchivo_Click;
            // 
            // btnCrearCarpeta
            // 
            btnCrearCarpeta.Location = new Point(356, 40);
            btnCrearCarpeta.Name = "btnCrearCarpeta";
            btnCrearCarpeta.Size = new Size(125, 29);
            btnCrearCarpeta.TabIndex = 1;
            btnCrearCarpeta.Text = "Crear Carpeta";
            btnCrearCarpeta.UseVisualStyleBackColor = true;
            btnCrearCarpeta.Click += btnCrearCarpeta_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(356, 111);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(125, 29);
            btnAbrir.TabIndex = 2;
            btnAbrir.Text = "Abrir Archivo";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(487, 75);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(125, 29);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar Info";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(356, 146);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(125, 29);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar Archivo";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(487, 40);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(125, 29);
            btnBuscar.TabIndex = 5;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnEliminarInfo
            // 
            btnEliminarInfo.Location = new Point(487, 110);
            btnEliminarInfo.Name = "btnEliminarInfo";
            btnEliminarInfo.Size = new Size(125, 29);
            btnEliminarInfo.TabIndex = 6;
            btnEliminarInfo.Text = "Eliminar Info";
            btnEliminarInfo.UseVisualStyleBackColor = true;
            btnEliminarInfo.Click += btnEliminarInfo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(487, 145);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(125, 29);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnMover
            // 
            btnMover.Location = new Point(618, 40);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(125, 29);
            btnMover.TabIndex = 8;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            btnMover.Click += btnMover_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(618, 76);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(125, 29);
            btnCopiar.TabIndex = 9;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Location = new Point(618, 110);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(125, 29);
            btnRenombrar.TabIndex = 10;
            btnRenombrar.Text = "Renombrar";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnPropiedades
            // 
            btnPropiedades.Location = new Point(618, 146);
            btnPropiedades.Name = "btnPropiedades";
            btnPropiedades.Size = new Size(125, 29);
            btnPropiedades.TabIndex = 11;
            btnPropiedades.Text = "Propiedades";
            btnPropiedades.UseVisualStyleBackColor = true;
            btnPropiedades.Click += btnPropiedades_Click;
            // 
            // DgvIndice
            // 
            DgvIndice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvIndice.Location = new Point(15, 222);
            DgvIndice.Name = "DgvIndice";
            DgvIndice.RowHeadersWidth = 51;
            DgvIndice.Size = new Size(162, 309);
            DgvIndice.TabIndex = 12;
            // 
            // DgvDATAS
            // 
            DgvDATAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvDATAS.Location = new Point(192, 222);
            DgvDATAS.Name = "DgvDATAS";
            DgvDATAS.RowHeadersWidth = 51;
            DgvDATAS.Size = new Size(436, 309);
            DgvDATAS.TabIndex = 13;
            // 
            // DgvPropiedades
            // 
            DgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvPropiedades.Location = new Point(670, 222);
            DgvPropiedades.Name = "DgvPropiedades";
            DgvPropiedades.RowHeadersWidth = 51;
            DgvPropiedades.Size = new Size(300, 320);
            DgvPropiedades.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 75);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 16;
            label1.Text = "Buscar";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 115);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 17;
            label2.Text = "Clave";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 148);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 18;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 183);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 19;
            label4.Text = "Celular";
            // 
            // txtInformacion2
            // 
            txtInformacion2.Location = new Point(94, 180);
            txtInformacion2.Name = "txtInformacion2";
            txtInformacion2.Size = new Size(125, 27);
            txtInformacion2.TabIndex = 21;
            // 
            // txtInformacion
            // 
            txtInformacion.Location = new Point(94, 141);
            txtInformacion.Name = "txtInformacion";
            txtInformacion.Size = new Size(125, 27);
            txtInformacion.TabIndex = 22;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(94, 108);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(125, 27);
            txtClave.TabIndex = 23;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(94, 75);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(125, 27);
            txtBuscar.TabIndex = 24;
            // 
            // cmbArchivo
            // 
            cmbArchivo.FormattingEnabled = true;
            cmbArchivo.Location = new Point(16, 12);
            cmbArchivo.Name = "cmbArchivo";
            cmbArchivo.Size = new Size(151, 28);
            cmbArchivo.TabIndex = 25;
            cmbArchivo.SelectedIndexChanged += cmbArchivo_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(983, 658);
            Controls.Add(cmbArchivo);
            Controls.Add(txtBuscar);
            Controls.Add(txtClave);
            Controls.Add(txtInformacion);
            Controls.Add(txtInformacion2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(DgvPropiedades);
            Controls.Add(DgvDATAS);
            Controls.Add(DgvIndice);
            Controls.Add(btnPropiedades);
            Controls.Add(btnRenombrar);
            Controls.Add(btnCopiar);
            Controls.Add(btnMover);
            Controls.Add(btnGuardar);
            Controls.Add(btnEliminarInfo);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(btnAbrir);
            Controls.Add(btnCrearCarpeta);
            Controls.Add(btnCrearArchivo);
            Name = "Form1";
            Text = "Gestor de Archivos - Secuencial, Indexado y Directo";
            ((System.ComponentModel.ISupportInitialize)DgvIndice).EndInit();
            ((System.ComponentModel.ISupportInitialize)DgvDATAS).EndInit();
            ((System.ComponentModel.ISupportInitialize)DgvPropiedades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCrearArchivo;
        private Button btnCrearCarpeta;
        private Button btnAbrir;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Button btnEliminarInfo;
        private Button btnGuardar;
        private Button btnMover;
        private Button btnCopiar;
        private Button btnRenombrar;
        private Button btnPropiedades;
        private DataGridView DgvIndice;
        private DataGridView DgvDATAS;
        private DataGridView DgvPropiedades;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtInformacion2;
        private TextBox txtInformacion;
        private TextBox txtClave;
        private TextBox txtBuscar;
        private ComboBox cmbArchivo;
    }
}
