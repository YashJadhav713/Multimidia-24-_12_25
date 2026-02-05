using Microsoft.AspNetCore.Mvc;
using Multimidia_24__12_25.Models;
using System.IO;

namespace Multimidia_24__12_25.Controllers
{
    public class UserController : Controller
    {
        IWebHostEnvironment env;
        MultimidiaContext db;

        public UserController(IWebHostEnvironment env)
        {
            this.env = env;// this means current class members
            db = new MultimidiaContext();

        }

        public IActionResult Index()
        {
            ViewData["users"] = db.Users.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Index(User u, IFormFile Photo,IFormFile resume)
        {
            // step 1 = create name of photo
            string imgname = u.UserName + Path.GetExtension(Photo.FileName);
            //----------------------------------------------------------------------
            // step 2 = create path fr store the photo
            string imgpath = env.WebRootPath + "/Photos/" + imgname;
            //-------------------------  or  ----------------------------//
            // string imgpath = Path.Combine(env.WebRootPath + "Photos", imgname);
            // step 3 
            FileStream fs = new FileStream(imgpath, FileMode.Create);
            Photo.CopyTo(fs);
            // optional
            fs.Close();
            //-------------- For save the data in database -----------------//
            u.ProfilePhoto = imgname;

            string filename = u.UserName + "_resume" + Path.GetExtension(resume.FileName);
            string filepath = env.WebRootPath + "/Resume/" + filename;
            FileStream fs1 = new FileStream(filepath, FileMode.Create);
            resume.CopyTo(fs1);
            fs1.Close();
            u.ProfilePortfolio = filename;

            db.Users.Add(u);
            db.SaveChanges();
            ModelState.Clear();
            ViewBag.msg
                = "User Profile added successfuly...";

            ViewData["users"] = db.Users.ToList();

            return View();
        }
    }
}
