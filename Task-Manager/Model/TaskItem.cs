using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using System.ComponentModel.DataAnnotations;
namespace Task_Manager.Model
{
    public partial class TaskItem
    {
        [PrimaryKey,AutoIncrement]
        public int id { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(3, ErrorMessage = "Title must be at least 3 characters long.")]
        [System.ComponentModel.DataAnnotations.MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string title { get; set; }

        public string description { get; set; }

        public DateTime dueDate { get; set; }
        public enum PriorityEnum
        {
            Low,
            Medium,
            High
        }
        public PriorityEnum priority { get; set; }
        public bool isCompleted { get; set; }
    }
}
