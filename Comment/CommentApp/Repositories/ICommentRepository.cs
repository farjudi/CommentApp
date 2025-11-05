using CommentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommentApp.Repositories
{
    public interface ICommentRepository
    {
        Comment Add(Comment comment);
        IEnumerable<Comment> GetAll();
        Comment? GetById(int id);

        IEnumerable<Comment> GetRootComments();

        IEnumerable<Comment> GetReplies(int parentId);
        /// <summary>
        /// بررسی وجود نظر
        /// </summary>
        bool Exists(int id);

        /// <summary>
        /// تعداد کل نظرات
        /// </summary>
        int Count();

    }
}
