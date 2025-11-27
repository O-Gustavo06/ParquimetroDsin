using ParquimetroDsin.Dtos;
using ParquimetroDsin.Entities;
using ParquimetroDsin.Interface;
using ParquimetroDsin.Repository;

namespace ParquimetroDsin.Services
{
    public class VagaService : IVagaService
    {
        private readonly IVagaRepository _repository;
        public VagaService(IVagaRepository repository)
        {
            _repository = repository;
        }


        public VagaDTO CriarVaga(CriarVagaDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Descricao)) throw new Exception("Deu ruim, anda a descricao ai meu filho");

            var vaga = new Vaga
            {
                Numero = dto.Numero,
                Ocupada = false,
                Descricao = dto.Descricao
            };

            _repository.Add(vaga);
            _repository.SaveChanges();
            return new VagaDTO { Id = vaga.Id, Numero = vaga.Numero, Ocupada = vaga.Ocupada };
        }

        public VagaDTO EditarVaga(int id, EditarVagaDTO dto)
        {
            var vaga = _repository.GetById(id) ?? throw new KeyNotFoundException("Vaga não encontrada");
            vaga.Ocupada = dto.Ocupada;
            _repository.Update(vaga);
            _repository.SaveChanges();
            return new VagaDTO { Id = vaga.Id, Numero = vaga.Numero, Ocupada = vaga.Ocupada };
        }

        public IEnumerable<VagaDTO> ListarVagas() =>
            _repository.GetAll().Select(v => new VagaDTO { Id = v.Id, Numero = v.Numero, Ocupada = v.Ocupada });

        public void ExcluirVaga(int id)
        {
            var vaga = _repository.GetById(id) ?? throw new KeyNotFoundException("Vaga não encontrada");
            _repository.Delete(id);
            _repository.SaveChanges();
        }
    }
}