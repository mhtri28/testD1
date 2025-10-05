using Microsoft.EntityFrameworkCore;

namespace SM.Infrastructure.Database;

public class AppDbContext(DbContextOptions options) : DbContext;