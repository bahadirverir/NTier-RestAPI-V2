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
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ICsvExportService _csvExportService;
        private readonly IXmlExportService _xmlExportService;
        private readonly IDataShaper<EmployeeDto> _dataShaper;

        public EmployeesController(IEmployeeService employeeService, ICsvExportService csvExportService, IXmlExportService xmlExportService, IDataShaper<EmployeeDto> dataShaper)
        {
            _employeeService = employeeService;
            _csvExportService = csvExportService;
            _xmlExportService = xmlExportService;
            _dataShaper = dataShaper;
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetAllEmployeesAsync(false, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOneAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetOneEmployeeByIdAsync(id, false, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("ByParameters")]
        public async Task<IActionResult> GetEmployeesByParametersAsync([FromQuery] EmployeeParameters employeeParameters, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetEmployeesByParametersAsync(employeeParameters, false, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(result.Value.metaData));
            return Ok(result.Value.employees);
        }

        [Authorize(Roles = "Admin,Manager")]
        [UnprocessableEntityFilter]
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] EmployeeDtoForCreate employeeDto, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.CreateEmployeeAsync(employeeDto, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return StatusCode(201, result.Value);
        }

        [Authorize(Roles = "Admin,Manager")]
        [ValidateEntityIdFilter]
        [UnprocessableEntityFilter]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute(Name = "id")] int id, [FromBody] EmployeeDtoForUpdate employeeDto, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.UpdateEmployeeAsync(employeeDto, id, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id, cancellationToken);
            
            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpOptions]
        public IActionResult GetEmployeesOptions()
        {
            Response.Headers.Add("Allow", "GET, PUT, POST, DELETE, OPTIONS, HEAD");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpHead]
        public async Task<IActionResult> GetEmployeeHeaders([FromQuery] EmployeeParameters employeeParameters)
        {
            var result = await _employeeService.GetEmployeesByParametersAsync(employeeParameters, trackChanges: false);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(result.Value.metaData));
            return Ok();
        }
        
        [Authorize(Roles = "User,Admin,Manager")]
        [Produces("text/csv")]
        [HttpGet("Export/Csv")]
        public async Task<IActionResult> ExportEmployeesCsv([FromQuery(Name = "fields")] string? fields = null, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetAllEmployeesAsync(trackChanges: false, cancellationToken);
            
            if (!result.IsSuccess) 
                return StatusCode(result.Error!.StatusCode, result.Error);

            var shapedData = _dataShaper.ShapeData(result.Value, fields!);
            var csvBytes = await _csvExportService.ExportCsvAsync(shapedData, cancellationToken);

            return File(csvBytes, "text/csv; charset=utf-8", $"employees_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [Produces("application/xml")]
        [HttpGet("Export/Xml")]
        public async Task<IActionResult> ExportEmployeesXml([FromQuery(Name = "fields")] string? fields = null, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetAllEmployeesAsync(trackChanges: false, cancellationToken);
            
            if (!result.IsSuccess) 
                return StatusCode(result.Error!.StatusCode, result.Error);

            var shapedData = _dataShaper.ShapeData(result.Value, fields!);
            var xmlBytes = await _xmlExportService.ExportXmlAsync(shapedData, "Employees", cancellationToken);

            return File(xmlBytes, "application/xml; charset=utf-8", $"employees_{DateTime.Now:yyyyMMdd_HHmmss}.xml");
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("GetAllEmployeesWithRelations")]
        public async Task<IActionResult> GetAllEmployeesWithRelationsAsync(CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetAllEmployeesWithRelationsAsync(false, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }

        [Authorize(Roles = "User,Admin,Manager")]
        [HttpGet("GetOneEmployeeWithRelations/{id:int}")]
        public async Task<IActionResult> GetOneEmployeeWithRelationsByIdAsync([FromRoute(Name = "id")] int id, CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetOneEmployeeWithRelationsByIdAsync(id, false, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Error!.StatusCode, result.Error);

            return Ok(result.Value);
        }
    }
}
