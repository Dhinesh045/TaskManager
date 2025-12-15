using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        public Task<DataResponse<TaskDto>> CreateTaskAsync(int userId, CreateTaskDto createTaskDto)
        {
            return Task.FromResult(new DataResponse<TaskDto>());
        }

        public Task<DataResponse<IEnumerable<TaskDto>>> GetTasksAsync(int userId)
        {
             return Task.FromResult(new DataResponse<IEnumerable<TaskDto>>());
        }
    }
}
