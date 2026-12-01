using Barbie_Store.Models;
using Microsoft.EntityFrameworkCore;

public class Barbie_StoreContext(DbContextOptions<Barbie_StoreContext> options) : DbContext(options)
{
    public DbSet<Barbie_Store.Models.items> items { get; set; } = default!;

    public DbSet<Barbie_Store.Models.usersaccounts> usersaccounts { get; set; } = default!;

    public DbSet<Barbie_Store.Models.customer> customer { get; set; } = default!;

    public DbSet<Barbie_Store.Models.orders> orders { get; set; } = default!;

    public DbSet<Barbie_Store.Models.orderline> orderline { get; set; } = default!;


    public virtual DbSet<report> report { get; set; }


}
