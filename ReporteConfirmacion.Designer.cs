namespace WindowsFormsApp1
{
    partial class ReporteConfirmacion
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.confirmacionConexion = new WindowsFormsApp1.ReportesConfirmacion.ConfirmacionConexion();
            this.confirmacionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.confirmacionTableAdapter = new WindowsFormsApp1.ReportesConfirmacion.ConfirmacionConexionTableAdapters.ConfirmacionTableAdapter();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.confirmacionConexion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.confirmacionBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.confirmacionBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "WindowsFormsApp1.ReportesConfirmacion.Categorias.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(800, 450);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // confirmacionConexion
            // 
            this.confirmacionConexion.DataSetName = "ConfirmacionConexion";
            this.confirmacionConexion.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // confirmacionBindingSource
            // 
            this.confirmacionBindingSource.DataMember = "Confirmacion";
            this.confirmacionBindingSource.DataSource = this.confirmacionConexion;
            // 
            // confirmacionTableAdapter
            // 
            this.confirmacionTableAdapter.ClearBeforeFill = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(38, 51);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 1;
            this.textBox1.Visible = false;
            // 
            // ReporteConfirmacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.reportViewer1);
            this.Name = "ReporteConfirmacion";
            this.Text = "ReporteConfirmacion";
            this.Load += new System.EventHandler(this.ReporteConfirmacion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.confirmacionConexion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.confirmacionBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private ReportesConfirmacion.ConfirmacionConexion confirmacionConexion;
        private System.Windows.Forms.BindingSource confirmacionBindingSource;
        private ReportesConfirmacion.ConfirmacionConexionTableAdapters.ConfirmacionTableAdapter confirmacionTableAdapter;
        private System.Windows.Forms.TextBox textBox1;
    }
}