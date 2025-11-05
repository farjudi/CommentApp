using CommentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommentApp.Repositories
{
    internal class InMemoryCommentRepository: ICommentRepository
    {
        /// <summary>
        /// لیست ذخیره‌سازی نظرات
        /// </summary>
        private readonly List<Comment> _comments = new List<Comment>();
        //تولید ID های یکتا 
        private int _nextId = 1;

        public Comment Add(Comment comment)
        {
            comment.Id = _nextId++;

            _comments.Add(comment);
            return comment;
        }

        public int Count()
        {
            return -_comments.Count;
        }

        public bool Exists(int id)
        {
           return _comments.Any(c => c.Id == id);
        }

        public IEnumerable<Comment> GetAll()
        {
            return _comments.ToList();
        }

        public Comment? GetById(int id)
        {
            return _comments.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Comment> GetReplies(int parentId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Comment> GetRootComments()
        {
           return _comments.
                Where(c => c.IsRoot()).ToList();
        }
    }
}
