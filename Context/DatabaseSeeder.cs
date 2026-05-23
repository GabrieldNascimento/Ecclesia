using Ecclesia.Models;
using Ecclesia.Context;
namespace Ecclesia.Context;

public static class DatabaseSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (!context.Eventos.Any())
        {
            context.Eventos.AddRange(
                new Evento(
                "Retiro de Jovens",
                "Retiro espiritual para jovens da comunidade.",
                new DateTime(2026, 06, 15, 19, 30, 0)
            ),
            
            new Evento(
                "Adoração ao Santíssimo",
                "Noite de oração e adoração.",
                new DateTime(2026, 06, 20, 20, 0, 0)
            )
            );
        }

        if (!context.Doacoes.Any())
        {
            context.Doacoes.AddRange(
                new Doacao(
                    "Gabriel",
                    100m,
                    "Pix"
                   
                ),

                new Doacao(
                    "Maria",
                    250m,
                    "Cartão"
                )
            );
        }

        context.SaveChanges();
    }
}