using Microsoft.EntityFrameworkCore;
using NarcRepository.Models;

namespace NarcRepository.Context;

public class DatabaseContext : DbContext
{
    public DbSet<SampleEntity> SampleEntities { get; set; }
}