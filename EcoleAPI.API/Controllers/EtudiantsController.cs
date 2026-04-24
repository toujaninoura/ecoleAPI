using AutoMapper;
using EcoleAPI.Application.Common;
using EcoleAPI.Application.DTOs;
using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoleAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EtudiantsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<EtudiantsController> _logger;

    public EtudiantsController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<EtudiantsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<EtudiantDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (items, totalCount) = await _unitOfWork.Etudiants.GetPagedAsync(page, pageSize);
        var dtos = _mapper.Map<IEnumerable<EtudiantDto>>(items);
        var result = new PagedResult<EtudiantDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
        return Ok(ApiResponse<PagedResult<EtudiantDto>>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<EtudiantDto>>> GetById(int id)
    {
        var etudiant = await _unitOfWork.Etudiants.GetByIdAsync(id);
        if (etudiant is null)
            throw new NotFoundException(nameof(Etudiant), id);

        var dto = _mapper.Map<EtudiantDto>(etudiant);
        return Ok(ApiResponse<EtudiantDto>.SuccessResult(dto));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<EtudiantDto>>> Create([FromBody] CreateEtudiantRequest request)
    {
        var existing = await _unitOfWork.Etudiants.GetByEmailAsync(request.Email);
        if (existing is not null)
            return Conflict(ApiResponse<EtudiantDto>.ErrorResult($"Un etudiant avec l'email '{request.Email}' existe deja."));

        var etudiant = _mapper.Map<Etudiant>(request);
        await _unitOfWork.Etudiants.AddAsync(etudiant);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Etudiant cree avec Id={EtudiantId}", etudiant.Id);

        var dto = _mapper.Map<EtudiantDto>(etudiant);
        return CreatedAtAction(nameof(GetById), new { id = etudiant.Id },
            ApiResponse<EtudiantDto>.SuccessResult(dto, "Etudiant cree avec succes."));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<EtudiantDto>>> Update(int id, [FromBody] UpdateEtudiantRequest request)
    {
        var etudiant = await _unitOfWork.Etudiants.GetByIdAsync(id);
        if (etudiant is null)
            throw new NotFoundException(nameof(Etudiant), id);

        _mapper.Map(request, etudiant);
        _unitOfWork.Etudiants.Update(etudiant);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Etudiant mis a jour avec Id={EtudiantId}", id);

        var dto = _mapper.Map<EtudiantDto>(etudiant);
        return Ok(ApiResponse<EtudiantDto>.SuccessResult(dto, "Etudiant mis a jour avec succes."));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var etudiant = await _unitOfWork.Etudiants.GetByIdAsync(id);
        if (etudiant is null)
            throw new NotFoundException(nameof(Etudiant), id);

        _unitOfWork.Etudiants.Remove(etudiant);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Etudiant supprime avec Id={EtudiantId}", id);

        return Ok(ApiResponse<bool>.SuccessResult(true, "Etudiant supprime avec succes."));
    }
}
