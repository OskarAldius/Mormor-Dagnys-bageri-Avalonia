using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Testdata;

public class MormorDagnysDbContext(DbContextOptions options) : DbContext(options)
{

}

