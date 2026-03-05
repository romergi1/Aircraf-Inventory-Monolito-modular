using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace AircraftSolutionManager
{
    public partial class _Default : System.Web.UI.Page
    {
        Modules.Aviones.Application.ClspuenteAdminAvion objetoNegocio = new Modules.Aviones.Application.ClspuenteAdminAvion();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                
                cargaListas();
                              
            }
        }

        public void cargaListas()
        {
            DataSet dtsDatosLista = new DataSet();
            dtsDatosLista = objetoNegocio.SELECCION_TIPOS_AVION();


            

            this.DropDownListTipoAvion.DataSource = dtsDatosLista.Tables[0];
            this.DropDownListTipoAvion.DataValueField = "ID_TIPO_AVION";
            this.DropDownListTipoAvion.DataTextField = "descripcion";
            this.DropDownListTipoAvion.DataBind();

            DropDownListTipoAvion.Items.Insert(0, new ListItem("--- Seleccione ---", "0"));

            dtsDatosLista.Clear();

            

            dtsDatosLista = objetoNegocio.SELECCION_EMPRESAS();
            this.DropDownListEmpresAvion.DataSource = dtsDatosLista.Tables[0];
            this.DropDownListEmpresAvion.DataValueField = "id_empresa";
            this.DropDownListEmpresAvion.DataTextField = "descripcion";
            this.DropDownListEmpresAvion.DataBind();
            DropDownListEmpresAvion.Items.Insert(0, new ListItem("--- Seleccione ---", "0"));
            dtsDatosLista.Clear();
                
        }

        
        protected void Button4_Click(object sender, EventArgs e)
        {
            INSERTAR_ACTUALIZAR_ADMIN_AVION();
        }

        public void PROXIMO_CODIGO_AVION()
        {
            DataSet dtsProxCodigo = new DataSet();
            dtsProxCodigo = objetoNegocio.SELECCION_CODIGO_PROXIMO_AVION();

            string codigoProx = string.Empty;
            codigoProx = dtsProxCodigo.Tables[0].Rows[0]["CODIGO_AVION"].ToString().Trim();
            this.TextBoxCodigoAvion.Text = codigoProx;
        }


        public void INSERTAR_ACTUALIZAR_ADMIN_AVION()
        {
            DataSet dtsInsertar;

            int id_avion;
            string descripcion_avion;
            int id_empresa;
            int id_tipo_avion;
            int numero_pasa;
            string capacidad_carga;
            string resultadoOperacion;

            this.LabelResp.Text = string.Empty;
          

            try
            {
                id_avion = Convert.ToInt16(this.TextBoxCodigoAvion.Text);
                descripcion_avion = this.TextBoxDescripcionAvion.Text;
                id_empresa = Convert.ToInt16(this.DropDownListEmpresAvion.SelectedValue);
                id_tipo_avion = Convert.ToInt16(this.DropDownListTipoAvion.SelectedValue);
                numero_pasa = Convert.ToInt16(this.TextBoxNumeroPasa.Text);
                capacidad_carga = this.TextBoxCapacidadCarga.Text;

                if(id_empresa.Equals(0) || id_tipo_avion.Equals(0))
                {
                    this.LabelResp.Text = "<script>window.alert('SELECCIONE LOS ITEMS VALIDOS DE LAS LISTAS DESPLEGABLES.');</script>";
                    return;
                }

                dtsInsertar = objetoNegocio.INSERTAR_ACTUALIZAR_AVION(id_avion, descripcion_avion, id_empresa, id_tipo_avion, numero_pasa, capacidad_carga);

                resultadoOperacion = dtsInsertar.Tables[0].Rows[0]["OPERACION"].ToString().Trim();
                this.TextBoxCodigoAvion.Text = dtsInsertar.Tables[0].Rows[0]["id_avion"].ToString().Trim();

                if (resultadoOperacion.Equals("ACTUALIZA"))
                    this.LabelResp.Text = "<script>window.alert('ACTUALIZADO');</script>";
                else
                    this.LabelResp.Text = "<script>window.alert('INSERTADO');</script>";

                this.gvDatos.Visible = false;
                this.gvDatos.DataBind();
            }
            catch(Exception ex)
            {
                this.LabelResp.Text = "<script>window.alert('OPERACION DE INSERCION O ACTUALIZACION FALLIDA, LOS DATOS DEL FORMULARIO NO PUEDEN ESTAR INCOMPLETOS.');</script>";
                this.TextBoxCodigoAvion.Text = string.Empty;
                
            }
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            CONSULTAR_AVION();
        }

        public void CONSULTAR_AVION()
        {
            DataSet dtsSeleccionAvion;
            int id_avion;
            string descripcion_avion;
            string id_empresa;
            string id_tipo_avion;
            string numero_pasa;
            string capacidad_carga;            

            if (this.TextBoxCodigoAvion.Text.Equals(string.Empty))
            {
                id_avion = 0;
            }
            else
            {
                id_avion = Convert.ToInt16(this.TextBoxCodigoAvion.Text);
            }

            dtsSeleccionAvion = objetoNegocio.SELECCION_AVION(id_avion);

            if (dtsSeleccionAvion.Tables[0].Rows.Count <= 0)
            {
                this.LabelResp.Text = "<script>window.alert('NO EXISTEN DATOS');</script>";
                return;
            }
            else
            {
                this.LabelResp.Text = string.Empty;
            }

            if (id_avion.Equals(0))
            {
                this.gvDatos.Visible = true;
                this.gvDatos.DataSource = dtsSeleccionAvion.Tables[0];
                this.gvDatos.DataBind();
            }
            else
            {
                this.gvDatos.Visible = false;
                descripcion_avion = dtsSeleccionAvion.Tables[0].Rows[0]["DESCRIP_AVION"].ToString().Trim();
                id_empresa = dtsSeleccionAvion.Tables[0].Rows[0]["ID_EMPRESA"].ToString().Trim();
                id_tipo_avion = dtsSeleccionAvion.Tables[0].Rows[0]["ID_TIPO_AVION"].ToString().Trim();
                numero_pasa = dtsSeleccionAvion.Tables[0].Rows[0]["NUMERO_PASA"].ToString().Trim();
                capacidad_carga = dtsSeleccionAvion.Tables[0].Rows[0]["CAPACIDAD_CARGA"].ToString().Trim();

                this.TextBoxDescripcionAvion.Text = descripcion_avion;
                this.TextBoxNumeroPasa.Text = numero_pasa;
                this.TextBoxCapacidadCarga.Text = capacidad_carga;

                for (int r = 0; r < this.DropDownListEmpresAvion.Items.Count; r++)
                {
                    if (this.DropDownListEmpresAvion.Items[r].Value.Trim() == id_empresa)
                    {
                        this.DropDownListEmpresAvion.SelectedIndex = r;
                        r = this.DropDownListEmpresAvion.Items.Count;
                    }
                }

                for (int t = 0; t < this.DropDownListTipoAvion.Items.Count; t++)
                {
                    if (this.DropDownListTipoAvion.Items[t].Value.Trim() == id_tipo_avion)
                    {
                        this.DropDownListTipoAvion.SelectedIndex = t;
                        t = this.DropDownListTipoAvion.Items.Count;
                    }

                }	

            }
                        
        }

        protected void gvDatos_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            OBTENER_AVION_DESDE_GRILLA(e.NewSelectedIndex);
        }

        public void OBTENER_AVION_DESDE_GRILLA(int index)
        {
            this.TextBoxCodigoAvion.Text = gvDatos.Rows[index].Cells[1].Text.Trim();
            CONSULTAR_AVION();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            this.Response.Redirect(this.Request.Url.AbsolutePath);
            
        }

        public void ELIMINAR_AVION()
        {
            try
            {
                int id_avion;
                bool respuesta;
                id_avion = Convert.ToInt16(this.TextBoxCodigoAvion.Text);
                respuesta = objetoNegocio.ELIMINAR_AVION(id_avion);

                if (respuesta)
                {
                    this.LabelResp.Text = "<script>window.alert('ELIMINADO.');</script>";                    
                    return;
                }
                else
                {
                    this.LabelResp.Text = "<script>window.alert('ERROR EN LA OPERACION SOLICITADA.');</script>";
                    return;
                }
            }
            catch(Exception e)
            {
                this.LabelResp.Text = "<script>window.alert('ERROR EN LA OPERACION SOLICITADA.');</script>";
                return;
            }
            
            
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            ELIMINAR_AVION();
            ClearControls(this);
            this.TextBoxCodigoAvion.Text = "0";
            this.gvDatos.Visible = false;
            this.gvDatos.DataBind();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            DataSet dtsSeleccionAvion;
            dtsSeleccionAvion = objetoNegocio.SELECCION_AVION(0);
            this.LabelResp.Text = string.Empty;

            if (dtsSeleccionAvion.Tables[0].Rows.Count <= 0)
            {
                this.LabelResp.Text = "<script>window.alert('NO EXISTEN DATOS');</script>";
                return;
            }
            else
            {
                this.LabelResp.Text = string.Empty;
            }


            this.gvDatos.Visible = true;
            this.gvDatos.DataSource = dtsSeleccionAvion.Tables[0];
            this.gvDatos.DataBind();
        }

        protected void DropDownListTipoAvion_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.LabelResp.Text = string.Empty;
        }

        protected void DropDownListEmpresAvion_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.LabelResp.Text = string.Empty;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            this.Response.Redirect("menuPrincipal.aspx");
        }


        public static void ClearControls(Control root)
        {
            foreach (Control c in root.Controls)
            {

                if (c.HasControls())
                    ClearControls(c);


                if (c is TextBox tb)
                {
                    tb.Text = string.Empty;
                }
                else if (c is DropDownList ddl)
                {
                    ddl.ClearSelection();
                    if (ddl.Items.Count > 0) ddl.SelectedIndex = 0; // opcional
                }
                else if (c is ListBox lb)
                {
                    lb.ClearSelection();
                }
                else if (c is CheckBox cb)
                {
                    cb.Checked = false;
                }
                else if (c is RadioButton rb)
                {
                    rb.Checked = false;
                }
                else if (c is RadioButtonList rbl)
                {
                    rbl.ClearSelection();
                }
                else if (c is CheckBoxList cbl)
                {
                    foreach (ListItem item in cbl.Items) item.Selected = false;
                }
                else if (c is HiddenField hf)
                {
                    hf.Value = string.Empty;
                }
                //else if (c is Label lbl)
                //{

                //    lbl.Text = string.Empty;
                //}
            }
        }

    }
   }
