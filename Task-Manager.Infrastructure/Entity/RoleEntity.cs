using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Manager.Infrastructure.Entity
{
    public class RoleEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public ICollection<UserEntity> Users { get; set; }
        = new List<UserEntity>();

    }
}
