using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using zeTohe.Data;
using zeTohe.Models;

namespace zeTohe.Controller
{
    [Route("api/[controller]")] 
    [ApiController]


    public class CstdController : ControllerBase
    {
        private readonly PracticeContext db;
        public CstdController(PracticeContext _db)
        {
            db = _db;
        }

        [HttpGet("GetAllStdnts")]
        public List<Studentdetail> GetAllStudentdetails()
        {
            return db.Studentdetails.ToList();
        }
        [HttpGet("GetStdntByID/{id}")]
        public Studentdetail GetStdntByID(int id)
        {
            return db.Studentdetails.FirstOrDefault(x=>x.Id==id);
        }

        [HttpPost]
        public ActionResult AddStudent(Studentdetail input)
        {
            db.Add(input);
            db.SaveChanges();
            return Ok();
        }
        [HttpDelete("deleteStndById/{id}")]
        public ActionResult deleteStndById(int id)
        {
            int rows = db.Studentdetails
                         .Where(x => x.Id == id)
                         .ExecuteDelete();
            
            return Ok();
        }
        [HttpPut("updateput")]
        public ActionResult UpdateStudent(Studentdetail input)
        {
            db.Update(input);
            db.SaveChanges();
            return Ok();
        }
        
        [HttpPatch("manualput")]
        public ActionResult PatchStudent(Studentdetail input)
        {
            var existstd = db.Studentdetails.Where(x => x.Id == input.Id).FirstOrDefault();
            if (existstd==null)
            {
                return BadRequest();
            }
            existstd.Id = input.Id;
            existstd.Name = input.Name;
            existstd.Phonenumber = input.Phonenumber;
            db.SaveChanges();
            return Ok();
        }


        [HttpPatch("updatepatch/{id}")]
        public IActionResult UpdateStudent(int id, JsonPatchDocument<Studentdetail> patchDoc)
        {
            Studentdetail student = db.Find<Studentdetail>(id);

            if (student == null) return NotFound();

            patchDoc.ApplyTo(student);

            db.SaveChanges();

            return Ok(student);
        }
    }
}
