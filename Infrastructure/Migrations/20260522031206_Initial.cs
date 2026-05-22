using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Produtos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "varchar(255)", nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Created_at = table.Column<DateTime>(type: "datetime", nullable: false, defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    Modified_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    Deleted_at = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produtos", x => x.Id)
                        .Annotation("SqlServer:Clustered", true);
                });

            migrationBuilder.InsertData(
                table: "Produtos",
                columns: new[] { "Id", "Created_at", "Deleted_at", "Modified_at", "Nome", "Preco" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1877), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1897), "Sabonete em Barra Lavanda", 3.50m },
                    { 2L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1903), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1905), "Shampoo Anticaspa 400ml", 18.90m },
                    { 3L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1907), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1909), "Condicionador Hidratação 400ml", 21.50m },
                    { 4L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1912), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1913), "Creme Dental Flúor 90g", 5.25m },
                    { 5L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1916), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1917), "Enxaguante Bucal 500ml", 15.99m },
                    { 6L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1920), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1922), "Desodorante Aerosol 150ml", 12.40m },
                    { 7L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1925), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1927), "Fio Dental 50m", 8.70m },
                    { 8L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1929), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1931), "Sabonete Líquido Neutro 250ml", 11.20m },
                    { 9L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1933), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1935), "Escova de Dentes Macia", 9.90m },
                    { 10L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1937), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1939), "Papel Higiênico Folha Dupla 12un", 16.80m },
                    { 11L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1941), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1943), "Detergente Líquido 500ml", 2.45m },
                    { 12L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1945), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1947), "Desinfetante Eucalipto 1L", 7.30m },
                    { 13L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1949), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1951), "Sabão em Pó 1kg", 14.50m },
                    { 14L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1953), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1955), "Amaciante Concentrado 1L", 19.90m },
                    { 15L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1957), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1959), "Água Sanitária 2L", 6.50m },
                    { 16L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1961), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1963), "Limpador Multiuso 500ml", 4.80m },
                    { 17L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1965), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1967), "Esponja de Louça unitária", 1.20m },
                    { 18L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1969), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1971), "Limpador de Vidros Spray", 9.30m },
                    { 19L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1973), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1975), "Saco de Lixo 50L c/10", 11.00m },
                    { 20L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1980), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1981), "Sabão em Barra Unitário", 2.10m },
                    { 21L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1984), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1985), "Algodão em Disco c/50", 7.50m },
                    { 22L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1988), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1989), "Hastes Flexíveis c/75", 4.30m },
                    { 23L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1992), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1993), "Protetor Solar FPS 30", 45.00m },
                    { 24L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1996), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1997), "Gel de Cabelo Fixador", 8.90m },
                    { 25L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(1999), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2001), "Hidratante Corporal 400ml", 22.10m },
                    { 26L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2003), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2005), "Lustra Móveis 200ml", 10.40m },
                    { 27L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2008), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2009), "Inseticida Aerosol 300ml", 14.20m },
                    { 28L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2012), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2013), "Desengordurante Cozinha", 11.50m },
                    { 29L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2016), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2017), "Álcool em Gel 70% 500ml", 9.80m },
                    { 30L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2019), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2021), "Pano de Prato Algodão", 5.00m },
                    { 31L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2024), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2025), "Esponja de Aço c/8", 3.15m },
                    { 32L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2027), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2029), "Sabão Líquido Roupa 3L", 38.90m },
                    { 33L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2031), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2033), "Tira Manchas Oxi 450g", 25.60m },
                    { 34L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2036), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2037), "Limpador de Banheiro s/ Cloro", 13.80m },
                    { 35L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2040), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2041), "Aromatizador de Ambiente", 16.50m },
                    { 36L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2044), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2045), "Escova de Cabelo Retangular", 15.00m },
                    { 37L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2048), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2049), "Barbeador Descartável c/2", 7.90m },
                    { 38L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2051), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2053), "Espuma de Barbear 200ml", 18.20m },
                    { 39L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2055), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2057), "Absorvente Feminino c/8", 6.40m },
                    { 40L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2059), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2061), "Sabonete Íntimo 200ml", 14.90m },
                    { 41L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2063), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2065), "Pedra Sanitária Refil", 2.50m },
                    { 42L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2067), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2069), "Naftalina em Esferas", 3.80m },
                    { 43L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2071), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2073), "Flanela de Limpeza M", 4.20m },
                    { 44L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2075), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2077), "Luva de Látex Par", 6.90m },
                    { 45L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2079), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2080), "Vassoura de Nylon", 12.00m },
                    { 46L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2083), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2084), "Rodo de Plástico 40cm", 10.50m },
                    { 47L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2087), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2088), "Balde Plástico 10L", 14.00m },
                    { 48L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2092), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2093), "Pá de Lixo com Cabo", 9.90m },
                    { 49L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2096), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2097), "MOP de Limpeza Completo", 89.90m },
                    { 50L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2099), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2101), "Escova para Sanitário", 11.20m },
                    { 51L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2103), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2105), "Limpador Perfumado Lavanda 1L", 8.50m },
                    { 52L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2107), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2108), "Desengordurante Refil 500ml", 7.90m },
                    { 53L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2111), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2112), "Lã de Aço Pacote c/4", 2.50m },
                    { 54L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2115), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2117), "Cloro Ativo 1L", 5.80m },
                    { 55L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2119), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2121), "Limpa Carpetes 500ml", 14.20m },
                    { 56L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2123), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2125), "Saponáceo Cremoso 300ml", 9.30m },
                    { 57L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2127), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2129), "Bloco Sanitário para Caixa", 6.90m },
                    { 58L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2131), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2132), "Inseticida Elétrico Aparelho", 24.90m },
                    { 59L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2135), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2136), "Refil Inseticida Líquido", 13.50m },
                    { 60L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2138), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2140), "Pano Multiuso Rolo c/50", 19.90m },
                    { 61L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2142), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2144), "Luva Multiuso Amarela G", 7.20m },
                    { 62L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2146), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2148), "Esponja Mágica Unitária", 4.50m },
                    { 63L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2150), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2152), "Limpa Telas Spray 120ml", 11.80m },
                    { 64L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2154), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2155), "Tira Limo com Cloro 500ml", 12.60m },
                    { 65L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2158), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2159), "Neutralizador de Odores Pet", 17.40m },
                    { 66L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2162), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2163), "Cera Líquida Incolor 750ml", 15.30m },
                    { 67L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2165), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2167), "Renovador de Couro 200g", 22.90m },
                    { 68L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2169), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2170), "Desentupidor de Pia Manual", 8.40m },
                    { 69L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2173), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2174), "Saco de Lixo para Pia c/30", 5.20m },
                    { 70L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2176), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2178), "Limpa Inox Spray 400ml", 18.70m },
                    { 71L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2180), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2182), "Sabonete Líquido Erva Doce 1L", 14.50m },
                    { 72L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2184), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2186), "Talco Antisséptico 100g", 11.20m },
                    { 73L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2188), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2189), "Gel Antisséptico Facial", 21.00m },
                    { 74L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2192), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2193), "Loção Pós-Barba 100ml", 25.40m },
                    { 75L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2196), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2198), "Creme de Pentear Kids 250ml", 13.90m },
                    { 76L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2200), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2202), "Repelente de Insetos 200ml", 28.30m },
                    { 77L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2332), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2334), "Curativo Transparente c/20", 6.40m },
                    { 78L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2338), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2340), "Água Oxigenada 10v 100ml", 3.20m },
                    { 79L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2342), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2344), "Álcool Etílico 70% 1L", 10.90m },
                    { 80L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2346), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2348), "Shampoo Seco 150ml", 19.50m },
                    { 81L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2350), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2351), "Mousse Modelador 200ml", 23.70m },
                    { 82L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2354), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2355), "Esmalte Cor Clássica 8ml", 4.80m },
                    { 83L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2358), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2359), "Removedor de Esmalte s/ Acetona", 7.10m },
                    { 84L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2361), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2363), "Pinça de Sobrancelha Aço", 9.20m },
                    { 85L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2366), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2367), "Cortador de Unha Grande", 12.50m },
                    { 86L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2369), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2371), "Lenço Umedecido c/50", 15.80m },
                    { 87L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2373), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2374), "Fralda Geriátrica G c/8", 32.40m },
                    { 88L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2377), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2378), "Protetor Diário c/40", 11.90m },
                    { 89L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2382), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2383), "Máscara de Hidratação 1kg", 27.60m },
                    { 90L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2385), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2387), "Óleo de Amêndoas 100ml", 16.20m },
                    { 91L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2390), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2391), "Limpa Vidros Gatilho 500ml", 9.90m },
                    { 92L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2393), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2395), "Pastilha Adesiva Sanitária", 4.20m },
                    { 93L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2397), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2398), "Tira Manchas Roupas Brancas", 24.50m },
                    { 94L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2401), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2403), "Amaciante Tradicional 2L", 14.80m },
                    { 95L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2405), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2407), "Limpador de Madeira 500ml", 11.30m },
                    { 96L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2409), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2410), "Esponja de Banho Infantil", 5.90m },
                    { 97L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2413), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2414), "Toalha de Papel Folha Dupla", 6.50m },
                    { 98L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2417), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2419), "Saco para Lavar Roupa", 8.70m },
                    { 99L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2421), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2422), "Vassoura de Pelo Sintético", 16.90m },
                    { 100L, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2425), null, new DateTime(2026, 5, 22, 0, 12, 5, 411, DateTimeKind.Local).AddTicks(2426), "MOP de Reposição Microfibra", 13.20m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Produtos");
        }
    }
}
