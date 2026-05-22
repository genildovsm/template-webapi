using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Mappings
{
    public class ProdutoMapping : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> e)
        {
            e.ToTable("Produtos");

            e.HasKey("Id")
                .IsClustered();

            e.Property(x => x.Nome)
                .HasColumnType("varchar(255)")
                .IsRequired();

            e.Property(x => x.Preco)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            e.Property(x => x.Created_at)
                .HasColumnType("datetime")
                .HasDefaultValue(new DateTime());

            e.Property(x => x.Modified_at)
                .HasColumnType("datetime");

            e.Property(x => x.Deleted_at)
                .HasColumnType("datetime");

            e.HasData(
                new { Id = 1L, Nome = "Sabonete em Barra Lavanda", Preco = 3.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 2L, Nome = "Shampoo Anticaspa 400ml", Preco = 18.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 3L, Nome = "Condicionador Hidratação 400ml", Preco = 21.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 4L, Nome = "Creme Dental Flúor 90g", Preco = 5.25m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 5L, Nome = "Enxaguante Bucal 500ml", Preco = 15.99m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 6L, Nome = "Desodorante Aerosol 150ml", Preco = 12.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 7L, Nome = "Fio Dental 50m", Preco = 8.70m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 8L, Nome = "Sabonete Líquido Neutro 250ml", Preco = 11.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 9L, Nome = "Escova de Dentes Macia", Preco = 9.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 10L, Nome = "Papel Higiênico Folha Dupla 12un", Preco = 16.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 11L, Nome = "Detergente Líquido 500ml", Preco = 2.45m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 12L, Nome = "Desinfetante Eucalipto 1L", Preco = 7.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 13L, Nome = "Sabão em Pó 1kg", Preco = 14.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 14L, Nome = "Amaciante Concentrado 1L", Preco = 19.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 15L, Nome = "Água Sanitária 2L", Preco = 6.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 16L, Nome = "Limpador Multiuso 500ml", Preco = 4.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 17L, Nome = "Esponja de Louça unitária", Preco = 1.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 18L, Nome = "Limpador de Vidros Spray", Preco = 9.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 19L, Nome = "Saco de Lixo 50L c/10", Preco = 11.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 20L, Nome = "Sabão em Barra Unitário", Preco = 2.10m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 21L, Nome = "Algodão em Disco c/50", Preco = 7.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 22L, Nome = "Hastes Flexíveis c/75", Preco = 4.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 23L, Nome = "Protetor Solar FPS 30", Preco = 45.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 24L, Nome = "Gel de Cabelo Fixador", Preco = 8.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 25L, Nome = "Hidratante Corporal 400ml", Preco = 22.10m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 26L, Nome = "Lustra Móveis 200ml", Preco = 10.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 27L, Nome = "Inseticida Aerosol 300ml", Preco = 14.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 28L, Nome = "Desengordurante Cozinha", Preco = 11.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 29L, Nome = "Álcool em Gel 70% 500ml", Preco = 9.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 30L, Nome = "Pano de Prato Algodão", Preco = 5.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 31L, Nome = "Esponja de Aço c/8", Preco = 3.15m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 32L, Nome = "Sabão Líquido Roupa 3L", Preco = 38.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 33L, Nome = "Tira Manchas Oxi 450g", Preco = 25.60m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 34L, Nome = "Limpador de Banheiro s/ Cloro", Preco = 13.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 35L, Nome = "Aromatizador de Ambiente", Preco = 16.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 36L, Nome = "Escova de Cabelo Retangular", Preco = 15.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 37L, Nome = "Barbeador Descartável c/2", Preco = 7.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 38L, Nome = "Espuma de Barbear 200ml", Preco = 18.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 39L, Nome = "Absorvente Feminino c/8", Preco = 6.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 40L, Nome = "Sabonete Íntimo 200ml", Preco = 14.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 41L, Nome = "Pedra Sanitária Refil", Preco = 2.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 42L, Nome = "Naftalina em Esferas", Preco = 3.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 43L, Nome = "Flanela de Limpeza M", Preco = 4.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 44L, Nome = "Luva de Látex Par", Preco = 6.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 45L, Nome = "Vassoura de Nylon", Preco = 12.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 46L, Nome = "Rodo de Plástico 40cm", Preco = 10.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 47L, Nome = "Balde Plástico 10L", Preco = 14.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 48L, Nome = "Pá de Lixo com Cabo", Preco = 9.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 49L, Nome = "MOP de Limpeza Completo", Preco = 89.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 50L, Nome = "Escova para Sanitário", Preco = 11.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 51L, Nome = "Limpador Perfumado Lavanda 1L", Preco = 8.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 52L, Nome = "Desengordurante Refil 500ml", Preco = 7.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 53L, Nome = "Lã de Aço Pacote c/4", Preco = 2.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 54L, Nome = "Cloro Ativo 1L", Preco = 5.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 55L, Nome = "Limpa Carpetes 500ml", Preco = 14.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 56L, Nome = "Saponáceo Cremoso 300ml", Preco = 9.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 57L, Nome = "Bloco Sanitário para Caixa", Preco = 6.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 58L, Nome = "Inseticida Elétrico Aparelho", Preco = 24.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 59L, Nome = "Refil Inseticida Líquido", Preco = 13.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 60L, Nome = "Pano Multiuso Rolo c/50", Preco = 19.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 61L, Nome = "Luva Multiuso Amarela G", Preco = 7.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 62L, Nome = "Esponja Mágica Unitária", Preco = 4.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 63L, Nome = "Limpa Telas Spray 120ml", Preco = 11.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 64L, Nome = "Tira Limo com Cloro 500ml", Preco = 12.60m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 65L, Nome = "Neutralizador de Odores Pet", Preco = 17.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 66L, Nome = "Cera Líquida Incolor 750ml", Preco = 15.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 67L, Nome = "Renovador de Couro 200g", Preco = 22.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 68L, Nome = "Desentupidor de Pia Manual", Preco = 8.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 69L, Nome = "Saco de Lixo para Pia c/30", Preco = 5.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 70L, Nome = "Limpa Inox Spray 400ml", Preco = 18.70m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 71L, Nome = "Sabonete Líquido Erva Doce 1L", Preco = 14.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 72L, Nome = "Talco Antisséptico 100g", Preco = 11.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 73L, Nome = "Gel Antisséptico Facial", Preco = 21.00m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 74L, Nome = "Loção Pós-Barba 100ml", Preco = 25.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 75L, Nome = "Creme de Pentear Kids 250ml", Preco = 13.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 76L, Nome = "Repelente de Insetos 200ml", Preco = 28.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 77L, Nome = "Curativo Transparente c/20", Preco = 6.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 78L, Nome = "Água Oxigenada 10v 100ml", Preco = 3.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 79L, Nome = "Álcool Etílico 70% 1L", Preco = 10.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 80L, Nome = "Shampoo Seco 150ml", Preco = 19.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 81L, Nome = "Mousse Modelador 200ml", Preco = 23.70m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 82L, Nome = "Esmalte Cor Clássica 8ml", Preco = 4.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 83L, Nome = "Removedor de Esmalte s/ Acetona", Preco = 7.10m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 84L, Nome = "Pinça de Sobrancelha Aço", Preco = 9.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 85L, Nome = "Cortador de Unha Grande", Preco = 12.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 86L, Nome = "Lenço Umedecido c/50", Preco = 15.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 87L, Nome = "Fralda Geriátrica G c/8", Preco = 32.40m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 88L, Nome = "Protetor Diário c/40", Preco = 11.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 89L, Nome = "Máscara de Hidratação 1kg", Preco = 27.60m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 90L, Nome = "Óleo de Amêndoas 100ml", Preco = 16.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 91L, Nome = "Limpa Vidros Gatilho 500ml", Preco = 9.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 92L, Nome = "Pastilha Adesiva Sanitária", Preco = 4.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 93L, Nome = "Tira Manchas Roupas Brancas", Preco = 24.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 94L, Nome = "Amaciante Tradicional 2L", Preco = 14.80m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 95L, Nome = "Limpador de Madeira 500ml", Preco = 11.30m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 96L, Nome = "Esponja de Banho Infantil", Preco = 5.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 97L, Nome = "Toalha de Papel Folha Dupla", Preco = 6.50m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 98L, Nome = "Saco para Lavar Roupa", Preco = 8.70m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 99L, Nome = "Vassoura de Pelo Sintético", Preco = 16.90m, Created_at = DateTime.Now, Modified_at = DateTime.Now },
                new { Id = 100L, Nome = "MOP de Reposição Microfibra", Preco = 13.20m, Created_at = DateTime.Now, Modified_at = DateTime.Now }
            );
        }
    }

}
