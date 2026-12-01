using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Barbie_Store.Models;
using System.Data.SqlClient;

public class itemsController : Controller
{
    private readonly Barbie_StoreContext _context;

    public itemsController(Barbie_StoreContext context)
    {
        _context = context;
    }



    public async Task<IActionResult> Index()
    {
        return View(await _context.items.ToListAsync());
    }


    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var items = await _context.items
            .FirstOrDefaultAsync(m => m.Id == id);

        if (items == null)
        {
            return NotFound();
        }

        return View(items);
    }



    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("Role") != "admin")
        {
            return RedirectToAction("login", "usersaccounts");
        }

        return View();
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IFormFile file,
        [Bind("Id,name,description,price,discount,category,quantity")] items items)
    {
        if (HttpContext.Session.GetString("Role") != "admin")
        {
            return RedirectToAction("login", "usersaccounts");
        }

        if (file != null)
        {
            string filename = file.FileName;

            string path = Path.GetFullPath(
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot\\images"));

            using (var filestream = new FileStream(
                Path.Combine(path, filename), FileMode.Create))
            {
                await file.CopyToAsync(filestream);
                items.imgfile = filename;
            }
        }

        {
            _context.Add(items);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(items);
    }


    public async Task<IActionResult> Edit(int? id)
    {
        if (HttpContext.Session.GetString("Role") != "admin")
        {
            return RedirectToAction("login", "usersaccounts");
        }

        if (id == null)
        {
            return NotFound();
        }

        var items = await _context.items.FindAsync(id);

        if (items == null)
        {
            return NotFound();
        }

        return View(items);
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        IFormFile? file,
        int? id,
        [Bind("Id,name,description,price,discount,category,quantity,imgfile")] items items)
    {
        if (HttpContext.Session.GetString("Role") != "admin")
        {
            return RedirectToAction("login", "usersaccounts");
        }

        if (id != items.Id)
        {
            return NotFound();
        }

        var oldItem = await _context.items
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (oldItem == null)
        {
            return NotFound();
        }

        if (file != null)
        {
            string filename = file.FileName;

            string path = Path.GetFullPath(
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot\\images"));

            using (var filestream = new FileStream(
                Path.Combine(path, filename), FileMode.Create))
            {
                await file.CopyToAsync(filestream);
                items.imgfile = filename;
            }
        }
        else
        {
            items.imgfile = oldItem.imgfile;
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(items);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemsExists(items.Id))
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

        return View(items);
    }


    public async Task<IActionResult> Delete(int? id)
    {
        if (HttpContext.Session.GetString("Role") != "admin")
        {
            return RedirectToAction("login", "usersaccounts");
        }

        if (id == null)
        {
            return NotFound();
        }

        var items = await _context.items
            .FirstOrDefaultAsync(m => m.Id == id);

        if (items == null)
        {
            return NotFound();
        }

        return View(items);
    }



    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (HttpContext.Session.GetString("Role") != "admin")
        {
            return RedirectToAction("login", "usersaccounts");
        }

        var items = await _context.items.FindAsync(id);

        if (items != null)
        {
            _context.items.Remove(items);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }



    public async Task<IActionResult> List()
    {
        var items = await _context.items
            .OrderBy(i => i.category)
            .ToListAsync();

        return View(items);
    }



    private bool ItemsExists(int id)
    {
        return _context.items.Any(e => e.Id == id);
    }



    public async Task<IActionResult> Dashboard()
    {
        string sql = "";

        var builder = WebApplication.CreateBuilder();

        string conStr = builder.Configuration
            .GetConnectionString("Barbie_StoreContext");

        SqlConnection conn = new SqlConnection(conStr);

        SqlCommand comm;
        conn.Open();

        sql = "SELECT COUNT(Id) FROM items where category =1";
        comm = new SqlCommand(sql, conn);
        ViewData["d1"] = (int)comm.ExecuteScalar();

        sql = "SELECT COUNT(Id) FROM items where category =2";
        comm = new SqlCommand(sql, conn);
        ViewData["d2"] = (int)comm.ExecuteScalar();

        sql = "SELECT COUNT(Id) FROM items where category =3";
        comm = new SqlCommand(sql, conn);
        ViewData["d3"] = (int)comm.ExecuteScalar();

        sql = "SELECT COUNT(Id) FROM items where category =4";
        comm = new SqlCommand(sql, conn);
        ViewData["d4"] = (int)comm.ExecuteScalar();

        sql = "SELECT COUNT(Id) FROM items";
        comm = new SqlCommand(sql, conn);
        ViewData["totalitems"] = (int)comm.ExecuteScalar();

        sql = "SELECT SUM(itemquant) FROM orderline";
        comm = new SqlCommand(sql, conn);
        ViewData["totalordered"] = comm.ExecuteScalar();

        conn.Close();

        return View();
    }
}