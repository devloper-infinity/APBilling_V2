using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vendor_Portal
{
    public partial class MIS : System.Web.UI.MasterPage
    {
        string conStr = ConfigurationManager.ConnectionStrings["MainCon"].ConnectionString;
        DataTable dtMenus = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {

            //int LoginID = int.Parse(HttpContext.Current.User.Identity.Name.ToString());
            //if (LoginID == 5  || LoginID == 235 || LoginID == 8128)
            //{
            //    li_MasterSection.Visible = true;
            //    li_UpdateClientInvoice.Visible = true;
            //    li_UpdatePaidDate.Visible = true;
            //    li_UpdatePaidDateOther.Visible = true;
            //    li_CanopyMGTReport.Visible = true;
            //    li_IPSMGTReport.Visible = true;
            //    Menu_Billing.Visible = true;
            //    Menu_SalesInvoice.Visible = true;
            //}

            //else if (LoginID == 12)
            //{
            //    li_MasterSection.Visible = true;
            //    li_UpdateClientInvoice.Visible = true;
            //    li_UpdatePaidDate.Visible = true;
            //    li_UpdatePaidDateOther.Visible = true;
            //    li_CanopyMGTReport.Visible = true;
            //    li_IPSMGTReport.Visible = true;
            //    Menu_Billing.Visible = true;
            //    Menu_SalesInvoice.Visible = false;
            //}


            //else if (LoginID == 209)
            //{
            //    //Menu_SalesInvoice.Visible = true;

            //    li_MasterSection.Visible = true;
            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    li2.Visible = false;
            //    li3.Visible = false;
            //    li1.Visible = false;
            //    Menu_Billing.Visible = false;
            //    Menu_SalesInvoice.Visible = true;
            //}

            //else if (LoginID == 291) //PPL
            //{
            //    // li_InvApproval.Visible = true;
            //    //li_AddInv.Visible = false;
            //    //li_InvoiceSection.Visible = false;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = false;
            //    // li_OtherInvoices.Visible = false;
            //    // li_InvReconci.Visible = false;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = false;
            //    // li_ERPExcelFormat.Visible = false;
            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    //li_AddInvSales.Visible = false;
            //    //li_AddInvSales.Visible = false;

            //    Menu_SalesInvoice.Visible = false;


            //}

            //else if (LoginID == 9771) //GYN
            //{
            //    // li_AddInv.Visible = true;
            //    // li_InvApproval.Visible = false;
            //    // li_InvoiceSection.Visible = false;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = false;
            //    //li_OtherInvoices.Visible = false;
            //    //li_InvReconci.Visible = false;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = false;
            //    //  li_ERPExcelFormat.Visible = false;
            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    //li_AddInvSales.Visible = false;
            //    //li_AddInvSales.Visible = true;
            //    Menu_SalesInvoice.Visible = false;
            //}

            //else if (LoginID == 9251) //MPV
            //{
            //    li_UpdateClientInvoice.Visible = true;
            //    li_UpdatePaidDate.Visible = true;
            //    li_UpdatePaidDateOther.Visible = true;

            //    //li_AddInv.Visible = false;
            //    //li_InvApproval.Visible = false;
            //    //li_InvoiceSection.Visible = false;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = false;
            //    // li_OtherInvoices.Visible = false;
            //    // li_InvReconci.Visible = false;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = false;
            //    // li_ERPExcelFormat.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    Menu_SalesInvoice.Visible = false;
            //}

            //else if (LoginID == 394 || LoginID == 9858 || LoginID == 9852) //IT
            //{
            //    // li_AddInv.Visible = true;
            //    // li_InvApproval.Visible = true;
            //    // li_InvoiceSection.Visible = true;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = false;
            //    // li_OtherInvoices.Visible = false;
            //    // li_InvReconci.Visible = false;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = false;
            //    //  li_ERPExcelFormat.Visible = false;

            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    Menu_SalesInvoice.Visible = false;
            //}

            //else if (LoginID == 9961)
            //{
            //    //li_InvoiceSection.Visible = true;
            //    // li_AddInv.Visible = true;
            //    //  li_InvApproval.Visible = true;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = false;
            //    //li_OtherInvoices.Visible = true;
            //    //li_InvReconci.Visible = true;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = true;
            //    // li_ERPExcelFormat.Visible = false;
            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = true;
            //    li_IPSMGTReport.Visible = false;
            //    Menu_SalesInvoice.Visible = false;
            //}

            //else if (LoginID == 6959 || LoginID == 292 || LoginID == 277 || LoginID == 216)  // Canopy for 
            //{
            //    // li_InvoiceSection.Visible = true;
            //    // li_AddInv.Visible = true;
            //    // li_InvApproval.Visible = true;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = true;
            //    //  li_OtherInvoices.Visible = true;
            //    //li_InvReconci.Visible = true;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = false;
            //    // li_ERPExcelFormat.Visible = true;
            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    Menu_SalesInvoice.Visible = false;
            //}

            //else
            //{

            //    // li_AddInv.Visible = false;
            //    // li_InvApproval.Visible = false;
            //    // li_InvoiceSection.Visible = false;
            //    li_MasterSection.Visible = false;
            //    li_RemoteUW.Visible = false;
            //    // li_OtherInvoices.Visible = false;
            //    // li_InvReconci.Visible = false;
            //    li_IPSReport.Visible = false;
            //    li_CanopyReport.Visible = false;
            //    // li_ERPExcelFormat.Visible = false;
            //    li_UpdateClientInvoice.Visible = false;
            //    li_UpdatePaidDate.Visible = false;
            //    li_UpdatePaidDateOther.Visible = false;
            //    li_CanopyMGTReport.Visible = false;
            //    li_IPSMGTReport.Visible = false;
            //    Menu_SalesInvoice.Visible = false;
            //}

            if (!IsPostBack)
            {
                BindMenus();
            }
        }
        private void BindMenus()
        {
            if (!int.TryParse(HttpContext.Current.User?.Identity?.Name, out int loginId))
                return;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("usp_GetUserAllowedMenus", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeID", loginId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptParentMenu.DataSource = dt.AsEnumerable()
                .GroupBy(r => new
                {
                    ParentMenuID = r.Field<int>("ParentMenuID"),
                    ParentName = r.Field<string>("ParentName")
                })
                .Select(pg =>
                {
                    var subMenus = pg
                        .GroupBy(r => new
                        {
                            MenuMasterID = r.Field<int>("MenuMasterID"),
                            MasterName = r.Field<string>("MasterName")
                        })
                        .Select(mg => new
                        {
                            mg.Key.MasterName,
                            ChildMenus = mg.Select(r => new
                            {
                                PageName = r.Field<string>("PageName"),
                                PageURL = r.Field<string>("PageURL")
                            }).ToList()
                        })
                        .ToList();

                    bool hasSubMenus = subMenus.Count > 1;

                    return new
                    {
                        pg.Key.ParentName,
                        HasSubMenus = hasSubMenus,
                        DirectPages = hasSubMenus
                            ? subMenus.Take(0).SelectMany(s => s.ChildMenus).ToList()
                            : subMenus.SelectMany(s => s.ChildMenus).ToList(),
                        SubMenus = subMenus
                    };
                })
                .ToList();

            rptParentMenu.DataBind();
        }

    }
}