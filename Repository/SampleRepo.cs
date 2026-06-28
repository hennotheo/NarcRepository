using Microsoft.EntityFrameworkCore;
using NarcRepository.Context;
using NarcRepository.Interfaces;
using NarcRepository.Models;

namespace NarcRepository.Repository;

public class SampleRepo(DatabaseContext database) : ISampleRepository
{
    private readonly DatabaseContext _database = database;

    public async Task<SampleEntity?> GetByIdAsync(int id)
    {
        return await _database.SampleEntities.FirstOrDefaultAsync(e => e.Id == id);
    }
}