using APBD_C5.DTOs;

namespace APBD_C5.Service;

using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPCService
{
    Task<IEnumerable<PCDto>> GetAllPCs();
    
    Task<IEnumerable<PCComponentResponseDto>> GetPCComponents(int id);
    
    Task<PCDto> CreatePC(PCRequestDto request);
    
    Task<bool> UpdatePC(int id, PCRequestDto request);
    Task<bool> DeletePC(int id);
}