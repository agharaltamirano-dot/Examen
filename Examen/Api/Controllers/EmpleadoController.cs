using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[EnableCors("Cors")]
public class EmpleadoController : ControllerBase
{
    private readonly IEmpleadoRepositorio _empleadoRepositorio;
    public AutoresController(IEmpleadoRepositorio empleadoRepository)
    {
        _empleadoRepositorio = empleadoRepository;
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Empleado>>> ObtenerTodos()
    {
        var autores = await _empleadoRepositorio.ObtenerTodos();
        return Ok(autores);
    }
    [HttpGet("{uid:guid}")]
    public async Task<ActionResult<Empleado>> ObtenerPorUid(Guid uid)
    {
        var autor = await _empleadoRepositorio.ObtenerPorUid(uid);
        if (autor is null)
            return NotFound();

        return Ok(autor);
    }
    [HttpPost]
    public async Task<ActionResult> Crear([FromBody] Empleado empleado)
    {
        await _empleadoRepositorio.Crear(empleado);
        return CreatedAtAction(nameof(ObtenerPorUid), new { uid = Empleado.Uid }, Empleado);
    }
    [HttpPut("{uid:guid}")]
    public async Task<ActionResult> Actualizar(Guid uid, [FromBody] Empleado Autor)
    {
        var existente = await _empleadoRepositorio.ObtenerPorUid(uid);
        if (existente is null)
            return NotFound();
        Autor.Uid = uid;
        await _autorRepository.Actualizar(Autor);
        return NoContent();

    }
}
