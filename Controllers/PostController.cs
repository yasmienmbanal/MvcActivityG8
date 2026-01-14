using Microsoft.AspNetCore.Mvc;
using MvcMovie.Models;

namespace MvcMovie.Controllers
{
    public class PostController : Controller
    {
        private static List<Post> Posts = new List<Post>()
        {
            new Post { Id = 1, UserId = 101, ImagePath = "img/1.webp", Caption = "Cutiness never fails the heart of the people #love #cats", CreatedAt = DateTime.Now.AddDays(-1) },
            new Post { Id = 2, UserId = 102, ImagePath = "img/2.webp", Caption = "Friends are still forever in our side!", CreatedAt = DateTime.Now.AddDays(-2) }
        };

        public IActionResult Index()
        {
            return View(Posts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Post post)
        {
            post.Id = Posts.Count > 0 ? Posts.Max(p => p.Id) + 1 : 1;
            Posts.Add(post);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var post = Posts.FirstOrDefault(p => p.Id == id);
            return View(post);
        }

        [HttpPost]
        public IActionResult Edit(Post updatedPost)
        {
            var existingPost = Posts.FirstOrDefault(p => p.Id == updatedPost.Id);
            if (existingPost != null)
            {
                existingPost.ImagePath = updatedPost.ImagePath;
                existingPost.Caption = updatedPost.Caption;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var post = Posts.FirstOrDefault(p => p.Id == id);
            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var post = Posts.FirstOrDefault(p => p.Id == id); 
            if (post != null)
            {
                Posts.Remove(post); 
            }
            return RedirectToAction("Index");
        }
    }
}