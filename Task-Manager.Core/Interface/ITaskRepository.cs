using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Common;
using Task_Manager.Core.Model;

namespace Task_Manager.Core.Interface
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAll(int userId, CancellationToken token);
        Task<Result> Add(TaskItem item,int userId);
        Task<Result> Update(TaskItem item, int userId);
        Task<Result> Delete(TaskItem? item);
        Task<TaskItem?> GetById(int id, CancellationToken token, int userId);
        Task<List<TaskItem>> Search(string searchText, int priorityInt, CancellationToken token,int userId);
    }
}
