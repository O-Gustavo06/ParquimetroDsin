using ParquimetroDsin.Dtos;

namespace ParquimetroDsin.Interface
{
    public interface IVagaService
    {
        VagaDTO CriarVaga(CriarVagaDTO dto);

        VagaDTO EditarVaga(int id, EditarVagaDTO dto);

        IEnumerable<VagaDTO> ListarVagas();

        void ExcluirVaga(int id);
        
    }
}
