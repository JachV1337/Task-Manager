using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Manager.Infrastructure.Services.Entity
{
    public class RoleEntity
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
