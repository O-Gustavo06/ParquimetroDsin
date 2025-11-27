using ParquimetroDsin.Dtos;
using ParquimetroDsin.Entities;
using ParquimetroDsin.Interface;
using ParquimetroDsin.Repository;

namespace ParquimetroDsin.Services
{
    public class VeiculoService : IVeiculoService
    {
        private readonly IVeiculoRepository _repository;

        public VeiculoService(IVeiculoRepository repository)
        {
            _repository = repository;
        }

        public VeiculoDTO CriarVeiculo(CriarVeiculoDTO dto)
        {
            var veiculo = new Veiculo
            {
                Placa = dto.Placa.ToUpper(),
                Modelo = dto.Modelo ?? "Não informado",
                Cor = dto.Cor ?? "Não informado",
                UsuarioId = dto.UsuarioId
            };

            _repository.Add(veiculo);
            _repository.SaveChanges();

            return new VeiculoDTO
            {
                Id = veiculo.Id,
                Placa = veiculo.Placa,
                UsuarioId = veiculo.UsuarioId
            };
        }

        public VeiculoDTO EditarVeiculo(int id, EditarVeiculoDTO dto)
        {
            var veiculo = _repository.GetById(id)
                ?? throw new KeyNotFoundException("Veículo não encontrado");

            veiculo.Placa = dto.Placa.ToUpper();
            veiculo.Modelo = dto.Modelo ?? veiculo.Modelo;
            veiculo.Cor = dto.Cor ?? veiculo.Cor;

            _repository.Update(veiculo);
            _repository.SaveChanges();

            return new VeiculoDTO
            {
                Id = veiculo.Id,
                Placa = veiculo.Placa,
                UsuarioId = veiculo.UsuarioId
            };
        }

        public IEnumerable<VeiculoDTO> ListarVeiculos()
            => _repository.GetAll().Select(v => new VeiculoDTO
            {
                Id = v.Id,
                Placa = v.Placa,
                UsuarioId = v.UsuarioId
            });

        public void ExcluirVeiculo(int id)
        {
            var veiculo = _repository.GetById(id)
                ?? throw new KeyNotFoundException("Veículo não encontrado");

            _repository.Delete(id);
            _repository.SaveChanges();
        }
    }
}