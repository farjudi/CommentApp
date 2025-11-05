using CommentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommentApp.Utilities
{
    public class TreeHelper
    {

        public static List<Comment> BuildTree(IEnumerable<Comment> comments)
        {
            var commentList= comments.ToList();
            var commentDict = commentList.ToDictionary(c => c.Id);
            foreach(var comment in commentList)
            {
              comment.Replies.Clear();

            }
            var roots = new List<Comment>();

            foreach(var comment in commentList)
            {
                if (comment.IsRoot())
                {
                    roots.Add(comment);
                }
                else
                {
                    if (commentDict.TryGetValue(comment.ParentId!.Value, out var parent))
                    {
                        parent.Replies.Add(comment);
                    }
                }
            }
            return roots.OrderByDescending(r => r.CreatedAt).ToList();

        }

        /// <summary>
        /// محاسبه عمق یک نظر در درخت
        /// </summary>
        /// <param name="comment">نظر مورد نظر</param>
        /// <param name="allComments">تمام نظرات</param>
        /// <returns>عمق (Root = 0)</returns>
        public static int CalculateDepth(Comment comment, IEnumerable<Comment> allComments)
        {
            int depth = 0;
            var currentId = comment.ParentId;
            var commentDict = allComments.ToDictionary(c => c.Id);

            while (currentId.HasValue && commentDict.TryGetValue(currentId.Value, out var parent))
            {
                depth++;
                currentId = parent.ParentId;
            }

            return depth;
        }
    }
}
