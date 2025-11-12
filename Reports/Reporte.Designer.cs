namespace Reports
{
    partial class Reporte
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
            this.materialComboBoxReportes = new MaterialSkin.Controls.MaterialComboBox();
            this.materialListView1 = new MaterialSkin.Controls.MaterialListView();
            this.materialButtonMostrar = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonExportar = new MaterialSkin.Controls.MaterialButton();
            this.materialLabelTexto = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();
            // 
            // materialComboBoxReportes
            // 
            this.materialComboBoxReportes.AutoResize = false;
            this.materialComboBoxReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialComboBoxReportes.Depth = 0;
            this.materialComboBoxReportes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.materialComboBoxReportes.DropDownHeight = 174;
            this.materialComboBoxReportes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.materialComboBoxReportes.DropDownWidth = 121;
            this.materialComboBoxReportes.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.materialComboBoxReportes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialComboBoxReportes.FormattingEnabled = true;
            this.materialComboBoxReportes.IntegralHeight = false;
            this.materialComboBoxReportes.ItemHeight = 43;
            this.materialComboBoxReportes.Location = new System.Drawing.Point(16, 133);
            this.materialComboBoxReportes.MaxDropDownItems = 4;
            this.materialComboBoxReportes.MouseState = MaterialSkin.MouseState.OUT;
            this.materialComboBoxReportes.Name = "materialComboBoxReportes";
            this.materialComboBoxReportes.Size = new System.Drawing.Size(335, 49);
            this.materialComboBoxReportes.StartIndex = 0;
            this.materialComboBoxReportes.TabIndex = 3;
            // 
            // materialListView1
            // 
            this.materialListView1.AutoSizeTable = false;
            this.materialListView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialListView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.materialListView1.Depth = 0;
            this.materialListView1.FullRowSelect = true;
            this.materialListView1.HideSelection = false;
            this.materialListView1.Location = new System.Drawing.Point(16, 200);
            this.materialListView1.MinimumSize = new System.Drawing.Size(200, 100);
            this.materialListView1.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialListView1.MouseState = MaterialSkin.MouseState.OUT;
            this.materialListView1.Name = "materialListView1";
            this.materialListView1.OwnerDraw = true;
            this.materialListView1.Size = new System.Drawing.Size(842, 306);
            this.materialListView1.TabIndex = 4;
            this.materialListView1.UseCompatibleStateImageBehavior = false;
            this.materialListView1.View = System.Windows.Forms.View.Details;
            // 
            // materialButtonMostrar
            // 
            this.materialButtonMostrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonMostrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonMostrar.Depth = 0;
            this.materialButtonMostrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.materialButtonMostrar.HighEmphasis = true;
            this.materialButtonMostrar.Icon = null;
            this.materialButtonMostrar.Location = new System.Drawing.Point(380, 133);
            this.materialButtonMostrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonMostrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonMostrar.Name = "materialButtonMostrar";
            this.materialButtonMostrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonMostrar.Size = new System.Drawing.Size(90, 36);
            this.materialButtonMostrar.TabIndex = 5;
            this.materialButtonMostrar.Text = "Mostrar";
            this.materialButtonMostrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonMostrar.UseAccentColor = false;
            this.materialButtonMostrar.UseVisualStyleBackColor = true;
            this.materialButtonMostrar.Click += new System.EventHandler(this.materialButtonMostrar_Click);
            // 
            // materialButtonExportar
            // 
            this.materialButtonExportar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonExportar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonExportar.Depth = 0;
            this.materialButtonExportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.materialButtonExportar.HighEmphasis = true;
            this.materialButtonExportar.Icon = null;
            this.materialButtonExportar.Location = new System.Drawing.Point(478, 133);
            this.materialButtonExportar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonExportar.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonExportar.Name = "materialButtonExportar";
            this.materialButtonExportar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonExportar.Size = new System.Drawing.Size(140, 36);
            this.materialButtonExportar.TabIndex = 6;
            this.materialButtonExportar.Text = "Exportar a PDF";
            this.materialButtonExportar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonExportar.UseAccentColor = false;
            this.materialButtonExportar.UseVisualStyleBackColor = true;
            this.materialButtonExportar.Click += new System.EventHandler(this.materialButtonExportar_Click);
            // 
            // materialLabelTexto
            // 
            this.materialLabelTexto.AutoSize = true;
            this.materialLabelTexto.Depth = 0;
            this.materialLabelTexto.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabelTexto.Location = new System.Drawing.Point(13, 100);
            this.materialLabelTexto.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabelTexto.Name = "materialLabelTexto";
            this.materialLabelTexto.Size = new System.Drawing.Size(141, 19);
            this.materialLabelTexto.TabIndex = 7;
            this.materialLabelTexto.Text = "Seleccionar Reporte";
            // 
            // Reporte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 518);
            this.Controls.Add(this.materialLabelTexto);
            this.Controls.Add(this.materialButtonExportar);
            this.Controls.Add(this.materialButtonMostrar);
            this.Controls.Add(this.materialListView1);
            this.Controls.Add(this.materialComboBoxReportes);
            this.Name = "Reporte";
            this.Text = "Reporte";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialComboBox materialComboBoxReportes;
        private MaterialSkin.Controls.MaterialListView materialListView1;
        private MaterialSkin.Controls.MaterialButton materialButtonMostrar;
        private MaterialSkin.Controls.MaterialButton materialButtonExportar;
        private MaterialSkin.Controls.MaterialLabel materialLabelTexto;
    }
}

