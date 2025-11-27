using ParquimetroDsin.Dtos;

namespace ParquimetroDsin.Interface
{
    public interface IVeiculoService
    {
        VeiculoDTO CriarVeiculo(CriarVeiculoDTO dto);

        VeiculoDTO EditarVeiculo(int id, EditarVeiculoDTO dto);

        IEnumerable<VeiculoDTO> ListarVeiculos();

        void ExcluirVeiculo(int id);
    }
}
