using System.Collections.Concurrent;

namespace TaskManagementApi.Services
{
    public class TaskService
    {
        private readonly ConcurrentDictionary<Guid, Models.Task> _tasks = new();

        public List<Models.Task> GetAllTasks(string? keyword, Models.TaskStatus? status)
        {
            var tasks = _tasks.Values.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                tasks = tasks.Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                        t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            if (status.HasValue)
            {
                tasks = tasks.Where(t => t.Status == status.Value);
            }

            return tasks.ToList();
        }

        public Models.Task? GetTaskById(Guid id)
        {
            _tasks.TryGetValue(id, out var task);
            return task;
        }

        public Models.Task CreateTask(Models.Task task)
        {
            task.Id = Guid.NewGuid();
            _tasks[task.Id] = task;
            return task;
        }

        public bool UpdateTask(Guid id, Models.Task updatedTask)
        {
            var task = _tasks.FirstOrDefault(t => t.Key == id);
            if (task.Value==null)
                return false;

            updatedTask.Id = id;
            _tasks[id] = updatedTask;
            return true;
        }

        public bool DeleteTask(Guid id)
        {
            return _tasks.TryRemove(id, out _);
        }
    }
}
