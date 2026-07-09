using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Model;

namespace Task_Manager.Core.Interface
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAll(CancellationToken token);
        Task Add(TaskItem item);
        Task Update(TaskItem item);
        Task Delete(TaskItem item);
        Task<List<TaskItem>> Search(string searchText, int priorityInt, CancellationToken token);
    }
}
