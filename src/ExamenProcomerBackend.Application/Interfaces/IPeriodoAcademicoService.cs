using System.Threading.Tasks;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface IPeriodoAcademicoService
{
    Task<int?> ObtenerMaximoCreditosPeriodoAsync(int periodoId);
}
