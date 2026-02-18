using TaskManagerAPI.Data;
using TaskManagerAPI.Models;
using TaskStatus = TaskManagerAPI.Models.TaskStatus;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        // On s'assure que la base existe
        context.Database.EnsureCreated();

        // S'il y a déjà des tâches, on ne fait rien
        if (context.Tasks.Any()) return;

        var tasks = new TodoTask[]
        {
     new TodoTask
    {
        Title = "Achat du chou",
        Description = "Aller chez le charcutier pour prendre du chou d'Alsace fermenté au sel.",
        Status = TaskStatus.InProgress,
        Urgency = Urgency.High,
        CreatedAt = DateTime.Parse("2026-02-18 11:30:00")
    },
    new TodoTask
    {
        Title = "La garniture",
        Description = "Prendre du lard fumé, des saucisses de Francfort et de la palette.",
        Status = TaskStatus.Todo,
        Urgency = Urgency.High,
        CreatedAt = DateTime.Parse("2026-02-18 11:45:00")
    },
    new TodoTask
    {
        Title = "Cuisson lente",
        Description = "Mouiller au vin blanc (Riesling) et laisser mijoter avec les baies de genièvre.",
        Status = TaskStatus.Todo,
        Urgency = Urgency.Medium,
        CreatedAt = DateTime.Parse("2026-02-21 09:00:00")
    },
    new TodoTask
    {
        Title = "Dégustation",
        Description = "Réunir les amis et déboucher une bonne bouteille.",
        Status = TaskStatus.Todo,
        Urgency = Urgency.High,
        CreatedAt = DateTime.Parse("2026-02-22 13:00:00")
    }  };

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }
}