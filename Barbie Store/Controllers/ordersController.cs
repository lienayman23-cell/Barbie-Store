
using Barbie_Store.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Data.SqlClient;

public class ordersController : Controller
{
    private readonly Barbie_StoreContext _context;

    List<buyitems> Bbks = new List<buyitems>();

    public ordersController(Barbie_StoreContext context)
    {
        _context = context;
    }


   
    public async Task<IActionResult> Index()
    {
        var orItems = await _context.report.FromSqlRaw(
            "SELECT custname, SUM(total) as total FROM orders GROUP BY custname"
        ).ToListAsync();

        return View(orItems);
    }


    public async Task<IActionResult> ordersdetail(string? custname)
    {
        var orItems = await _context.orders.FromSqlRaw(
            "select * from orders where custname = {0} order by orderdate",
            custname
        ).ToListAsync();

        return View(orItems);
    }


    public async Task<IActionResult> Orderline(int? orid)
    {
        var buybk = await _context.orderline.FromSqlRaw(
            "select * from orderline where orderid = '" + orid + "' "
        ).ToListAsync();

        return View(buybk);
    }


    public async Task<IActionResult> MyOrder()
    {
        string? ctname = HttpContext.Session.GetString("Name");

        return View(await _context.orders.FromSqlRaw(
            "select * from orders where custname = '" + ctname + "' "
        ).ToListAsync());
    }



    public async Task<IActionResult> Buy()
    {
        await HttpContext.Session.LoadAsync();

        var sessionString = HttpContext.Session.GetString("Cart");

        if (sessionString is not null)
        {
            Bbks = JsonSerializer.Deserialize<List<buyitems>>(sessionString)
                   ?? new List<buyitems>();
        }

        if (Bbks.Count == 0)
        {
            TempData["BuyError"] = "Your cart is empty";
            return RedirectToAction("CartBuy");
        }

        string? ctname = HttpContext.Session.GetString("Name");

        if (string.IsNullOrEmpty(ctname))
        {
            return RedirectToAction("login", "usersaccounts");
        }

        
        if (Bbks.Any(bk => bk.quant <= 0))
        {
            TempData["BuyError"] = "Invalid quantity";
            return RedirectToAction("CartBuy");
        }

        foreach (var group in Bbks.GroupBy(bk => bk.Name))
        {
            var bkk = await _context.items.FirstOrDefaultAsync(
                x => x.name == group.Key);

            int requiredQuantity = group.Sum(bk => bk.quant);

            if (bkk == null ||
                bkk.quantity == null ||
                bkk.quantity < requiredQuantity)
            {
                TempData["BuyError"] =
                    "Not enough quantity for " + group.Key;

                return RedirectToAction("CartBuy");
            }
        }

        orders bkorder = new orders();

        bkorder.total = 0;
        bkorder.custname = ctname;
        bkorder.orderdate = DateTime.Today;

        _context.orders.Add(bkorder);
        await _context.SaveChangesAsync();

        int ordid = bkorder.Id;
        decimal tot = 0;

        foreach (var bk in Bbks.ToList())
        {
            orderline oline = new orderline();

            oline.orderid = ordid;
            oline.itemname = bk.Name;
            oline.itemquant = bk.quant;
            oline.itemprice = bk.Price;

            _context.orderline.Add(oline);
            await _context.SaveChangesAsync();

            var bkk = await _context.items.FirstOrDefaultAsync(
                x => x.name == bk.Name);

            bkk.quantity = bkk.quantity - bk.quant;

            _context.Update(bkk);
            await _context.SaveChangesAsync();

            tot = tot + (bk.quant * bk.Price);
        }

        bkorder.total = Convert.ToInt16(tot);

        _context.Update(bkorder);
        await _context.SaveChangesAsync();

        ViewData["Message"] = "Thank you See you again";

        Bbks = new List<buyitems>();

        HttpContext.Session.SetString(
            "Cart", JsonSerializer.Serialize(Bbks));

        return RedirectToAction("MyOrder");
    }



    

    public async Task<IActionResult> CatalogueBuy()
    {
        return View(await _context.items.ToListAsync());
    }


    public async Task<IActionResult> ItemBuyDetail(int? id)
    {
        var item = await _context.items.FindAsync(id);
        return View(item);
    }


    [HttpPost]
    public async Task<IActionResult> cartadd(int itemId, int quantity)
    {
        await HttpContext.Session.LoadAsync();

        var sessionString = HttpContext.Session.GetString("Cart");

        if (sessionString is not null)
        {
            Bbks = JsonSerializer.Deserialize<List<buyitems>>(sessionString);
        }

        var item = await _context.items.FromSqlRaw(
            "select * from items where Id= '" + itemId + "' "
        ).FirstOrDefaultAsync();

        if (quantity > item.quantity)
        {
            ViewData["message"] =
                "maximum order quantity should be " + item.quantity;

            return View("ItemBuyDetail", item);
        }
        else
        {
            Bbks.Add(new buyitems
            {
                Name = item.name,
                Price = item.price.Value,
                quant = quantity
            });

            HttpContext.Session.SetString(
                "Cart",
                JsonSerializer.Serialize(Bbks)
            );

            return RedirectToAction("CartBuy");
        }
    }


    public async Task<IActionResult> CartBuy()
    {
        await HttpContext.Session.LoadAsync();

        var sessionString = HttpContext.Session.GetString("Cart");

        if (sessionString is not null)
        {
            Bbks = JsonSerializer.Deserialize<List<buyitems>>(sessionString);
        }

        return View(Bbks);
    }


    
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var orders = await _context.orders
            .FirstOrDefaultAsync(m => m.Id == id);

        if (orders == null)
        {
            return NotFound();
        }

        return View(orders);
    }


    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,custname,orderdate,total")] orders orders)
    {
        if (ModelState.IsValid)
        {
            _context.Add(orders);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(orders);
    }


    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var orders = await _context.orders.FindAsync(id);

        if (orders == null)
        {
            return NotFound();
        }

        return View(orders);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,custname,orderdate,total")] orders orders)
    {
        if (id != orders.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(orders);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrdersExists(orders.Id))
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

        return View(orders);
    }


    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var orders = await _context.orders
            .FirstOrDefaultAsync(m => m.Id == id);

        if (orders == null)
        {
            return NotFound();
        }

        return View(orders);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var orders = await _context.orders.FindAsync(id);

        if (orders != null)
        {
            _context.orders.Remove(orders);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    private bool OrdersExists(int? id)
    {
        return _context.orders.Any(e => e.Id == id);
    }
}
