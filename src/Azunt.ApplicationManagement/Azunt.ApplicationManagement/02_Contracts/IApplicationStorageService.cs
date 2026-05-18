using System.IO;
using System.Threading.Tasks;

namespace Azunt.ApplicationManagement;

public interface IApplicationStorageService
{
    Task<string> SaveAsync(string fileName, Stream stream);
    Task<Stream?> ReadAsync(string fileName);
    Task<bool> DeleteAsync(string fileName);
}
