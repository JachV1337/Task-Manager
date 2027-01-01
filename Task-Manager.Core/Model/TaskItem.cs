using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace Task_Manager.Core.Model
{
    public partial class TaskItem
    {
        public int id { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(3, ErrorMessage = "Title must be at least 3 characters long.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string title { get; set; } = "";

        public string description { get; set; } = "";

        public DateTime dueDate { get; set; }
        public enum PriorityEnum
        {
            Low,
            Medium,
            High
        }
        public PriorityEnum priority { get; set; }
        public bool isCompleted { get; set; }
        public int UserId { get; set; }

        public User User { get; set; }
    }
}
