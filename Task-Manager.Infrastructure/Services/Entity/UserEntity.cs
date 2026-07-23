using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task_Manager.Infrastructure.Services.Entity
{
        public class UserEntity
        {
            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }

            public string Name { get; set; }

            [Unique]
            public string Email { get; set; }

            public string PasswordHash { get; set; }
            public int RoleId { get; set; }

            public DateTime CreatedAt { get; set; }

            public DateTime UpdatedAt { get; set; }
        }
}

