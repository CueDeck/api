//using Asp.Versioning;
//using Dto;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using Shared;
//using StubbedDtoLib;
//using System.Net;
//using System.Threading.Tasks;

//namespace LolChampionsApi.Controllers
//{
//    [ApiController]
//    [ApiVersion("1.0")]
//    [ApiVersion("2.0")]
//    [Route("api/v{version:apiVersion}/champions")]
//    public class ChampionController : ControllerBase
//    {
//        private readonly IChampionService champions = new StubbedChampionDto();
//        private readonly ILogger<ChampionController> logger;

//        public ChampionController(ILogger<ChampionController> logger)
//        {
//            this.logger = logger;
//        }

//        [HttpGet("all")]
//        [MapToApiVersion("2.0")]
//        //[ProducesResponseType(StatusCode.Status200Ok)]
//        public async Task<IActionResult> GetAll(int index, int count, int criterium)
//        {
//            this.logger.LogInformation($"entered GetAll");
//            try
//            {
//                var result = champions.GetAll(index, count, criterium);
//                if (result == null)
//                {
//                    return NotFound();
//                }
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//            //return await GetAll(async () => await champions.GetAll(index, count, criterium));
//        }





//        [HttpGet("")]
//        public IActionResult GetSome([FromQuery] int index, [FromQuery] int count)
//        {
//            try
//            {
//                var result = champions.GetSome(index, count);
//                if (result == null)
//                {
//                    return NotFound();
//                }
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }

//        [HttpGet("Id")]
//        public IActionResult GetChampionById([FromQuery] int id)
//        {
//            try
//            {
//                var result = champions.GetChampionById(id);
//                if (result == null)
//                {
//                    return NotFound();
//                }
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }

//        [HttpGet("byname")]
//        public IActionResult GetChampionByName([FromQuery] string name, [FromQuery] int index, [FromQuery] int count, [FromQuery] int Criterium)
//        {
//            try
//            {
//                var result = champions.GetChampionByName(name, index, count, Criterium);
//                if (result == null)
//                {
//                    return NotFound();
//                }
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }

//        [HttpGet("byclass")]
//        public IActionResult GetChampionsByClass([FromQuery] ChampionClass championClass, [FromQuery] int index, [FromQuery] int count, [FromQuery] int Criterium)
//        {
//            try
//            {
//                var result = champions.GetChampionByClass(championClass, index, count, Criterium);
//                if (result == null)
//                {
//                    return NotFound();
//                }
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }

//        [HttpPost]
//        public IActionResult PostChampion([FromBody] ChampionDto champion)
//        {
//            try
//            {
//                var result = champions.PostChampion(champion);
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);

//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }

//        [HttpPut]
//        public IActionResult PutChampion([FromQuery] int id, [FromBody] ChampionDto champion)
//        {
//            try
//            {
//                var result = champions.PutChampion(id, champion);
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);

//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }

//        [HttpDelete]
//        public IActionResult DeleteChampion([FromQuery] int id)
//        {
//            try
//            {
//                var result = champions.DeleteChampion(id);
//                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
//                return Ok(jsonResult);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode((int)HttpStatusCode.InternalServerError, "InternalServerError");
//            }
//        }
//    }
//}

