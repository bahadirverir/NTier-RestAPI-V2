using Entities.DataTransferObjects;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Abstract;
using Services.ExportService;
using System.Text.Json;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly ICsvExportService _csvExportService;
        private readonly IXmlExportService _xmlExportService;
        private readonly IDataShaper<JobDto> _dataShaper;

        public JobsController(IJobService jobService, ICsvExportService csvExportService, IXmlExportService xmlExportService, IDataShaper<JobDto> dataShaper)
        {
            _jobService = jobService;
            _csvExportService = csvExportService;
            _xmlExportService = xmlExportService;
            _dataShaper = dataShaper;
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var result = await _jobService.GetAllJobsAsync(false, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);
                
            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOneAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.GetOneJobByIdAsync(id, false, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);
            
            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("ByParameters")]
        public async Task<IActionResult> GetJobsByParametersAsync([FromQuery] JobParameters jobParameters, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.GetJobsByParametersAsync(jobParameters, false, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(result.Value.metaData));
            return Ok(result.Value.jobs);
        }

        [Authorize(Roles = "Admin,Manager")]
        [UnprocessableEntityFilter]
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] JobDtoForCreate jobDto, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.CreateJobAsync(jobDto, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return StatusCode(201, result.Value);
        }

        [Authorize(Roles = "Admin,Manager")]
        [ValidateEntityIdFilter]
        [UnprocessableEntityFilter]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute(Name = "id")] int id, [FromBody] JobDtoForUpdate jobDto, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.UpdateJobAsync(jobDto, id, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);
            
            return Ok(result.Value);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.DeleteJobAsync(id, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);
            
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpOptions]
        public IActionResult GetJobsOptions()
        {
            Response.Headers.Add("Allow", "GET, PUT, POST, DELETE, OPTIONS, HEAD");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpHead]
        public async Task<IActionResult> GetJobHeaders([FromQuery] JobParameters jobParameters)
        {
            var result = await _jobService.GetJobsByParametersAsync(jobParameters, trackChanges: false);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(result.Value.metaData));
            return Ok();
        }
        
        [Authorize(Roles = "User,Admin,Manager")]
        [Produces("text/csv")]
        [HttpGet("Export/Csv")]
        public async Task<IActionResult> ExportJobsCsv([FromQuery(Name = "fields")] string? fields = null, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.GetAllJobsAsync(trackChanges: false, cancellationToken);
            
            if (!result.IsSuccess) 
                return StatusCode(result.Error!.StatusCode, result.Error);

            var shapedData = _dataShaper.ShapeData(result.Value, fields!);
            var csvBytes = await _csvExportService.ExportCsvAsync(shapedData, cancellationToken);

            return File(csvBytes, "text/csv; charset=utf-8", $"jobs_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [Produces("application/xml")]
        [HttpGet("Export/Xml")]
        public async Task<IActionResult> ExportJobsXml([FromQuery(Name = "fields")] string? fields = null, CancellationToken cancellationToken = default)
        {
            var result = await _jobService.GetAllJobsAsync(trackChanges: false, cancellationToken);
            
            if (!result.IsSuccess) 
                return StatusCode(result.Error!.StatusCode, result.Error);

            var shapedData = _dataShaper.ShapeData(result.Value, fields!);
            var xmlBytes = await _xmlExportService.ExportXmlAsync(shapedData, "Jobs", cancellationToken);

            return File(xmlBytes, "application/xml; charset=utf-8", $"jobs_{DateTime.Now:yyyyMMdd_HHmmss}.xml");
        }
    }
}