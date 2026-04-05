using CoursesApplication.Web.Mapper;
using CoursesApplication.Web.Extensions;
using CoursesApplication.Web.Request;
using CoursesApplication.Web.Response;
using Microsoft.AspNetCore.Mvc;

namespace CoursesApplication.Web.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController : ControllerBase
{
    private readonly CourseMapper _courseMapper;

    public CourseController(CourseMapper courseMapper)
    {
        _courseMapper = courseMapper;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CourseResponse>> GetById(Guid id)
    {
        var result = await _courseMapper.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? category,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize)
    {
        if (pageNumber.HasValue && pageSize.HasValue)
        {
            var pagedResult = await _courseMapper.GetPagedAsync(pageNumber.Value, pageSize.Value);
            return Ok(pagedResult);
        }

        var result = await _courseMapper.GetAllAsync(category);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CourseResponse>> Create([FromBody] CreateOrUpdateCourseRequest request)
    {
        var result = await _courseMapper.CreateAsync(request);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CourseResponse>> Update(Guid id, [FromBody] CreateOrUpdateCourseRequest request)
    {
        var result = await _courseMapper.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<CourseResponse>> Delete(Guid id)
    {
        var result = await _courseMapper.DeleteAsync(id);
        return Ok(result);
    }
}