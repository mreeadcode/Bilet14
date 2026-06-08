using System;
using System.Threading.Tasks;
using Bilet14.Areas.Admin.ViewModels.Chef;
using Bilet14.DAL;
using Bilet14.Models;
using Bilet14.Utilities.Enums;
using Bilet14.Utilities.Extentions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet14.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChefController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ChefController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Chef> chefs = await _context.Chefs.ToListAsync();
            return View(chefs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateChefVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            bool IsExist = await _context.Chefs.AnyAsync(x=> x.Fullname == vm.Fullname);

            if(IsExist)
            {
                ModelState.AddModelError("Fullname", "Fullname is exist");
                return View(vm);
            }

            if (!vm.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError("Photo", "Photo is invalid");
                return View(vm);
            }

            if (!vm.Photo.CheckFileSize(5,FileSizeType.MB))
            {
                ModelState.AddModelError("Photo", "Photo only can be less than 5mb");
                return View(vm);
            }



            Chef chef = new Chef
            {
                Fullname = vm.Fullname,
                Designation = vm.Designation,
                Description = vm.Description,
                Image = await vm.Photo.CraeteFile(_env.WebRootPath, ("assets"), ("images"))
            };

            await _context.Chefs.AddAsync(chef);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Chef chef = await _context.Chefs.FirstOrDefaultAsync(x => x.Id == id);

            if (chef is null)
            {
                return NotFound();
            }

            UpdateChefVM vm = new UpdateChefVM
            {
                Fullname = chef.Fullname,
                Designation = chef.Designation,
                Description = chef.Description,
                Image = chef.Image
            };

            return View(vm);
        }

        [HttpPost]


        public async Task<IActionResult> Update(UpdateChefVM vm, int? id)
        {
            Chef chef = await _context.Chefs.FirstOrDefaultAsync(x => x.Id == id);

            if (chef is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (vm.Photo is not null)
            {
                if (!vm.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError("Photo", "File type duzgun secilmeyib!!");
                    return View(vm);
                }

                if (!vm.Photo.CheckFileSize(5, FileSizeType.MB))
                {
                    ModelState.AddModelError("Photo", "File olcusu duzgun deyil!!");
                    return View(vm.Photo);
                }

                chef.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                chef.Image = await vm.Photo.CraeteFile(_env.WebRootPath, "assets", "images");

            }


            chef.Fullname = vm.Fullname;
            chef.Designation = vm.Designation;
            chef.Description = vm.Description;


            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));


        }



        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Chef chef = await _context.Chefs.FirstOrDefaultAsync(x => x.Id == id);

            if (chef is null)
            {
                return NotFound();
            }

            chef.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Chefs.Remove(chef);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
