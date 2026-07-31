using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Common;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Model;

namespace Task_Manager.Core.Interface
{
    public interface ITaskApiService
    {
        Task<List<TaskItem>> GetAll(string? search,string? priority,CancellationToken token);
        Task<Result> Add(CreateTaskDto item);
        Task<TaskItem?> GetById(int id);
        Task<Result> Update(UpdateTaskDto item);
        Task<Result> Delete(int id);
    }
}
