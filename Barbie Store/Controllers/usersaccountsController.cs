using Barbie_Store.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;





public class usersaccountsController : Controller
{
    private readonly Barbie_StoreContext _context;

    public usersaccountsController(Barbie_StoreContext context)
    {
        _context = context;
    }

    // GET: USERSACCOUNTSS
    public async Task<IActionResult> Index()
    {
        return View(await _context.usersaccounts.ToListAsync());
    }

    // GET: USERSACCOUNTSS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usersaccounts = await _context.usersaccounts
            .FirstOrDefaultAsync(m => m.Id == id);

        if (usersaccounts == null)
        {
            return NotFound();
        }

        return View(usersaccounts);
    }

    // GET: USERSACCOUNTSS/Create
    public IActionResult Create()
    {
        return View();
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("name,pass")] usersaccounts cli)
    {
        SqlConnection conn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BarbieStoreDB;Integrated Security=True;Encrypt=False");

        conn.Open();
        string sql;

        sql = "select * from usersaccounts where name = '" + cli.name + "'";

        SqlCommand comm = new SqlCommand(sql, conn);
        SqlDataReader reader = comm.ExecuteReader();

        if (reader.Read())
        {
            ViewData["message"] = "name already exists";
            reader.Close();
        }
        else
        {
            reader.Close();

            MD5 md5 = new MD5CryptoServiceProvider();

            string paa = Encoding.ASCII.GetString(
                md5.ComputeHash(ASCIIEncoding.Default.GetBytes(cli.pass)));

            cli.role = "admin";

            sql = "insert into usersaccounts (name,pass,role) values ('" +
            cli.name + "','" + paa + "','" + cli.role + "')";

            comm = new SqlCommand(sql, conn);
            comm.ExecuteNonQuery();
            conn.Close();
            return RedirectToAction("Index");

        }

        conn.Close();

        return View();
    }
    // GET/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usersaccounts = await _context.usersaccounts.FindAsync(id);

        if (usersaccounts == null)
        {
            return NotFound();
        }

        return View(usersaccounts);
    }

    // POST: Edit

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,name,pass,role")] usersaccounts usersaccounts)
    {
        if (id != usersaccounts.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(usersaccounts);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsersaccountsExists(usersaccounts.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        return View(usersaccounts);
    }

    // GET: USERSACCOUNTSS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usersaccounts = await _context.usersaccounts
            .FirstOrDefaultAsync(m => m.Id == id);

        if (usersaccounts == null)
        {
            return NotFound();
        }

        return View(usersaccounts);
    }

    // POST: USERSACCOUNTSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var usersaccounts = await _context.usersaccounts.FindAsync(id);

        if (usersaccounts != null)
        {
            _context.usersaccounts.Remove(usersaccounts);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool UsersaccountsExists(int? id)
    {
        return _context.usersaccounts.Any(e => e.Id == id);
    }






    public async Task<IActionResult> searchall()
    {
        usersaccounts brItem = new usersaccounts();

        return View(brItem);
    }

    [HttpPost]
    public async Task<IActionResult> searchall(string tit)
    {
        var bkItems = await _context.usersaccounts
            .FromSqlRaw("select * from usersaccounts where name = '" + tit + "' ")
            .FirstOrDefaultAsync();

        return View(bkItems);
    }


    public IActionResult login()
    {
        if (!HttpContext.Request.Cookies.ContainsKey("Name"))
            return View();
        else
        {
            string na = HttpContext.Request.Cookies["Name"].ToString();
            string ro = HttpContext.Request.Cookies["Role"].ToString();

            HttpContext.Session.SetString("Name", na);
            HttpContext.Session.SetString("Role", ro);

            if (ro == "customer")
                return RedirectToAction("customer_home", "usersaccounts");
            else if (ro == "admin")
                return RedirectToAction("admin_home", "usersaccounts");
            else
                return View();
        }
    }

    [HttpPost, ActionName("login")]
    public async Task<IActionResult> login(string na, string pa, string auto)
    {



        MD5 md5 = new MD5CryptoServiceProvider();

        string paa = Encoding.ASCII.GetString(
            md5.ComputeHash(ASCIIEncoding.Default.GetBytes(pa)));



        var ur = await _context.usersaccounts.FromSqlRaw(
            "SELECT * FROM usersaccounts where name = {0} and pass = {1}",
            na, paa
        ).FirstOrDefaultAsync();

        if (ur != null)
        {
            int id = ur.Id;
            string na1 = ur.name;
            string ro = ur.role;

            HttpContext.Session.SetString("userid", Convert.ToString(id));
            HttpContext.Session.SetString("Name", na1);
            HttpContext.Session.SetString("Role", ro);

            if (auto == "on")
            {
                HttpContext.Response.Cookies.Append("Name", na1);
                HttpContext.Response.Cookies.Append("Role", ro);
            }

            if (ro == "customer")
                return RedirectToAction("customer_home", "usersaccounts");
            else if (ro == "admin")
                return RedirectToAction("admin_home", "usersaccounts");
            else
                return View();
        }
        else
        {
            ViewData["Message"] = "wrong user name password";
            return View();
        }
    }








    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        HttpContext.Response.Cookies.Delete("Name");
        HttpContext.Response.Cookies.Delete("Role");

        return RedirectToAction("login", "usersaccounts");
    }




    public IActionResult registration()
    {
        return View();
    }

    [HttpPost]
    public IActionResult registration(
        [Bind("name,email,job,gender,married,location")] customer cust,
        [Bind("name,pass,role")] usersaccounts acc)
    {
        var builder = WebApplication.CreateBuilder();

        string conStr = builder.Configuration.GetConnectionString("Barbie_StoreContext");

        SqlConnection conn = new SqlConnection(conStr);

        MD5 md5 = new MD5CryptoServiceProvider();

        string paa = Encoding.ASCII.GetString(
            md5.ComputeHash(ASCIIEncoding.Default.GetBytes(acc.pass)));

        conn.Open();

        string sql;

        sql = "select * from usersaccounts where name = '" +
              acc.name + "' and pass = '" + paa + "' ";

        SqlCommand comm = new SqlCommand(sql, conn);

        SqlDataReader reader = comm.ExecuteReader();

        if (reader.Read())
        {
            ViewData["message"] = "name and password already exists";
            reader.Close();
        }
        else
        {
            reader.Close();

            sql = "insert into customer (name,email,job,married,gender,location) values ('" +
                  cust.name + "','" + cust.email + "','" + cust.job + "','" +
                  cust.married + "' ,'" + cust.gender + "','" + cust.location + "')";

            comm = new SqlCommand(sql, conn);
            comm.ExecuteNonQuery();

            acc.role = "customer";

            sql = "insert into usersaccounts (name,pass,role) values ('" +
                  acc.name + "','" + paa + "','" + acc.role + "')";

            comm = new SqlCommand(sql, conn);
            comm.ExecuteNonQuery();

            // Added: Get the registered customer ID
            sql = "select * from usersaccounts where name = '" + acc.name + "'";

            comm = new SqlCommand(sql, conn);
            reader = comm.ExecuteReader();

            if (reader.Read())
            {
                int id = Convert.ToInt32(reader["Id"]);

                HttpContext.Session.SetString("userid", Convert.ToString(id));
                HttpContext.Session.SetString("Name", acc.name);
                HttpContext.Session.SetString("Role", acc.role);

                reader.Close();
                conn.Close();

                return RedirectToAction("customer_home", "usersaccounts");
            }

            reader.Close();
            ViewData["message"] = "Could not retrieve user ID";
        }

        conn.Close();
        return View();
    }


    public async Task<IActionResult> customer_home()
    {
        await HttpContext.Session.LoadAsync();

        string? ro = HttpContext.Session.GetString("Role");

        if (ro != "customer")
            return RedirectToAction("login");

        ViewData["Name"] = HttpContext.Session.GetString("Name");

        return View(await _context.items.FromSqlRaw(
            "select * from items where discount = 'yes'"
        ).ToListAsync());
    }


    public IActionResult admin_home()
    {
        string? ro = HttpContext.Session.GetString("Role");

        if (ro != "admin")
            return RedirectToAction("login");

        ViewData["Name"] = HttpContext.Session.GetString("Name");

        return View();
    }







    public IActionResult email()
    {
        return View();
    }

    [HttpPost, ActionName("email")]
    [ValidateAntiForgeryToken]
    public IActionResult email(string address, string body)
    {
        SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");

        var mail = new MailMessage();

        mail.From = new MailAddress("lienayman23@gmail.com");
        mail.To.Add(address);
        mail.Subject = "Welcome to Barbie Store";
        mail.IsBodyHtml = true;
        mail.Body = body;

        SmtpServer.Port = 587;
        SmtpServer.UseDefaultCredentials = false;

        SmtpServer.Credentials =
            new System.Net.NetworkCredential(
                "lienayman23@gmail.com",
                "vovs ctft uzaz yiwj");

        SmtpServer.EnableSsl = true;
        SmtpServer.Send(mail);

        ViewData["Message"] = "Email sent.";

        return View();
    }
}