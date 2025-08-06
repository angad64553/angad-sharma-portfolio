using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace miniproject1.Controllers
{
    public class HomeController : Controller
    {
        public ViewResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SaveData(string inputName,string inputEmail,long? inputPhone,string inputSubject,string inputMessage)
        {
            SqlConnection con = new SqlConnection("Data Source=ANANT\\SQLEXPRESS;Initial Catalog=miniproject1;Integrated Security=True;");
            string query = $"insert into tbl_contact values('{inputName}',{inputPhone},'{inputEmail},'{inputSubject}','{inputMessage}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
             int result= cmd.ExecuteNonQuery();
            con.Close();

           
            if (result>0)
            {
                return Content("<script>alert('Thank you for contacting me');location.href='/home/index'</script>");
            }
            else
            {
                return Content("<script>alert('Record not added');location.href='/home/index'</script>");
            }
        }
    }
}