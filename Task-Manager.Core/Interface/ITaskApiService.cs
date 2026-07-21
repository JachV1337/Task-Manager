using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Common;
using Task_Manager.Core.Model;

namespace Task_Manager.Core.Interface
{
    public interface ITaskApiService
    {
        Task<List<TaskItem>> GetAll();
        Task<Result> Add(TaskItem item);
        Task<TaskItem?> GetById(int id);
        Task<Result> Update(TaskItem item);
        Task<Result> Delete(int id);
    }
}
