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
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly ICsvExportService _csvExportService;
        private readonly IXmlExportService _xmlExportService;
        private readonly IDataShaper<DepartmentDto> _dataShaper;

        public DepartmentsController(IDepartmentService departmentService, ICsvExportService csvExportService, IXmlExportService xmlExportService, IDataShaper<DepartmentDto> dataShaper)
        {
            _departmentService = departmentService;
            _csvExportService = csvExportService;
            _xmlExportService = xmlExportService;
            _dataShaper = dataShaper;
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.GetAllDepartmentsAsync(false, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOneAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.GetOneDepartmentByIdAsync(id, false, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("ByParameters")]
        public async Task<IActionResult> GetDepartmentsByParametersAsync([FromQuery] DepartmentParameters departmentParameters, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.GetDepartmentsByParametersAsync(departmentParameters, false, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(result.Value.metaData));
            return Ok(result.Value.departments);
        }

        [Authorize(Roles = "Admin,Manager")]
        [UnprocessableEntityFilter]
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] DepartmentDtoForCreate departmentDto, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.CreateDepartmentAsync(departmentDto, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return StatusCode(201, result.Value);
        }

        [Authorize(Roles = "Admin,Manager")]
        [ValidateEntityIdFilter]
        [UnprocessableEntityFilter]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute(Name = "id")] int id, [FromBody] DepartmentDtoForUpdate departmentDto, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.UpdateDepartmentAsync(departmentDto, id, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.DeleteDepartmentAsync(id, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpOptions]
        public IActionResult GetDepartmentsOptions()
        {
            Response.Headers.Add("Allow", "GET, PUT, POST, DELETE, OPTIONS, HEAD");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpHead]
        public async Task<IActionResult> GetDepartmentHeaders([FromQuery] DepartmentParameters departmentParameters)
        {
            var result = await _departmentService.GetDepartmentsByParametersAsync(departmentParameters, trackChanges: false);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(result.Value.metaData));
            return Ok();
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [Produces("text/csv")]
        [HttpGet("Export/Csv")]
        public async Task<IActionResult> ExportDepartmentsCsv([FromQuery(Name = "fields")] string? fields = null, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.GetAllDepartmentsAsync(trackChanges: false, cancellationToken);
            
            if (!result.IsSuccess) 
                return StatusCode(result.Error!.StatusCode, result.Error);

            var shapedData = _dataShaper.ShapeData(result.Value, fields!);
            var csvBytes = await _csvExportService.ExportCsvAsync(shapedData, cancellationToken);

            return File(csvBytes, "text/csv; charset=utf-8", $"departments_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [Produces("application/xml")]
        [HttpGet("Export/Xml")]
        public async Task<IActionResult> ExportAllDepartmentsXml([FromQuery(Name = "fields")] string? fields = null, CancellationToken cancellationToken = default)
        {
            var result = await _departmentService.GetAllDepartmentsAsync(trackChanges: false, cancellationToken);
            
            if (!result.IsSuccess) 
                return StatusCode(result.Error!.StatusCode, result.Error);

            var shapedData = _dataShaper.ShapeData(result.Value, fields!);
            var xmlBytes = await _xmlExportService.ExportXmlAsync(shapedData, "Departments", cancellationToken);

            return File(xmlBytes, "application/xml; charset=utf-8", $"departments_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xml");
        }
    }
}
