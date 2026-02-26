namespace PlanosSaude.Application.Funcionalidades.Beneficiarios;

public sealed record BeneficiarioDto(
    Guid Id,
    string Nome,
    string Cpf,
    DateTime DataNascimento,
    string Email,
    string Telefone,
    bool Ativo,
    DateTime CriadoEm
);
