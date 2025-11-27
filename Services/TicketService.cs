// TicketService.cs (substituir o arquivo atual)
using System;
using System.Collections.Generic;
using System.Linq;
using ParquimetroDsin.Dtos;
using ParquimetroDsin.Entities;
using ParquimetroDsin.Interface;
using ParquimetroDsin.Repository;

namespace ParquimetroDsin.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly IVagaRepository _vagaRepo;
        private readonly IVeiculoRepository _veiculoRepo;
        private const decimal PRECO_POR_MINUTO = 0.10m;

        public TicketService(
            ITicketRepository ticketRepo,
            IVagaRepository vagaRepo,
            IVeiculoRepository veiculoRepo)
        {
            _ticketRepo = ticketRepo;
            _vagaRepo = vagaRepo;
            _veiculoRepo = veiculoRepo;
        }

        public TicketDTO ComprarTicket(ComprarTicketDTO dto)
        {
            var vaga = _vagaRepo.GetById(dto.VagaId)
                ?? throw new KeyNotFoundException("Vaga não encontrada");

            if (vaga.Ocupada)
                throw new InvalidOperationException("Esta vaga já está ocupada!");

            var placaNormalizada = dto.Placa.Trim().ToUpper();
            var veiculo = _veiculoRepo.GetAll()
                .FirstOrDefault(v => v.Placa == placaNormalizada && v.UsuarioId == dto.UsuarioId);

            if (veiculo == null)
            {
                veiculo = new Veiculo
                {
                    Placa = placaNormalizada,
                    Modelo = "Não informado",
                    Cor = "Não informado",
                    UsuarioId = dto.UsuarioId
                };
                _veiculoRepo.Add(veiculo);
                _veiculoRepo.SaveChanges();
            }

            var valorTotal = dto.MinutosDesejados * PRECO_POR_MINUTO;
            var validade = DateTime.Now.AddMinutes(dto.MinutosDesejados);

            vaga.Ocupada = true;
            _vagaRepo.Update(vaga);

            var ticket = new Ticket
            {
                UsuarioId = dto.UsuarioId,
                VagaId = dto.VagaId,
                HoraEntrada = DateTime.Now,
                HoraSaida = validade,
                ValorPago = valorTotal
            };

            _ticketRepo.Add(ticket);
            _ticketRepo.SaveChanges();
            _vagaRepo.SaveChanges();

            return new TicketDTO(ticket, veiculo.Placa);
        }

        public TicketDTO? ConsultarTicket(ConsultarTicketDTO dto)
        {
            var placa = dto.Placa.Trim().ToUpper();
            var veiculo = _veiculoRepo.GetAll().FirstOrDefault(v => v.Placa == placa);
            if (veiculo == null) return null;

            var ticketAtivo = _ticketRepo.GetAll()
                .OrderByDescending(t => t.HoraEntrada)
                .FirstOrDefault(t => t.UsuarioId == veiculo.UsuarioId && (t.HoraSaida == null || t.HoraSaida > DateTime.Now));

            return ticketAtivo != null ? new TicketDTO(ticketAtivo, placa) : null;
        }

        public IEnumerable<TicketDTO> ListaTickets()
            => _ticketRepo.GetAll().Select(t => new TicketDTO(t, "N/A"));

        public void ExcluirTicket(int id) => _ticketRepo.Delete(id);

        // Implementação que corresponde à assinatura da interface ITicketService
        public TicketDTO CriarTicket(CriarTicketDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var vaga = _vagaRepo.GetById(dto.VagaId)
                ?? throw new KeyNotFoundException("Vaga não encontrada");

            if (vaga.Ocupada)
                throw new InvalidOperationException("Esta vaga já está ocupada!");

            var ticket = new Ticket
            {
                UsuarioId = dto.UsuarioId,
                VagaId = dto.VagaId,
                HoraEntrada = dto.DataEntrada,
                HoraSaida = null,
                ValorPago = 0m
            };

            vaga.Ocupada = true;
            _vagaRepo.Update(vaga);

            _ticketRepo.Add(ticket);
            _ticketRepo.SaveChanges();
            _vagaRepo.SaveChanges();

            var veiculo = _veiculoRepo.GetAll().FirstOrDefault(v => v.UsuarioId == dto.UsuarioId);
            var placa = veiculo != null ? veiculo.Placa : "N/A";

            return new TicketDTO(ticket, placa);
        }

        // Implementação que corresponde à assinatura da interface ITicketService
        // Fecha/edita o ticket; se DataSaida for anterior à HoraEntrada, lança erro.
        public TicketDTO EditarTicket(int id, EditarTicketDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var ticket = _ticketRepo.GetById(id) ?? throw new KeyNotFoundException("Ticket não encontrado");

            // valida horário
            if (dto.DataSaida < ticket.HoraEntrada)
                throw new ArgumentException("Hora de saída não pode ser anterior à entrada.");

            // calcular valor automaticamente se ValorPago <= 0 no DTO
            if (dto.ValorPago <= 0)
            {
                var diff = dto.DataSaida - ticket.HoraEntrada;
                var minutos = (decimal)Math.Ceiling(diff.TotalMinutes);
                dto.ValorPago = minutos * PRECO_POR_MINUTO;
            }

            ticket.HoraSaida = dto.DataSaida;
            ticket.ValorPago = dto.ValorPago;

            _ticketRepo.Update(ticket);

            var vaga = _vagaRepo.GetById(ticket.VagaId);
            if (vaga != null)
            {
                vaga.Ocupada = false;
                _vagaRepo.Update(vaga);
            }

            _ticketRepo.SaveChanges();
            _vagaRepo.SaveChanges();

            var veiculo = _veiculoRepo.GetAll().FirstOrDefault(v => v.UsuarioId == ticket.UsuarioId);
            var placa = veiculo != null ? veiculo.Placa : "N/A";

            return new TicketDTO(ticket, placa);
        }
    }
}
