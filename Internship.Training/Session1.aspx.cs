using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Internship.Training
{
    public partial class Session1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Session["Name"]=txtName.Text;
            Session["Contact"] = txtContact.Text;
            //Session.Timeout = 90;
            Response.Redirect("Session2.aspx");
        }
    }
}