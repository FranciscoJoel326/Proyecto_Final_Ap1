using System.Linq.Expressions;

namespace MiEstanteRD.Services;

/// <summary>Contrato base: todos los servicios del proyecto heredan de aquí.</summary>
public interface IServicesResource
{
}

/// <summary>
/// Contrato CRUD de los servicios que trabajan con una entidad.
/// TGuardar es lo que devuelve Guardar (bool en casi todos; una tupla en PedidosService).
/// </summary>
public interface IServicesResource<TEntity, TGuardar> : IServicesResource where TEntity : class
{
    Task<TGuardar> Guardar(TEntity entidad);
    Task<TEntity?> Buscar(int id);
    Task<bool> Eliminar(int id);
    Task<List<TEntity>> Listar(Expression<Func<TEntity, bool>> criterio);
}

public interface IServicesResource<TEntity> : IServicesResource<TEntity, bool> where TEntity : class
{
}
