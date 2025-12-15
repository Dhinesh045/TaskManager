using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskRepository : GenericRepository<TaskItem>
    {
        public TaskRepository(AppDbContext context) : base(context)
        {
        }
    }
}
