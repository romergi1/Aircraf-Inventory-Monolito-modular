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
using Encripta;
using System.Collections.Generic; 

namespace AircraftSolutionManager
{
    public partial class Login : System.Web.UI.Page
    {
        
        Usuarios.Application.clsUsuarios objUsuarios = new Usuarios.Application.clsUsuarios();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                
            }

        }

        protected void btoEnviar_Click(object sender, EventArgs e)
        {
            ValidateUser();
        }

        protected void ValidateUser()
        {
            Encripta.Encripta objencripta = new Encripta.Encripta();
            DataSet dts = new DataSet();
            var txtError = string.Empty;  //
            string userName = this.Text1.Value.Trim();
            string password = this.Password1.Value.Trim();
            this.lblMessage.Text = string.Empty;


            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                txtError = "<div class='alert alert-danger'><strong>Error! Nombre de usuario o password incorrectos</strong><br /></div>";
                this.lblMessage.Text = txtError;
                this.lblMessage.Visible = true;
                return;
            }

            try
            {
                List<string> objparamu = new List<string>();
                objparamu.Add(userName);
                objparamu.Add(password);


                dts = objUsuarios.Fn_ValidateUser(objparamu);

                if (dts.Tables[0].Rows.Count <= 0)
                {
                    txtError = "<div class='alert alert-danger'><strong>Error! NO EXISTEN DATOS</strong><br /></div>";
                    this.lblMessage.Text = txtError;
                    this.lblMessage.Visible = true;
                    return;
                }
                else
                {
                    this.lblMessage.Text = "";
                    this.lblMessage.Visible = false;
                }

                string _userName = dts.Tables[0].Rows[0]["username"].ToString().Trim();
                string _password = dts.Tables[0].Rows[0]["password"].ToString().Trim();
                string despassowrd = objencripta.mDesencriptar(_password);

                if (password == despassowrd)
                {
                    this.Response.Redirect("menuPrincipal.aspx");
                }
                else
                {
                    txtError = "<div class='alert alert-danger'><strong>Error! Nombre de usuario o password incorrectos</strong><br /></div>";
                    this.lblMessage.Text = txtError;
                    this.lblMessage.Visible = true;
                    return;
                }


            }
            catch (Exception ex)
            {

            }
        }
    }

}