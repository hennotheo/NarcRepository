using NarcRepository.Models;

namespace NarcRepository.Interfaces;

public interface ISampleRepository
{
    Task<SampleEntity?> GetByIdAsync(int id);
}