using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTask_API.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        
        [Required]
        public string? Title { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        public int AssigneeId { get; set; }
        
        [ForeignKey("AssigneeId")]
        public virtual User? Assignee { get; set; }
        
        [Required]
        public DateTime DueDate { get; set; }
    }
}