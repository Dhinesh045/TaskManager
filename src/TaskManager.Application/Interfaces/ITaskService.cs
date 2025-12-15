
using TaskManager.Application.DTOs;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Interfaces
{
    public interface ITaskService
    {
        Task<DataResponse<IEnumerable<TaskDto>>> GetTasksAsync(int userId);
        Task<DataResponse<TaskDto>> CreateTaskAsync(int userId, CreateTaskDto createTaskDto);
    }
}
