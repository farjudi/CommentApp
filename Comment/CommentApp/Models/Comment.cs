using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommentApp.Models
{
    public class Comment
    {
        public int Id { get ; set; }    
        public string Text { get ; set; }=string.Empty;
        /// <summary>
        /// نام کاربری نویسنده
        /// </summary>
        public string Username { get ; set; }=string.Empty;


        // Self-Referencing Properties - ارتباط درختی

        public int? ParentId { get ; set; }

        public DateTime CreatedAt { get; set; }
        public List<Comment> Replies { get; set; } = new();

        /// <summary>
        /// بررسی اینکه آیا این نظر یک Root است (بدون والد)
        /// </summary>
        public bool IsRoot() => ParentId == null;

        /// <summary>
        /// بررسی اینکه آیا این نظر Leaf است (بدون فرزند)
        /// </summary>

        public bool IsLeaf() => Replies == null || Replies.Count == 0;

        /// <summary>
        /// نمایش متنی نظر
        /// </summary>
        public override string ToString()
        {
            return $"[{Id}] {Username}: {Text}";
        }
    }
}
